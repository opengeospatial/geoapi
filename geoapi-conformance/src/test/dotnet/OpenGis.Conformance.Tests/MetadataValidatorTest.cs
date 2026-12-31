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
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Metadata.Extent;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Conformance.Tests;

/// <summary>Tests <see cref="MetadataValidator"/>.</summary>
public class MetadataValidatorTest
{
    private static readonly MetadataValidator Validator = new ValidatorContainer().Metadata;

    private static void AssertFails(string message, Action validation) =>
        Assert.Contains(message, Assert.Throws<ConformanceException>(validation).Message, StringComparison.Ordinal);

    [Fact]
    public void Identifiers()
    {
        Validator.Validate(new Identifier("4326") { Authority = new Citation(), Description = new Text("WGS 84") });
        AssertFails("have a code", () => Validator.Validate(new Identifier(null!)));
        AssertFails("have a title", () => Validator.Validate(new Identifier("4326") { Authority = new Citation { Title = null! } }));
        AssertFails("surrogates", () => Validator.Validate(new Identifier("4326") { Description = new Text("\uD83C") }));
    }

    [Fact]
    public void Citations()
    {
        Validator.Validate(new Citation { AlternateTitles = [new Text("Other")], Identifiers = [new Identifier("a")] });
        AssertFails("have a title", () => Validator.Validate(new Citation { Title = null! }));
        AssertFails("AlternateTitles", () => Validator.Validate(new Citation { AlternateTitles = null! }));
        AssertFails("have a code", () => Validator.Validate(new Citation { Identifiers = [new Identifier(null!)] }));
    }

    /// <summary>The EPSG organization is, for example, the authority of its own identifier.</summary>
    [Fact]
    public void CyclicCitation()
    {
        var identifier = new Identifier("EPSG");
        ICitation citation = identifier.Authority = new Citation { Identifiers = [identifier] };
        Validator.Validate(citation);
        Validator.Validate(identifier);
    }

    [Fact]
    public void Extents()
    {
        Validator.Validate(new Extent
        {
            GeographicElements = [new BoundingBox(-10, 10, 40, 50), new GeographicDescription(new Identifier("World"))],
            VerticalElements = [new VerticalExtent(-10, 10)],
        });
        AssertFails("range", () => Validator.Validate(new Extent { GeographicElements = [new BoundingBox(-190, 10, 40, 50)] }));
        AssertFails("VerticalExtent", () => Validator.Validate(new Extent { VerticalElements = [new VerticalExtent(10, -10)] }));
        AssertFails("GeographicElements", () => Validator.Validate(new Extent { GeographicElements = null! }));
    }

    [Theory]
    [InlineData(170, -170, 40, 50)]     // Crosses the anti-meridian.
    [InlineData(double.NaN, double.NaN, double.NaN, double.NaN)]
    public void ValidBoundingBox(double west, double east, double south, double north) =>
        Validator.Validate(new BoundingBox(west, east, south, north));

    [Theory]
    [InlineData(-181, 10, 40, 50, "west")]
    [InlineData(-10, 181, 40, 50, "east")]
    [InlineData(-10, 10, -91, 50, "south")]
    [InlineData(-10, 10, 40, 91, "north")]
    [InlineData(-10, 10, 50, 40, "greater")]
    public void InvalidBoundingBox(double west, double east, double south, double north, string message) =>
        AssertFails(message, () => Validator.Validate(new BoundingBox(west, east, south, north)));

    [Fact]
    public void GeographicDescriptionNeedsIdentifier()
    {
        AssertFails("have an identifier", () => Validator.Dispatch(new GeographicDescription(null!)));
        AssertFails("have a code", () => Validator.Dispatch(new GeographicDescription(new Identifier(null!))));
    }

    [Fact]
    public void VerticalExtentRejectsNaN() =>
        AssertFails("VerticalExtent", () => Validator.Validate(new VerticalExtent(double.NaN, 1)));

    [Fact]
    public void QualityElements()
    {
        Validator.Validate(new Accuracy());
        AssertFails("Results", () => Validator.Validate(new Accuracy { Results = [] }));
    }
}
