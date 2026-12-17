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
using System.Reflection;
using OpenGis.Annotation;
using OpenGis.Util.Measure;
using Xunit;

namespace OpenGis.Tests.Util.Measure;

public sealed class UnitKindTest
{
    /// <summary>
    /// No member has the value 0, so a forgotten kind is not silently taken as a valid one.
    /// </summary>
    [Fact]
    public void DefaultIsNotAMember()
    {
        Assert.False(Enum.IsDefined(default(UnitKind)));
    }

    /// <summary>
    /// <c>UomVelocity</c> is omitted: GeoAPI uses units only with scalar values.
    /// </summary>
    [Fact]
    public void HasNoVelocity()
    {
        Assert.DoesNotContain("Velocity", Enum.GetNames<UnitKind>());
    }

    /// <summary>
    /// Every member except <see cref="UnitKind.Other"/> maps to an ISO 19103:2015 <c>Uom*</c> subtype
    /// whose name ends with the member name.
    /// </summary>
    [Fact]
    public void MembersMapToIsoUnitSubtypes()
    {
        foreach (FieldInfo field in typeof(UnitKind).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            UmlAttribute? uml = field.GetCustomAttribute<UmlAttribute>();
            if (field.Name == nameof(UnitKind.Other))
            {
                Assert.Null(uml);
                continue;
            }
            Assert.NotNull(uml);
            Assert.Equal("Uom" + field.Name, uml.Identifier);
            Assert.Equal(Specification.Iso19103, uml.Specification);
        }
    }

    [Theory]
    [InlineData(typeof(IUnitOfMeasure), "UnitOfMeasure")]
    [InlineData(typeof(IMeasure), "Measure")]
    public void TypesCarryUmlIdentifier(Type type, string identifier)
    {
        UmlAttribute uml = type.GetCustomAttribute<UmlAttribute>()!;
        Assert.Equal(identifier, uml.Identifier);
        Assert.Equal(Specification.Iso19103, uml.Specification);
    }
}
