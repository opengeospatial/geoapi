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
using OpenGis.Annotation;
using OpenGis.Util.Measure;

namespace OpenGis.Referencing.Cs;

/// <summary>
/// Definition of a coordinate system axis.
/// Each axis is characterized by a unique combination of name, abbreviation, direction and unit.
/// </summary>
/// <remarks>
/// <para>
/// <b>Axis name.</b> Usage of coordinate system axis names is constrained by geodetic custom in a number of cases,
/// depending mainly on the coordinate reference system type. These constraints are shown below.
/// This constraint works in two directions; for example the names "geodetic latitude" and "geodetic longitude"
/// shall be used to designate the coordinate axis names associated with a geographic coordinate reference system.
/// Conversely, these names shall not be used in any other context.
/// </para>
/// <list type="table">
///   <listheader><term>CS and CRS</term><description>Permitted coordinate system axis names</description></listheader>
///   <item><term>Cartesian CS, geodetic CRS</term>
///     <description>"geocentric X", "geocentric Y", "geocentric Z"</description></item>
///   <item><term>Cartesian CS, projected CRS</term>
///     <description>"easting" or "westing", "northing" or "southing", "ellipsoidal height" (if 3D)</description></item>
///   <item><term>Ellipsoidal CS, geographic CRS</term>
///     <description>"geodetic latitude", "geodetic longitude", "ellipsoidal height" (if 3D)</description></item>
///   <item><term>Spherical CS, geodetic CRS</term>
///     <description>"spherical latitude", "spherical longitude", "geocentric radius" (if 3D)</description></item>
///   <item><term>Spherical CS, geodetic CRS</term>
///     <description>"geocentric latitude", "geodetic longitude", "geocentric radius" (if 3D)</description></item>
///   <item><term>Spherical CS, geodetic CRS</term>
///     <description>"geocentric co-latitude", "geodetic longitude", "geocentric radius" (if 3D)</description></item>
///   <item><term>Vertical CS, vertical CRS</term>
///     <description>"depth" or "gravity-related height"</description></item>
/// </list>
/// <para>
/// Parametric, temporal and engineering coordinate reference systems may make use of names specific
/// to the local context or custom and are therefore not included as constraints in the above list.
/// </para>
/// <para>
/// <b>Axis direction.</b> The <see cref="Direction">direction</see> of the coordinate axes is often only approximate.
/// Two geographic coordinate reference systems will make use of the same ellipsoidal coordinate system.
/// These coordinate systems are associated with the planet through two different geodetic reference frames,
/// which may lead to the two systems being slightly rotated with respect to each other.
/// </para>
/// </remarks>
/// <seealso cref="ICoordinateSystem"/>
/// <seealso cref="ICsAuthorityFactory.CreateCoordinateSystemAxis"/>
/// <seealso cref="ICsFactory.CreateCoordinateSystemAxis"/>
[Uml("CoordinateSystemAxis", Specification.Iso19111)]
public interface ICoordinateSystemAxis : IIdentifiedObject
{
    /// <summary>
    /// Gets the abbreviation used for this coordinate system axis.
    /// This abbreviation is also used to identify the coordinates in coordinate tuple.
    /// Examples are "X" and "Y".
    /// </summary>
    [Uml("axisAbbrev", Obligation.Mandatory, Specification.Iso19111)]
    string Abbreviation { get; }

    /// <summary>
    /// Gets the direction of this coordinate system axis. In the case of Cartesian projected
    /// coordinates, this is the direction of this coordinate system axis locally.
    /// Examples: <see cref="AxisDirection.North"/> or <see cref="AxisDirection.South"/>,
    /// <see cref="AxisDirection.East"/> or <see cref="AxisDirection.West"/>,
    /// <see cref="AxisDirection.Up"/> or <see cref="AxisDirection.Down"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Within any set of coordinate system axes, only one of each pair of terms can be used.
    /// For planet-fixed coordinate reference systems, this direction is often approximate
    /// and intended to provide a human interpretable meaning to the axis.
    /// When a geodetic reference frame is used, the precise directions of the axes may therefore
    /// vary slightly from this approximate direction.
    /// </para>
    /// <para>
    /// Note that an engineering CRS often requires specific descriptions of the directions
    /// of its coordinate system axes.
    /// </para>
    /// </remarks>
    [Uml("axisDirection", Obligation.Mandatory, Specification.Iso19111)]
    AxisDirection Direction { get; }

    /// <summary>
    /// Gets the unit of measure used for this coordinate system axis.
    /// The value of a coordinate in a coordinate tuple shall be recorded using this unit of measure,
    /// whenever those coordinates use a coordinate reference system that uses a coordinate system
    /// that uses this axis.
    /// </summary>
    /// <remarks>
    /// This property may be <see langword="null"/> if this axis is part of an ordinal CS
    /// (a coordinate system in which axes use <see cref="CoordinateDataType.Integer">integer values</see>)
    /// and in the case of an <see cref="ITemporalCs"/> using <see cref="CoordinateDataType.DateTime">date-time</see>.
    /// This property is mandatory for all other cases.
    /// </remarks>
    [Uml("axisUnitID", Obligation.Conditional, Specification.Iso19111)]
    IUnitOfMeasure? Unit { get; }

    /// <summary>
    /// Gets the minimum value normally allowed for this axis, in the <see cref="Unit">unit of measure for the axis</see>.
    /// If there is no minimum value, then this property is <see cref="double.NegativeInfinity"/>.
    /// </summary>
    [Uml("minimumValue", Obligation.Optional, Specification.Iso19111)]
    double MinimumValue => double.NegativeInfinity;

    /// <summary>
    /// Gets the maximum value normally allowed for this axis, in the <see cref="Unit">unit of measure for the axis</see>.
    /// If there is no maximum value, then this property is <see cref="double.PositiveInfinity"/>.
    /// </summary>
    [Uml("maximumValue", Obligation.Optional, Specification.Iso19111)]
    double MaximumValue => double.PositiveInfinity;

    /// <summary>
    /// Gets the meaning of the axis value range specified by the minimum and maximum values,
    /// or <see langword="null"/> if none.
    /// </summary>
    /// <remarks>
    /// This property shall be omitted when both minimum and maximum values are omitted.
    /// It may be included when minimum and/or maximum values are included.
    /// If this property is omitted when minimum or maximum values are included, the meaning is unspecified.
    /// </remarks>
    [Uml("rangeMeaning", Obligation.Conditional, Specification.Iso19111)]
    RangeMeaning? RangeMeaning => null;
}
