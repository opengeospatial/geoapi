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

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Geometric figure that can be used to describe the approximate shape of a planet.
/// For the Earth the ellipsoid is bi-axial with rotation about the polar axis.
/// For other planets, the ellipsoid may be tri-axial.
/// </summary>
/// <remarks>
/// <para>An ellipsoid requires two or three defining parameters:</para>
/// <list type="bullet">
///   <item>The <see cref="SemiMajorAxis">semi-major axis</see>.</item>
///   <item>Either the <see cref="SemiMinorAxis">semi-minor axis</see> or the
///     <see cref="InverseFlattening">inverse flattening</see>.</item>
///   <item>Optionally a <see cref="SemiMedianAxis">semi-median axis</see> (for planetary applications).</item>
/// </list>
/// <para>
/// For some applications, for example small-scale mapping in atlases, a spherical approximation
/// of the geoid's surface is used, requiring only the radius of the sphere to be specified.
/// </para>
/// <para>
/// <b>Departure from ISO 19111 (constraint):</b> ISO 19111 defines the union named <c>secondDefiningParameter</c>
/// as being either <c>semiMinorAxis</c> or <c>inverseFlattening</c>. The union construct does not exist in C#.
/// GeoAPI requires both ellipsoidal parameters, as was done in OGC 01-009. However, implementers could readily permit
/// users to only provide one of the two parameters by creating a class which calculates the second parameter
/// from the first. For precision, GeoAPI imports the <see cref="IsIvfDefinitive"/> attribute from OGC 01-009
/// to enable the user to establish which of the two parameters was used to define the instance.
/// </para>
/// </remarks>
/// <seealso cref="IDatumAuthorityFactory.CreateEllipsoid"/>
/// <seealso cref="IDatumFactory.CreateEllipsoid"/>
/// <seealso cref="IDatumFactory.CreateFlattenedSphere"/>
[Uml("Ellipsoid", Specification.Iso19111)]
public interface IEllipsoid : IIdentifiedObject
{
    /// <summary>
    /// Gets the linear unit of the semi-major, semi-minor and semi-median axis values.
    /// </summary>
    [Uml("getAxisUnit", Obligation.Mandatory, Specification.Ogc01009)]
    IUnitOfMeasure AxisUnit { get; }

    /// <summary>
    /// Gets the length of the semi-major axis of the ellipsoid.
    /// This is the equatorial radius in <see cref="AxisUnit">axis linear unit</see>.
    /// </summary>
    [Uml("semiMajorAxis", Obligation.Mandatory, Specification.Iso19111)]
    double SemiMajorAxis { get; }

    /// <summary>
    /// Gets the length of the semi-median axis of a triaxial ellipsoid,
    /// or <see langword="null"/> if the ellipsoid is biaxial.
    /// </summary>
    [Uml("semiMedianAxis", Obligation.Optional, Specification.Iso19111)]
    double? SemiMedianAxis => null;

    /// <summary>
    /// Gets the length of the semi-minor axis of the ellipsoid.
    /// This is the polar radius in <see cref="AxisUnit">axis linear unit</see>.
    /// </summary>
    [Uml("secondDefiningParameter.semiMinorAxis", Obligation.Conditional, Specification.Iso19111)]
    double SemiMinorAxis { get; }

    /// <summary>
    /// Gets the value of the inverse of the flattening constant.
    /// </summary>
    /// <remarks>
    /// The inverse flattening is related to the equatorial and polar radius by the formula
    /// <c>ivf = equatorial / (equatorial - polar)</c>. For perfect spheres (i.e. if <see cref="IsSphere"/>
    /// is <see langword="true"/>), the <see cref="double.PositiveInfinity"/> value is used.
    /// </remarks>
    [Uml("secondDefiningParameter.inverseFlattening", Obligation.Conditional, Specification.Iso19111)]
    double InverseFlattening { get; }

    /// <summary>
    /// Gets whether the <see cref="InverseFlattening">inverse flattening</see> (IVF) is definitive for this ellipsoid.
    /// If <see langword="false"/>, then the <see cref="SemiMinorAxis">polar radius</see> is definitive.
    /// </summary>
    /// <remarks>
    /// Some ellipsoids use the IVF as the defining value, and calculate the polar radius whenever asked.
    /// Other ellipsoids use the polar radius to calculate the IVF whenever asked.
    /// This distinction can be important to avoid floating-point rounding errors.
    /// </remarks>
    [Uml("CS_Ellipsoid.isIvfDefinitive", Obligation.Mandatory, Specification.Ogc01009)]
    bool IsIvfDefinitive { get; }

    /// <summary>
    /// Gets whether the ellipsoid is degenerate and is actually a sphere.
    /// The sphere is completely defined by the <see cref="SemiMajorAxis">semi-major axis</see>,
    /// which is the radius of the sphere.
    /// </summary>
    [Uml("secondDefiningParameter.isSphere", Obligation.Conditional, Specification.Iso19111)]
    bool IsSphere => SemiMedianAxis is null &&
        (IsIvfDefinitive ? double.IsInfinity(InverseFlattening) : SemiMinorAxis == SemiMajorAxis);
}
