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

namespace OpenGis.Metadata.Extent;

/// <summary>
/// Base interface for the geographic area of the resource.
/// </summary>
[Classifier(Stereotype.Abstract)]
[Uml("EX_GeographicExtent", Specification.Iso19115)]
public interface IGeographicExtent
{
    /// <summary>
    /// Gets whether the geographic extent encompasses an area covered by the data (inclusion)
    /// or an area where data is not present (exclusion).
    /// The value is <see langword="true"/> for inclusion, <see langword="false"/> for exclusion,
    /// or <see langword="null"/> if unspecified. An unspecified value should be interpreted as inclusion.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19115 (rename):</b> the ISO identifier is <c>extentTypeCode</c>, with value 1
    /// for inclusion and 0 for exclusion. GeoAPI uses a name which better expresses the meaning of the value.
    /// </remarks>
    [Uml("extentTypeCode", Obligation.Optional, Specification.Iso19115)]
    bool? Inclusion => null;
}
