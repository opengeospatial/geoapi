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
using OpenGis.Referencing.Datum;

namespace OpenGis.Referencing.Crs;

/// <summary>
/// A 2- or 3-dimensional CRS based on an ellipsoidal approximation of the geoid.
/// This provides an accurate representation of the geometry of geographic features
/// for a large portion of the planet's surface.
/// </summary>
/// <remarks>
/// <para>
/// A 2D geographic CRS is used when positions of features are described on the surface of the reference ellipsoid.
/// A 3D geographic CRS is used when positions are described on, above or below the reference ellipsoid.
/// </para>
/// <para>
/// A geographic CRS is not suitable for mapmaking on a planar surface, because it describes geometry
/// on a curved surface. It is impossible to represent such geometry in a Euclidean plane without introducing
/// distortions. The need to control these distortions has given rise to the development
/// of <see cref="IProjectedCrs"/>.
/// </para>
/// <para>
/// The <see cref="IGeodeticDatum"/> associated to this CRS must have an <see cref="IEllipsoid"/>. I.e., the ellipsoid
/// is generally optional but becomes mandatory in the context of a geographic CRS.
/// This type of CRS can be used with coordinate systems of type <see cref="IEllipsoidalCs"/> only.
/// </para>
/// </remarks>
/// <seealso cref="ICrsAuthorityFactory.CreateGeographicCrs"/>
[Uml("GeographicCRS", Specification.Iso19111)]
public interface IGeographicCrs : IGeodeticCrs
{
    /// <summary>
    /// Gets the coordinate system, which shall be ellipsoidal.
    /// </summary>
    [Uml("coordinateSystem", Obligation.Mandatory, Specification.Iso19111)]
    new IEllipsoidalCs CoordinateSystem { get; }

    /// <inheritdoc/>
    ICoordinateSystem ISingleCrs.CoordinateSystem => CoordinateSystem;
}
