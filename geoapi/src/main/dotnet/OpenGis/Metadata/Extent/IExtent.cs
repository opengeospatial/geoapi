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
using System.Collections.Generic;
using OpenGis.Annotation;
using OpenGis.Util;

namespace OpenGis.Metadata.Extent;

/// <summary>
/// Information about the spatial, vertical and temporal extent of the resource.
/// </summary>
/// <remarks>
/// ISO 19115 defines four conditional properties: description, geographic elements, vertical elements
/// and temporal elements. At least one of the four shall be provided.
/// The temporal elements are not yet available in this interface.
/// They will be added with a default implementation.
/// </remarks>
// TODO(SWG): Q2 — TemporalElements ("temporalElement") waits for the .NET temporal types.
[Classifier(Stereotype.DataType)]
[Uml("EX_Extent", Specification.Iso19115)]
public interface IExtent
{
    /// <summary>
    /// Gets the spatial and temporal extent for the referring object, or <see langword="null"/> if none.
    /// </summary>
    /// <remarks>
    /// Mandatory if the geographic, vertical and temporal elements are not provided.
    /// </remarks>
    [Uml("description", Obligation.Conditional, Specification.Iso19115)]
    IInternationalString? Description => null;

    /// <summary>
    /// Gets the geographic component of the extent of the referring object, or an empty collection if none.
    /// </summary>
    /// <remarks>
    /// Mandatory if the description, vertical and temporal elements are not provided.
    /// </remarks>
    [Uml("geographicElement", Obligation.Conditional, Specification.Iso19115)]
    IReadOnlyCollection<IGeographicExtent> GeographicElements => [];

    /// <summary>
    /// Gets the vertical component of the extent of the referring object, or an empty collection if none.
    /// </summary>
    /// <remarks>
    /// Mandatory if the description, geographic and temporal elements are not provided.
    /// </remarks>
    [Uml("verticalElement", Obligation.Conditional, Specification.Iso19115)]
    IReadOnlyCollection<IVerticalExtent> VerticalElements => [];
}
