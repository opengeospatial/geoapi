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
/// Description of the geographic area using identifiers.
/// Geographic identifiers are described in ISO 19112.
/// </summary>
[Uml("EX_GeographicDescription", Specification.Iso19115)]
public interface IGeographicDescription : IGeographicExtent
{
    /// <summary>
    /// Gets the identifier used to represent a geographic area.
    /// </summary>
    [Uml("geographicIdentifier", Obligation.Mandatory, Specification.Iso19115)]
    IIdentifier GeographicIdentifier { get; }
}
