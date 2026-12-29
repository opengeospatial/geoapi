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
using System.Collections.Generic;
using System.Reflection;
using OpenGis.Referencing;
using OpenGis.Referencing.Crs;
using OpenGis.Referencing.Datum;
using OpenGis.Referencing.Operation;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests;

/// <summary>
/// Verifies that all factory methods are optional, and that typed authority factory methods check the type.
/// </summary>
public sealed class FactoryDefaultsTest
{
    private sealed class Factory : EmptyFactory, IDatumFactory, IDatumAuthorityFactory, ICrsFactory, ICrsAuthorityFactory,
        ICoordinateOperationFactory, ICoordinateOperationAuthorityFactory;

    private sealed class VerticalDatum() : Named("Geoid"), IVerticalDatum;

    private sealed class DatumFactory : EmptyFactory, IDatumAuthorityFactory
    {
        public IDatum CreateDatum(string code) => new VerticalDatum();
    }

    /// <summary>The "expected" map gives the type in the message when it is not the return type of the method.</summary>
    [Theory]
    [InlineData(typeof(IDatumFactory), 8, "")]
    [InlineData(typeof(ICrsFactory), 17, "")]
    [InlineData(typeof(ICoordinateOperationFactory), 3, "ICoordinateOperation=IConcatenatedOperation")]
    [InlineData(typeof(IDatumAuthorityFactory), 9,
        "IGeodeticDatum=IDatum IVerticalDatum=IDatum ITemporalDatum=IDatum IParametricDatum=IDatum IEngineeringDatum=IDatum")]
    [InlineData(typeof(ICrsAuthorityFactory), 10, "*=ICoordinateReferenceSystem")]
    [InlineData(typeof(ICoordinateOperationAuthorityFactory), 3, "")]
    public void MethodsAreUnimplementedByDefault(Type factoryType, int count, string expected)
    {
        var types = new Dictionary<string, string>();
        foreach (string entry in expected.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] pair = entry.Split('=');
            types.Add(pair[0], pair[1]);
        }
        MethodInfo[] methods = factoryType.GetMethods();
        Assert.Equal(count, methods.Length);
        foreach (MethodInfo declared in methods)
        {
            MethodInfo method = declared.IsGenericMethodDefinition
                ? declared.MakeGenericMethod(typeof(IGeodeticDatum)) : declared;
            var arguments = new object?[method.GetParameters().Length];
            if (method.Name == nameof(ICoordinateOperationAuthorityFactory.CreateFromCoordinateReferenceSystemCodes))
            {
                Assert.Empty((IEnumerable<ICoordinateOperation>)method.Invoke(new Factory(), arguments)!);
                continue;
            }
            var e = Assert.Throws<TargetInvocationException>(() => method.Invoke(new Factory(), arguments));
            var cause = Assert.IsType<UnimplementedServiceException>(e.InnerException);
            if (method.Name.StartsWith("CreateFrom", StringComparison.Ordinal))
            {
                Assert.Matches("^The “Acme” implementation does not support the parsing of (XML|WKT) format.$", cause.Message);
                continue;
            }
            string type = method.ReturnType.Name.Split('`')[0];
            type = types.GetValueOrDefault(type) ?? types.GetValueOrDefault("*") ?? type;
            Assert.Matches($"^The “Acme” implementation does not support the creation of {type}( \\(\\w+\\))? instances.$",
                cause.Message);
        }
    }

    [Fact]
    public void AuthorityFactoryChecksType()
    {
        IDatumAuthorityFactory factory = new DatumFactory();
        Assert.IsType<VerticalDatum>(factory.CreateVerticalDatum("5100"));
        var e = Assert.Throws<NoSuchAuthorityCodeException>(() => factory.CreateGeodeticDatum("5100"));
        Assert.Contains(nameof(IGeodeticDatum), e.Message, StringComparison.Ordinal);
    }
}
