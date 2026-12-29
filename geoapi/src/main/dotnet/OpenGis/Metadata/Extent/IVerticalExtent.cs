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
using OpenGis.Referencing.Crs;

namespace OpenGis.Metadata.Extent;

/// <summary>
/// Vertical domain of resource.
/// </summary>
/// <remarks>
/// <b>Departure from ISO 19115 (integration):</b> ISO 19115 provides two ways to define a coordinate reference system,
/// with the restriction that only one of those two ways can be used: <c>verticalCRS</c> (from ISO 19111)
/// or <c>verticalCRSId</c> of type <c>MD_ReferenceSystem</c> (from ISO 19115). GeoAPI provides only the first way,
/// in order to have a single CRS framework (the ISO 19111 one).
/// </remarks>
[Uml("EX_VerticalExtent", Specification.Iso19115)]
public interface IVerticalExtent
{
    /// <summary>
    /// Gets the lowest vertical extent contained in the resource.
    /// </summary>
    [Uml("minimumValue", Obligation.Mandatory, Specification.Iso19115)]
    double MinimumValue { get; }

    /// <summary>
    /// Gets the highest vertical extent contained in the resource.
    /// </summary>
    [Uml("maximumValue", Obligation.Mandatory, Specification.Iso19115)]
    double MaximumValue { get; }

    /// <summary>
    /// Gets the vertical coordinate reference system to which the maximum and minimum elevation values are measured.
    /// The CRS identification includes the unit of measure.
    /// </summary>
    /// <remarks>
    /// This property is conditional in ISO 19115-1 but mandatory in GeoAPI
    /// because the alternative (<c>verticalCRSId</c>) is intentionally omitted.
    /// </remarks>
    [Uml("verticalCRS", Obligation.Conditional, Specification.Iso19115)]
    IVerticalCrs VerticalCrs { get; }
}
