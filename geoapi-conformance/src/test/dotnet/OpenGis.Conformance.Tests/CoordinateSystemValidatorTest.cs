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
using OpenGis.Referencing.Cs;
using Xunit;

namespace OpenGis.Conformance.Tests;

/// <summary>Tests <see cref="CoordinateSystemValidator"/>.</summary>
public class CoordinateSystemValidatorTest
{
    private static readonly CoordinateSystemValidator Validator = new ValidatorContainer().CoordinateSystem;

    private static void AssertFails(string message, Action validation) =>
        Assert.Contains(message, Assert.Throws<ConformanceException>(validation).Message, StringComparison.Ordinal);

    [Fact]
    public void Axes()
    {
        AxisDirection north = AxisDirection.North;
        Validator.Validate(new Axis(north) { MinimumValue = -90, MaximumValue = 90 });
        Validator.Validate(new Axis(north) { Unit = null });
        AssertFails("have a name", () => Validator.Validate(new Axis(north) { Name = null! }));
        AssertFails("have an abbreviation", () => Validator.Validate(new Axis(north) { Abbreviation = null! }));
        AssertFails("have a direction", () => Validator.Validate(new Axis(null!)));
        AssertFails("greater", () => Validator.Validate(new Axis(north) { MinimumValue = 90, MaximumValue = -90 }));
        AssertFails("NaN", () => Validator.Validate(new Axis(north) { MinimumValue = double.NaN }));
    }

    public static TheoryData<string, int, int> Dimensions => new()
    {
        { "EllipsoidalCS", 2, 3 },
        { "SphericalCS", 2, 3 },        // Java accepts only 3 dimensions.
        { "CylindricalCS", 3, 3 },
        { "PolarCS", 2, 2 },
        { "LinearCS", 1, 1 },
        { "VerticalCS", 1, 1 },
        { "TemporalCS", 1, 1 },
        { "ParametricCS", 1, 1 },
        { "AffineCS", 2, 3 },
        { "CartesianCS", 2, 3 },
    };

    [Theory]
    [MemberData(nameof(Dimensions))]
    public void NumberOfDimensions(string type, int minimum, int maximum)
    {
        for (int n = 0; n <= 4; n++)
        {
            var directions = new AxisDirection[n];
            Array.Fill(directions, AxisDirection.Unspecified);
            Axis[] axes = Array.ConvertAll(directions, static d => new Axis(d));
            ICoordinateSystem cs = type switch
            {
                "EllipsoidalCS" => new EllipsoidalCs(n),
                "SphericalCS" => new SphericalCs(n),
                "CylindricalCS" => new CylindricalCs(n),
                "PolarCS" => new PolarCs(n),
                "LinearCS" => new LinearCs(n),
                "VerticalCS" => new VerticalCs(axes),
                "TemporalCS" => new TemporalCs(CoordinateDataType.Measure, axes),
                "ParametricCS" => new ParametricCs(n),
                "AffineCS" => new AffineCs(directions),
                _ => new CartesianCs(directions),
            };
            if (n >= minimum && n <= maximum)
            {
                Validator.Dispatch(cs);
            }
            else
            {
                AssertFails(type, () => Validator.Dispatch(cs));
            }
        }
    }

    [Fact]
    public void OtherCoordinateSystems()
    {
        Validator.Dispatch(new CoordinateSystem(4));
        Validator.Dispatch(new CoordinateSystem(new Axis(AxisDirection.Future) { Unit = null }));
        AssertFails("greater than zero", () => Validator.Dispatch(new CoordinateSystem(0)));
        AssertFails("shall not be null", () => Validator.Dispatch(new CoordinateSystem([null!])));
        AssertFails("abbreviation", () => Validator.Dispatch(
            new CoordinateSystem(new Axis(AxisDirection.Up) { Abbreviation = null! })));
    }

    [Fact]
    public void UnitIsOptionalOnlyIfCoordinatesAreNotMeasures()
    {
        var axis = new Axis(AxisDirection.Future) { Unit = null };
        Validator.Dispatch(new TemporalCs(CoordinateDataType.DateTime, axis));
        Validator.Dispatch(new TemporalCs(CoordinateDataType.Integer, axis));
        AssertFails("have a unit", () => Validator.Dispatch(new TemporalCs(CoordinateDataType.Measure, axis)));
        AssertFails("have a unit", () => Validator.Dispatch(new VerticalCs(axis)));
        AssertFails("coordinate type", () => Validator.Dispatch(new TemporalCs(null!, axis)));
    }

    [Theory]
    [InlineData("East,North")]
    [InlineData("North,West")]
    [InlineData("NorthEast,SouthEast")]
    [InlineData("NorthNorthWest,EastNorthEast,Up")]
    [InlineData("GeocentricX,GeocentricY,GeocentricZ")]
    [InlineData("ColumnPositive,RowPositive")]
    [InlineData("North,Future")]     // Cannot be compared.
    [InlineData("North,Forward")]     // Cannot be compared.
    [InlineData("Unspecified,Unspecified")]
    [InlineData("My first axis,My second axis")]
    public void AcceptsPerpendicularAxes(string directions) =>
        Validator.Dispatch(new CartesianCs(Array.ConvertAll(directions.Split(','), AxisDirection.ValueOf)));

    [Theory]
    [InlineData("North,NorthEast")]
    [InlineData("NorthNorthWest,North")]
    [InlineData("East,North,SouthWest")]
    [InlineData("North,South")]     // Accepted by the Java validator.
    [InlineData("NorthEast,SouthWest")]
    [InlineData("Up,Down")]
    [InlineData("ColumnPositive,ColumnNegative")]
    [InlineData("North,North")]
    public void RejectsNonPerpendicularAxes(string directions)
    {
        AxisDirection[] codes = Array.ConvertAll(directions.Split(','), AxisDirection.ValueOf);
        AssertFails("CartesianCS", () => Validator.Dispatch(new CartesianCs(codes)));
        Validator.Dispatch(new AffineCs(codes));    // The axes of an affine CS do not need to be perpendicular.
    }
}
