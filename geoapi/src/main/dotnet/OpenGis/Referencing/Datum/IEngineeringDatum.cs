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

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Identification of the origin of an engineering (or local) coordinate reference system.
/// </summary>
/// <remarks>
/// <para>
/// An engineering datum is used in a region around that origin.
/// This origin can be fixed with respect to the planet (such as a defined point at a construction site),
/// a defined point on a moving object (such as on a road vehicle, vessel, aircraft or spacecraft),
/// or a point used to describe spatial location internally on an image.
/// </para>
/// <para>
/// When used for a region on a planet, engineering CRS use a flat-Earth approximation: corrections for planet-curvature
/// are not applied. Typical applications are for civil engineering construction and building information management.
/// Note that these applications are not restricted to using engineering CRS:
/// they often utilize projected and sometimes geodetic CRS.
/// </para>
/// <para>
/// When used for image internal coordinates, the CRS is not georeferenced. The image can be georeferenced by relating
/// the engineering CRS to a geodetic or projected CRS through a coordinate transformation.
/// </para>
/// </remarks>
/// <seealso cref="IDatumAuthorityFactory.CreateEngineeringDatum"/>
/// <seealso cref="IDatumFactory.CreateEngineeringDatum"/>
[Uml("EngineeringDatum", Specification.Iso19111)]
public interface IEngineeringDatum : IDatum
{
}
