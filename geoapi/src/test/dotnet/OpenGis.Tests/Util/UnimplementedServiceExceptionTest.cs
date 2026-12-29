/*
 *    GeoAPI - .NET interfaces for OGC/ISO standards
 *    Copyright © 2026 Open Geospatial Consortium, Inc.
 *    http://www.geoapi.org
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *        http://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */
using System;
using System.Globalization;
using System.IO;
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests.Util;

public sealed class UnimplementedServiceExceptionTest
{
    private sealed class Text(string value) : IInternationalString
    {
        public string ToString(CultureInfo culture) => value;
        public int CompareTo(IInternationalString? other) =>
            string.CompareOrdinal(value, other?.ToString(CultureInfo.InvariantCulture));
        public override string ToString() => value;
    }

    private sealed class SimpleCitation(string title) : ICitation
    {
        public IInternationalString Title { get; } = new Text(title);
    }

    private sealed class Factory(Func<ICitation> vendor) : IFactory
    {
        public ICitation Vendor => vendor();
    }

    [Fact]
    public void KeepsMessageAndCause()
    {
        var cause = new IOException("disk");
        var e = new UnimplementedServiceException("no WKT", cause);
        Assert.IsAssignableFrom<FactoryException>(e);
        Assert.Equal("no WKT", e.Message);
        Assert.Same(cause, e.InnerException);
    }

    [Fact]
    public void MessageNamesVendorTypeAndVariant()
    {
        var factory = new Factory(() => new SimpleCitation("Acme"));
        Assert.Equal(
            "The “Acme” implementation does not support the creation of IIdentifier instances.",
            new UnimplementedServiceException(factory, typeof(IIdentifier)).Message);
        Assert.Equal(
            "The “Acme” implementation does not support the creation of IIdentifier (3D) instances.",
            new UnimplementedServiceException(factory, typeof(IIdentifier), "3D").Message);
    }

    [Fact]
    public void MessageFallsBackToClassName()
    {
        string expected = typeof(Factory).FullName!;
        var blank = new Factory(() => new SimpleCitation(" "));
        var missing = new Factory(() => null!);
        var failing = new Factory(() => throw new FactoryException("database"));
        Assert.Contains(expected, new UnimplementedServiceException(blank, typeof(IIdentifier)).Message, StringComparison.Ordinal);
        Assert.Contains(expected, new UnimplementedServiceException(missing, typeof(IIdentifier)).Message, StringComparison.Ordinal);
        Assert.Contains(expected, new UnimplementedServiceException(failing, typeof(IIdentifier)).Message, StringComparison.Ordinal);
    }
}
