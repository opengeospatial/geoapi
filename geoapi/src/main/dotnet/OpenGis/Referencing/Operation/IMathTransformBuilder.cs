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
using OpenGis.Parameter;
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Datum;
using OpenGis.Util;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// Builder of a parameterized math transform using a method identified by a name or code.
/// A builder instance is created by a call to <see cref="IMathTransformFactory.CreateBuilder"/>.
/// </summary>
/// <remarks>
/// <para>
/// The <see cref="Parameters">parameters</see> are set to default values and should be modified in-place by the caller.
/// If the transform requires semi-major and semi-minor axis lengths, those parameters can be set directly
/// or <see cref="SetSourceAxes">indirectly</see>. Then, the transform is created by a call to <see cref="Create"/>.
/// </para>
/// <para>
/// By default, the source and target axes of a parameterized transform are normalized to east, north, up (if applicable)
/// directions in that order, with angular and linear units in degrees and meters respectively. However, this requirement
/// becomes ambiguous when different axis orientations are embedded in operation methods such as "Transverse Mercator
/// (South Orientated)" (EPSG:9808). For avoiding ambiguities, the source and target axes can be explicitly specified.
/// </para>
/// <para>
/// The builder does <em>not</em> handle changes of prime meridian or anything else related to datum. Datum changes have
/// dedicated operation methods, for example "Longitude rotation" (EPSG:9601) for changing the prime meridian.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// IMathTransformBuilder builder = factory.CreateBuilder("Transverse Mercator");
/// IParameterValueGroup parameters = builder.Parameters;
///
/// // Set the parameter values for UTM zone 54N.
/// parameters.GetParameter("Longitude of natural origin").SetValue(141);
/// parameters.GetParameter("Scale factor at natural origin").SetValue(0.9996);
/// parameters.GetParameter("False easting").SetValue(500000);
///
/// // Set indirectly the "semi_major" and "semi_minor" parameters.
/// builder.SetSourceAxes(null, ellipsoid);
/// IMathTransform transform = builder.Create();
/// </code>
/// </example>
public interface IMathTransformBuilder
{
    /// <summary>
    /// Gets the operation method used for creating the math transform from the parameter values,
    /// or <see langword="null"/> if unknown.
    /// This information may be known or accurate only after <see cref="Create"/> has been called.
    /// </summary>
    IOperationMethod? Method => null;

    /// <summary>
    /// Gets the parameter values of the transform to create.
    /// Those parameters are initialized to default values, which may depend on the implementation or method.
    /// User-supplied values should be set directly in this group.
    /// </summary>
    IParameterValueGroup Parameters { get; }

    /// <summary>
    /// Gives hints about axis lengths and their orientations in input coordinates.
    /// The default implementation does nothing.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The action performed by this call depends on the <see cref="Method">operation method</see>. For map
    /// projections, the action may include setting the "semi_major" and "semi_minor" parameters to the axis lengths
    /// of the ellipsoid. For geodetic datum shifts, the action may be similar but with different parameter names:
    /// "src_semi_major" and "src_semi_minor".
    /// Other operation methods may ignore the arguments.
    /// </para>
    /// <para>
    /// By default, the source axes of a parameterized transform are normalized to east, north, up (if applicable)
    /// directions with units in degrees and meters. If this requirement is ambiguous, for example because the operation
    /// method uses incompatible axis directions or units, then the <paramref name="cs"/> argument should be non-null
    /// for allowing the implementation to resolve that ambiguity.
    /// </para>
    /// </remarks>
    /// <param name="cs">The coordinate system defining source axis order and units,
    /// or <see langword="null"/> if none.</param>
    /// <param name="ellipsoid">The ellipsoid providing source semi-axis lengths,
    /// or <see langword="null"/> if none.</param>
    void SetSourceAxes(ICoordinateSystem? cs, IEllipsoid? ellipsoid)
    {
    }

    /// <summary>
    /// Gives hints about axis lengths and their orientations in output coordinates.
    /// The default implementation does nothing.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The action performed by this call depends on the <see cref="Method">operation method</see>. For datum
    /// shifts, the action may include setting the "tgt_semi_major" and "tgt_semi_minor" parameters to the axis lengths
    /// of the ellipsoid.
    /// Other operation methods may ignore the arguments.
    /// </para>
    /// <para>
    /// By default, the target axes of a parameterized transform are normalized to east, north, up (if applicable)
    /// directions with units in degrees and meters. If this requirement is ambiguous, for example because the operation
    /// method uses incompatible axis directions or units, then the <paramref name="cs"/> argument should be non-null
    /// for allowing the implementation to resolve that ambiguity.
    /// </para>
    /// </remarks>
    /// <param name="cs">The coordinate system defining target axis order and units,
    /// or <see langword="null"/> if none.</param>
    /// <param name="ellipsoid">The ellipsoid providing target semi-axis lengths,
    /// or <see langword="null"/> if none.</param>
    void SetTargetAxes(ICoordinateSystem? cs, IEllipsoid? ellipsoid)
    {
    }

    /// <summary>
    /// Creates the parameterized transform. The parameter values should have been set on the
    /// <see cref="Parameters"/> group before calling this method.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Cartographic projections are used by projected CRS to map geographic coordinates (e.g., longitude and latitude)
    /// into (easting, northing) coordinates.
    /// By default, cartographic projections created through this method will have the following properties:
    /// </para>
    /// <list type="bullet">
    ///   <item>Converts from (longitude, latitude) coordinates to (easting, northing).</item>
    ///   <item>All angles are assumed to be degrees, and all distances are assumed to be meters.</item>
    ///   <item>The domain shall be a subset of [-180, 180) × (-90, 90).</item>
    ///   <item>Axis directions are usually (<see cref="AxisDirection.East">east</see>,
    ///     <see cref="AxisDirection.North">north</see>), but exceptions may exist for some operation methods like
    ///     "Lambert Conic Conformal (West Orientated)" (EPSG:9826) or "Transverse Mercator (South Orientated)"
    ///     (EPSG:9808).</item>
    /// </list>
    /// <para>
    /// Some projected CRS have different properties. For example, in Europe some projected CRS use grads instead of
    /// degrees, and often the base geographic CRS is (latitude, longitude) instead of (longitude, latitude).
    /// This means that the cartographic projection is often used as a single step in a series of conversions, where the
    /// other steps change units and swap coordinates. If source and/or target axes have been specified,
    /// then this method shall concatenate those other steps.
    /// </para>
    /// </remarks>
    /// <returns>The parameterized transform.</returns>
    /// <exception cref="FactoryException">The transform creation failed. This exception is thrown if some
    /// required parameters have not been supplied, or have illegal values.</exception>
    [Uml("MathTransformFactory.createParameterizedTransform", Obligation.Mandatory, Specification.Ogc01009)]
    IMathTransform Create();
}
