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
using System.Collections.Generic;
using OpenGis.Annotation;
using OpenGis.Util;

namespace OpenGis.Referencing.Cs;

/// <summary>
/// The direction of positive increase in the coordinate value for a coordinate system axis.
/// This direction is exact in some cases, and is approximate in other cases.
/// </summary>
/// <remarks>
/// Some coordinate systems use non-standard orientations. For example, the first axis in South African grids
/// usually points West, instead of East. This information is relevant for algorithms converting
/// South African grid coordinates into latitudes and longitudes.
/// </remarks>
/// <seealso cref="ICoordinateSystemAxis.Direction"/>
[Uml("AxisDirection", Specification.Iso19111)]
public sealed class AxisDirection : CodeList<AxisDirection>
{
    /// <summary>
    /// Axis positive direction is north.
    /// In a geographic or projected CRS, north is defined through the geodetic reference frame.
    /// In an engineering CRS, north may be defined with respect to an engineering object
    /// rather than a geographical direction.
    /// </summary>
    [Uml("north", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection North = new(nameof(North), "north");

    /// <summary>
    /// Axis positive direction is approximately north-north-east.
    /// </summary>
    [Uml("northNorthEast", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection NorthNorthEast = new(nameof(NorthNorthEast), "northNorthEast");

    /// <summary>
    /// Axis positive direction is approximately north-east.
    /// </summary>
    [Uml("northEast", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection NorthEast = new(nameof(NorthEast), "northEast");

    /// <summary>
    /// Axis positive direction is approximately east-north-east.
    /// </summary>
    [Uml("eastNorthEast", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection EastNorthEast = new(nameof(EastNorthEast), "eastNorthEast");

    /// <summary>
    /// Axis positive direction is π/2 radians clockwise from north.
    /// This is usually used for grid X coordinates and for longitude.
    /// </summary>
    [Uml("east", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection East = new(nameof(East), "east");

    /// <summary>
    /// Axis positive direction is approximately east-south-east.
    /// </summary>
    [Uml("eastSouthEast", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection EastSouthEast = new(nameof(EastSouthEast), "eastSouthEast");

    /// <summary>
    /// Axis positive direction is approximately south-east.
    /// </summary>
    [Uml("southEast", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection SouthEast = new(nameof(SouthEast), "southEast");

    /// <summary>
    /// Axis positive direction is approximately south-south-east.
    /// </summary>
    [Uml("southSouthEast", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection SouthSouthEast = new(nameof(SouthSouthEast), "southSouthEast");

    /// <summary>
    /// Axis positive direction is π radians clockwise from north.
    /// </summary>
    [Uml("south", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection South = new(nameof(South), "south", North);

    /// <summary>
    /// Axis positive direction is approximately south-south-west.
    /// </summary>
    [Uml("southSouthWest", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection SouthSouthWest = new(nameof(SouthSouthWest), "southSouthWest", NorthNorthEast);

    /// <summary>
    /// Axis positive direction is approximately south-west.
    /// </summary>
    [Uml("southWest", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection SouthWest = new(nameof(SouthWest), "southWest", NorthEast);

    /// <summary>
    /// Axis positive direction is approximately west-south-west.
    /// </summary>
    [Uml("westSouthWest", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection WestSouthWest = new(nameof(WestSouthWest), "westSouthWest", EastNorthEast);

    /// <summary>
    /// Axis positive direction is 3π/2 radians clockwise from north.
    /// This is usually used for grid X coordinates and for longitude.
    /// </summary>
    [Uml("west", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection West = new(nameof(West), "west", East);

    /// <summary>
    /// Axis positive direction is approximately west-north-west.
    /// </summary>
    [Uml("westNorthWest", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection WestNorthWest = new(nameof(WestNorthWest), "westNorthWest", EastSouthEast);

    /// <summary>
    /// Axis positive direction is approximately north-west.
    /// </summary>
    [Uml("northWest", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection NorthWest = new(nameof(NorthWest), "northWest", SouthEast);

    /// <summary>
    /// Axis positive direction is approximately north-north-west.
    /// </summary>
    [Uml("northNorthWest", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection NorthNorthWest = new(nameof(NorthNorthWest), "northNorthWest", SouthSouthEast);

    /// <summary>
    /// Axis positive direction is up relative to gravity.
    /// This is used for <see cref="IVerticalCs">vertical coordinate systems</see>.
    /// </summary>
    [Uml("up", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Up = new(nameof(Up), "up");

    /// <summary>
    /// Axis positive direction is down relative to gravity.
    /// This is used for <see cref="IVerticalCs">vertical coordinate systems</see>.
    /// </summary>
    [Uml("down", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Down = new(nameof(Down), "down", Up);

    /// <summary>
    /// Axis positive direction is toward geocentric X.
    /// This is the direction in the equatorial plane from the center of the modeled planet
    /// towards the intersection of the equator with the prime meridian.
    /// </summary>
    [Uml("geocentricX", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection GeocentricX = new(nameof(GeocentricX), "geocentricX");

    /// <summary>
    /// Axis positive direction is toward geocentric Y.
    /// This is the direction in the equatorial plane from the center of the modeled planet
    /// towards the intersection of the equator and the meridian π/2 radians eastwards from the prime meridian.
    /// </summary>
    [Uml("geocentricY", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection GeocentricY = new(nameof(GeocentricY), "geocentricY");

    /// <summary>
    /// Axis positive direction is toward geocentric Z.
    /// This is the direction from the center of the modeled planet
    /// parallel to its rotation axis and towards its north pole.
    /// </summary>
    [Uml("geocentricZ", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection GeocentricZ = new(nameof(GeocentricZ), "geocentricZ");

    // MAINTENANCE NOTE: values from ColumnPositive to DisplayDown inclusive shall be for images only.

    /// <summary>
    /// Axis positive direction is towards higher pixel column.
    /// </summary>
    [Uml("columnPositive", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection ColumnPositive = new(nameof(ColumnPositive), "columnPositive");

    /// <summary>
    /// Axis positive direction is towards lower pixel column.
    /// </summary>
    [Uml("columnNegative", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection ColumnNegative = new(nameof(ColumnNegative), "columnNegative", ColumnPositive);

    /// <summary>
    /// Axis positive direction is towards higher pixel row.
    /// </summary>
    [Uml("rowPositive", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection RowPositive = new(nameof(RowPositive), "rowPositive");

    /// <summary>
    /// Axis positive direction is towards lower pixel row.
    /// </summary>
    [Uml("rowNegative", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection RowNegative = new(nameof(RowNegative), "rowNegative", RowPositive);

    /// <summary>
    /// Axis positive direction is right in display.
    /// </summary>
    [Uml("displayRight", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection DisplayRight = new(nameof(DisplayRight), "displayRight");

    /// <summary>
    /// Axis positive direction is left in display.
    /// </summary>
    [Uml("displayLeft", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection DisplayLeft = new(nameof(DisplayLeft), "displayLeft", DisplayRight);

    /// <summary>
    /// Axis positive direction is towards top of approximately vertical display surface.
    /// </summary>
    [Uml("displayUp", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection DisplayUp = new(nameof(DisplayUp), "displayUp");

    /// <summary>
    /// Axis positive direction is towards bottom of approximately vertical display surface.
    /// </summary>
    [Uml("displayDown", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection DisplayDown = new(nameof(DisplayDown), "displayDown", DisplayUp);

    /// <summary>
    /// Axis positive direction is forward.
    /// For an observer at the center of the object this will be towards its front, bow or nose.
    /// </summary>
    [Uml("forward", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Forward = new(nameof(Forward), "forward");

    /// <summary>
    /// Axis positive direction is aft.
    /// For an observer at the center of the object this will be towards its back, stern or tail.
    /// </summary>
    [Uml("aft", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Aft = new(nameof(Aft), "aft", Forward);

    /// <summary>
    /// Axis positive direction is port.
    /// For an observer looking forward from the center of the object this will be towards its left.
    /// </summary>
    [Uml("port", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Port = new(nameof(Port), "port");

    /// <summary>
    /// Axis positive direction is starboard.
    /// For an observer looking forward from the center of the object this will be towards its right.
    /// </summary>
    [Uml("starboard", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Starboard = new(nameof(Starboard), "starboard", Port);

    /// <summary>
    /// Axis positive direction is clockwise from a specified direction.
    /// </summary>
    [Uml("clockwise", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Clockwise = new(nameof(Clockwise), "clockwise");

    /// <summary>
    /// Axis positive direction is counter clockwise from a specified direction.
    /// </summary>
    [Uml("counterClockwise", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection CounterClockwise = new(nameof(CounterClockwise), "counterClockwise", Clockwise);

    /// <summary>
    /// Axis positive direction is towards the object.
    /// </summary>
    [Uml("towards", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Towards = new(nameof(Towards), "towards");

    /// <summary>
    /// Axis positive direction is away from the object.
    /// </summary>
    [Uml("awayFrom", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection AwayFrom = new(nameof(AwayFrom), "awayFrom", Towards);

    /// <summary>
    /// Axis positive direction is towards the future.
    /// This is used for <see cref="ITemporalCs">temporal coordinate systems</see>.
    /// </summary>
    [Uml("future", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Future = new(nameof(Future), "future");

    /// <summary>
    /// Axis positive direction is towards the past.
    /// This is used for <see cref="ITemporalCs">temporal coordinate systems</see>.
    /// </summary>
    [Uml("past", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Past = new(nameof(Past), "past", Future);

    /// <summary>
    /// Axis positive direction is unspecified.
    /// </summary>
    [Uml("unspecified", Obligation.Conditional, Specification.Iso19111)]
    public static readonly AxisDirection Unspecified = new(nameof(Unspecified), "unspecified", isOwnOpposite: true);

    // Must be declared after all predefined values.
    private static AxisDirection[] values = InitialValues(
        North, NorthNorthEast, NorthEast, EastNorthEast, East, EastSouthEast, SouthEast, SouthSouthEast,
        South, SouthSouthWest, SouthWest, WestSouthWest, West, WestNorthWest, NorthWest, NorthNorthWest, Up,
        Down, GeocentricX, GeocentricY, GeocentricZ, ColumnPositive, ColumnNegative, RowPositive, RowNegative,
        DisplayRight, DisplayLeft, DisplayUp, DisplayDown, Forward, Aft, Port, Starboard, Clockwise,
        CounterClockwise, Towards, AwayFrom, Future, Past, Unspecified);

    /// <summary>
    /// Creates a new value.
    /// </summary>
    /// <param name="name">The programmatic name.</param>
    /// <param name="identifier">The UML identifier, or null for values created at run time.</param>
    /// <param name="opposite">An already created direction to pair with this one, or null if none.</param>
    /// <param name="isOwnOpposite">Whether the opposite of the new direction is itself.</param>
    private AxisDirection(string name, string? identifier = null, AxisDirection? opposite = null, bool isOwnOpposite = false)
        : base(name, identifier)
    {
        if (isOwnOpposite)
        {
            Opposite = this;
        }
        else if (opposite is not null)
        {
            Opposite = opposite;
            opposite.Opposite = this;
        }
    }

    /// <summary>
    /// Gets the direction of negative coordinate values, or <see langword="null"/> if unknown.
    /// For example, the opposite of <see cref="North"/> is <see cref="South"/>
    /// and the opposite of <see cref="Future"/> is <see cref="Past"/>.
    /// The opposite of the opposite (if present) is always this direction.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (extension):</b> this property has been added because the opposite direction
    /// is a frequently needed piece of information.
    /// </remarks>
    public AxisDirection? Opposite { get; private set; }

    /// <summary>
    /// Gets all <see cref="AxisDirection"/> values: the predefined ones, followed by those added by <see cref="ValueOf(string)"/>.
    /// </summary>
    public static IReadOnlyList<AxisDirection> Values => GetValues(ref values);

    /// <inheritdoc/>
    public override IReadOnlyList<AxisDirection> Family => Values;

    /// <summary>
    /// Returns the value that matches the given name, or creates a new value if there is no match.
    /// The comparison ignores case and characters other than letters and digits.
    /// </summary>
    /// <param name="name">The name of the value to get or create.</param>
    /// <returns>A value matching the given name.</returns>
    public static AxisDirection ValueOf(string name) => ValueOf(ref values, name, static n => new AxisDirection(n));
}
