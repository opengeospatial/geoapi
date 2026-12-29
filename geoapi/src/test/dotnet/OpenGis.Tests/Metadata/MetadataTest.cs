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
using System.Linq;
using System.Reflection;
using OpenGis.Annotation;
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Metadata.Extent;
using OpenGis.Metadata.Quality;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests.Metadata;

/// <summary>
/// Tests the default members of the metadata interfaces and their [Uml] traceability.
/// </summary>
public sealed class MetadataTest
{
    // Each class implements only the members without default implementation.
    private sealed class Identifier : IIdentifier
    {
        public string Code => "4326";
    }

    private sealed class SimpleCitation : ICitation
    {
        public IInternationalString Title => throw new NotSupportedException();
    }

    private sealed class SimpleExtent : IExtent
    {
    }

    private sealed class Description : IGeographicDescription
    {
        public IIdentifier GeographicIdentifier { get; } = new Identifier();
    }

    private sealed class Accuracy : IPositionalAccuracy
    {
        public IReadOnlyCollection<IResult> Results => [];
    }

    [Fact]
    public void OptionalMembersAreNullOrEmptyByDefault()
    {
        IIdentifier identifier = new Identifier();
        Assert.Null(identifier.Authority);
        Assert.Null(identifier.CodeSpace);
        Assert.Null(identifier.Version);
        Assert.Null(identifier.Description);

        ICitation citation = new SimpleCitation();
        Assert.Empty(citation.AlternateTitles);
        Assert.Null(citation.Edition);
        Assert.Empty(citation.Identifiers);

        IExtent extent = new SimpleExtent();
        Assert.Null(extent.Description);
        Assert.Empty(extent.GeographicElements);
        Assert.Empty(extent.VerticalElements);

        IGeographicExtent area = new Description();
        Assert.Null(area.Inclusion);

        IElement accuracy = new Accuracy();
        Assert.Null(accuracy.StandaloneQualityReportDetails);
        Assert.Empty(accuracy.DerivedElements);
    }

    /// <summary>Keys must have the same values as in Java.</summary>
    [Fact]
    public void IdentifierKeys()
    {
        Assert.Equal(
            ["authority", "code", "codespace", "version", "description"],
            new[]
            {
                IIdentifier.AuthorityKey, IIdentifier.CodeKey, IIdentifier.CodeSpaceKey,
                IIdentifier.VersionKey, IIdentifier.DescriptionKey,
            });
    }

    /// <summary>Type identifiers and stereotypes copied from the Java annotations.</summary>
    [Theory]
    [InlineData(typeof(IIdentifier), "MD_Identifier", Specification.Iso19115, Stereotype.DataType)]
    [InlineData(typeof(ICitation), "CI_Citation", Specification.Iso19115, Stereotype.DataType)]
    [InlineData(typeof(IExtent), "EX_Extent", Specification.Iso19115, Stereotype.DataType)]
    [InlineData(typeof(IGeographicExtent), "EX_GeographicExtent", Specification.Iso19115, Stereotype.Abstract)]
    [InlineData(typeof(IGeographicBoundingBox), "EX_GeographicBoundingBox", Specification.Iso19115, null)]
    [InlineData(typeof(IGeographicDescription), "EX_GeographicDescription", Specification.Iso19115, null)]
    [InlineData(typeof(IElement), "DQ_Element", Specification.Iso19157, Stereotype.Abstract)]
    [InlineData(typeof(IPositionalAccuracy), "DQ_PositionalAccuracy", Specification.Iso19157, Stereotype.Abstract)]
    [InlineData(typeof(IResult), "DQ_Result", Specification.Iso19157, Stereotype.Abstract)]
    public void TypesCarryUmlIdentifier(Type type, string identifier, Specification specification, Stereotype? stereotype)
    {
        UmlAttribute uml = type.GetCustomAttribute<UmlAttribute>()!;
        Assert.Equal(identifier, uml.Identifier);
        Assert.Equal(specification, uml.Specification);
        Assert.Equal(stereotype, type.GetCustomAttribute<ClassifierAttribute>()?.Value);
    }

    /// <summary>
    /// All properties of each type, with the identifiers and obligations of the Java <c>@UML</c> annotations.
    /// M, O and C stand for mandatory, optional and conditional.
    /// </summary>
    [Theory]
    [InlineData(typeof(IIdentifier),
        "Authority=authority:O, Code=code:M, CodeSpace=codeSpace:O, Description=description:O, Version=version:O")]
    [InlineData(typeof(ICitation),
        "AlternateTitles=alternateTitle:O, Edition=edition:O, Identifiers=identifier:O, Title=title:M")]
    [InlineData(typeof(IExtent),
        "Description=description:C, GeographicElements=geographicElement:C, VerticalElements=verticalElement:C")]
    [InlineData(typeof(IGeographicExtent), "Inclusion=extentTypeCode:O")]
    [InlineData(typeof(IGeographicBoundingBox),
        "EastBoundLongitude=eastBoundLongitude:M, NorthBoundLatitude=northBoundLatitude:M, " +
        "SouthBoundLatitude=southBoundLatitude:M, WestBoundLongitude=westBoundLongitude:M")]
    [InlineData(typeof(IGeographicDescription), "GeographicIdentifier=geographicIdentifier:M")]
    [InlineData(typeof(IElement),
        "DerivedElements=derivedElement:O, Results=result:M, " +
        "StandaloneQualityReportDetails=standaloneQualityReportDetails:O")]
    public void MembersCarryUmlIdentifier(Type type, string expected)
    {
        Specification specification = type.GetCustomAttribute<UmlAttribute>()!.Specification;
        IEnumerable<string> actual = type.GetProperties().OrderBy(p => p.Name, StringComparer.Ordinal).Select(p =>
        {
            UmlAttribute uml = p.GetCustomAttribute<UmlAttribute>()!;
            Assert.Equal(specification, uml.Specification);
            return $"{p.Name}={uml.Identifier}:{uml.Obligation.ToString()[0]}";
        });
        Assert.Equal(expected, string.Join(", ", actual));
    }
}
