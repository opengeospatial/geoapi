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

namespace OpenGis.Util.Measure;

/// <summary>
/// The result from performing the act of ascertaining the value of a characteristic of some entity:
/// a numerical value associated to a <see cref="IUnitOfMeasure">unit of measurement</see>.
/// </summary>
/// <remarks>
/// The ISO 19103:2015 subtypes such as <c>Length</c> and <c>Angle</c> are not materialized as separate interfaces;
/// the kind of quantity is given by <c>Unit.Kind</c> instead. This interface provides no arithmetic.
/// </remarks>
// TODO(SWG): verify the ISO 19103:2015 §C.4 identifiers of the members (e.g. value, uom) before adding [Uml].
[Uml("Measure", Specification.Iso19103)]
public interface IMeasure
{
    /// <summary>
    /// Gets the numerical value of this measure, expressed in <see cref="Unit"/>.
    /// </summary>
    double Value { get; }

    /// <summary>
    /// Gets the unit of measurement in which <see cref="Value"/> is expressed.
    /// </summary>
    IUnitOfMeasure Unit { get; }
}
