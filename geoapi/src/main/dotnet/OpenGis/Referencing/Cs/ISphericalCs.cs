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
/// A 2- or 3-dimensional coordinate system with one distance measured from the origin and two angular coordinates.
/// In the two-dimensional case, the radius is omitted and may be implicitly an ellipsoid surface.
/// Not to be confused with an <see cref="IEllipsoidalCs"/> based on an ellipsoid "degenerated" into a sphere.
/// </summary>
/// <remarks>
/// <para>
/// This type of CS can be used by coordinate reference systems of type geodetic or engineering,
/// potentially in combination with derived CRS.
/// </para>
/// <para>Example of axes with a geocentric CRS:</para>
/// <list type="bullet">
///   <item>Spherical latitude (Θ), <see cref="AxisDirection.North"/>, degree</item>
///   <item>Spherical longitude (Ω), <see cref="AxisDirection.East"/>, degree</item>
///   <item>Geocentric radius (R), <see cref="AxisDirection.Up"/>, metre</item>
/// </list>
/// <para>Example of axes with an engineering CRS:</para>
/// <list type="bullet">
///   <item>Distance (r), <see cref="AxisDirection.AwayFrom"/>, kilometre</item>
///   <item>Longitude (φ), <see cref="AxisDirection.CounterClockwise"/>, degree</item>
///   <item>Elevation (Θ), <see cref="AxisDirection.Up"/>, degree</item>
/// </list>
/// </remarks>
[Uml("SphericalCS", Specification.Iso19111)]
public interface ISphericalCs : ICoordinateSystem
{
}
