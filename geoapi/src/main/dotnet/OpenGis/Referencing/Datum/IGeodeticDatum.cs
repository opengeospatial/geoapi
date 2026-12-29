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
using OpenGis.Referencing.Cs;

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Position, scale and orientation of a geocentric Cartesian 3D coordinate system relative to the planet.
/// It may also identify a defined ellipsoid (or sphere) that approximates the shape of the planet
/// and which is centred on and aligned to this geocentric coordinate system.
/// </summary>
/// <seealso cref="IEllipsoid"/>
/// <seealso cref="IPrimeMeridian"/>
/// <seealso cref="IDatumAuthorityFactory.CreateGeodeticDatum"/>
/// <seealso cref="IDatumFactory.CreateGeodeticDatum"/>
// TODO(SWG): the identifier is copied from the Java @UML annotation. The final "e" of "Frame" seems to be missing.
[Uml("GeodeticReferenceFram", Specification.Iso19111)]
public interface IGeodeticDatum : IDatum
{
    /// <summary>
    /// Gets an approximation of the surface of the geoid.
    /// May be <see langword="null"/> if this frame is not used with ellipsoidal coordinate systems.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Because of the area for which the approximation is valid — traditionally regionally, but with the advent of
    /// satellite positioning often globally — the ellipsoid is typically associated with geographic and projected CRS.
    /// </para>
    /// <para>
    /// If the CRS using this frame is associated to an <see cref="IEllipsoidalCs"/>, then the ellipsoid is mandatory.
    /// This is the case of all geographic CRS. But if the CRS is associated to an <see cref="ICartesianCs"/> or
    /// <see cref="ISphericalCs"/>, then the ellipsoid is optional and this property may be <see langword="null"/>
    /// despite its non-nullable type. However, if there is a recommended reference ellipsoid for the reference frame,
    /// then it is advised to return that ellipsoid.
    /// </para>
    /// </remarks>
    [Uml("ellipsoid", Obligation.Conditional, Specification.Iso19111)]
    IEllipsoid Ellipsoid { get; }

    /// <summary>
    /// Gets the origin from which longitude values are specified.
    /// Most geodetic reference frames use Greenwich as their prime meridian.
    /// </summary>
    [Uml("primeMeridian", Obligation.Mandatory, Specification.Iso19111)]
    IPrimeMeridian PrimeMeridian { get; }
}
