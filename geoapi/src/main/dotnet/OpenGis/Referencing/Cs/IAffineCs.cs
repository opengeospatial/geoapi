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
/// A 2- or 3-dimensional coordinate system in Euclidean space with straight axes
/// that are not necessarily orthogonal.
/// </summary>
/// <remarks>
/// <para>
/// This type of CS can be used by coordinate reference systems of type engineering,
/// potentially in combination with derived CRS.
/// </para>
/// </remarks>
[Uml("AffineCS", Specification.Iso19111)]
public interface IAffineCs : ICoordinateSystem
{
}
