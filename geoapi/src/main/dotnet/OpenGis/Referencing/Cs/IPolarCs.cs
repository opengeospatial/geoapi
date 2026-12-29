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
/// A 2-dimensional polar coordinate system.
/// Position is specified by the distance from the origin and the angle
/// between the line from the origin to a point and a reference direction.
/// </summary>
/// <remarks>
/// <para>
/// This type of CS can be used by coordinate reference systems of type engineering,
/// potentially in combination with derived CRS.
/// </para>
/// <para>Example of axes with an engineering CRS:</para>
/// <list type="bullet">
///   <item>Distance (r), <see cref="AxisDirection.AwayFrom"/>, metre</item>
///   <item>Bearing (Θ), <see cref="AxisDirection.Clockwise"/>, degree</item>
/// </list>
/// </remarks>
/// <seealso cref="ICylindricalCs"/>
[Uml("PolarCS", Specification.Iso19111)]
public interface IPolarCs : ICoordinateSystem
{
    /// <summary>
    /// Gets the number of dimensions, which is always 2 for this type of coordinate system.
    /// </summary>
    int ICoordinateSystem.Dimension => 2;
}
