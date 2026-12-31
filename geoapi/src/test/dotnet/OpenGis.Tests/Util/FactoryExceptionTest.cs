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
using System.IO;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests.Util;

public sealed class FactoryExceptionTest
{
    [Fact]
    public void FactoryExceptionKeepsMessageAndCause()
    {
        var cause = new IOException("disk");
        var e = new FactoryException("cannot create", cause);
        Assert.Equal("cannot create", e.Message);
        Assert.Same(cause, e.InnerException);
    }

    [Fact]
    public void NoSuchIdentifierExceptionKeepsIdentifier()
    {
        var cause = new IOException("disk");
        var e = new NoSuchIdentifierException("unknown method", "Foo", cause);
        Assert.IsAssignableFrom<FactoryException>(e);
        Assert.Equal("unknown method", e.Message);
        Assert.Equal("Foo", e.IdentifierCode);
        Assert.Same(cause, e.InnerException);
        Assert.Equal("Bar", new NoSuchIdentifierException("unknown method", "Bar").IdentifierCode);
        Assert.Null(new NoSuchIdentifierException("no identifier").IdentifierCode);
    }
}
