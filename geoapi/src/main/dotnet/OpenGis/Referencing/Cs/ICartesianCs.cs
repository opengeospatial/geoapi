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
/// A 2- or 3-dimensional coordinate system in Euclidean space with orthogonal straight axes.
/// All axes shall have the same length unit of measure.
/// </summary>
/// <remarks>
/// <para>
/// This type of CS can be used by coordinate reference systems of type geodetic, projected or engineering,
/// potentially in combination with derived CRS.
/// </para>
/// <para>Example of axes with a projected CRS:</para>
/// <list type="bullet">
///   <item>Easting (E), <see cref="AxisDirection.East"/>, metre</item>
///   <item>Northing (N), <see cref="AxisDirection.North"/>, metre</item>
/// </list>
/// <para>Example of axes with a geocentric CRS:</para>
/// <list type="bullet">
///   <item>Geocentric X (X), <see cref="AxisDirection.GeocentricX"/>, metre</item>
///   <item>Geocentric Y (Y), <see cref="AxisDirection.GeocentricY"/>, metre</item>
///   <item>Geocentric Z (Z), <see cref="AxisDirection.GeocentricZ"/>, metre</item>
/// </list>
/// <para>Example of axes with an engineering CRS for a station fixed to Earth:</para>
/// <list type="bullet">
///   <item>Site north (x), <see cref="AxisDirection.SouthEast"/>, metre</item>
///   <item>Site east (y), <see cref="AxisDirection.SouthWest"/>, metre</item>
/// </list>
/// <para>Example of axes with an engineering CRS for a moving platform:</para>
/// <list type="bullet">
///   <item>Ahead (x), <see cref="AxisDirection.Forward"/>, metre</item>
///   <item>Right (y), <see cref="AxisDirection.Starboard"/>, metre</item>
///   <item>Down (z), <see cref="AxisDirection.Down"/>, metre</item>
/// </list>
/// </remarks>
[Uml("CartesianCS", Specification.Iso19111)]
public interface ICartesianCs : IAffineCs
{
}
