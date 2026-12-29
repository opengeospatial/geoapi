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
/// A 1-dimensional coordinate system in which a physical property or function is used as the dimension.
/// This coordinate system uses parameter values or functions to describe the position of a point.
/// That parameter is not inherently spatial. It may be for example the atmospheric pressure.
/// </summary>
/// <remarks>
/// <para>
/// This type of CS can be used by coordinate reference systems of type parametric,
/// potentially in combination with derived CRS.
/// </para>
/// </remarks>
[Uml("ParametricCS", Specification.Iso19111)]
public interface IParametricCs : ICoordinateSystem
{
    /// <summary>
    /// Gets the number of dimensions, which is always 1 for this type of coordinate system.
    /// </summary>
    int ICoordinateSystem.Dimension => 1;
}
