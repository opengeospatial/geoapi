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

namespace OpenGis.Referencing.Cs;

/// <summary>
/// A 2- or 3-dimensional coordinate system for use with geodetic CRS.
/// Position is specified by geodetic latitude, geodetic longitude, and (in the 3D case) ellipsoidal height.
/// </summary>
/// <remarks>
/// <para>
/// This type of CS can be used by coordinate reference systems of type geographic,
/// potentially in combination with derived CRS.
/// </para>
/// <para>Example of axes with a two-dimensional geographic CRS:</para>
/// <list type="bullet">
///   <item>Geodetic latitude (φ), <see cref="AxisDirection.North"/>, degree</item>
///   <item>Geodetic longitude (λ), <see cref="AxisDirection.East"/>, degree</item>
/// </list>
/// <para>Example of axes with a three-dimensional geographic CRS:</para>
/// <list type="bullet">
///   <item>Geodetic latitude (φ), <see cref="AxisDirection.North"/>, degree</item>
///   <item>Geodetic longitude (λ), <see cref="AxisDirection.East"/>, degree</item>
///   <item>Ellipsoidal height (h), <see cref="AxisDirection.Up"/>, metre</item>
/// </list>
/// </remarks>
[Uml("EllipsoidalCS", Specification.Iso19111)]
public interface IEllipsoidalCs : ICoordinateSystem
{
}
