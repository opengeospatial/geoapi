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

namespace OpenGis.Coordinate;

/// <summary>
/// Metadata required to reference coordinates.
/// A <see cref="ICoordinateReferenceSystem">coordinate reference system</see> (CRS) is mandatory.
/// If the CRS is dynamic, then a coordinate epoch is also mandatory.
/// Whether the CRS is dynamic is determined through the CRS's reference frame definition.
/// </summary>
/// <remarks>
/// The coordinate epoch is not yet available in this interface. It will be added with a default implementation.
/// </remarks>
// TODO(SWG): Q2 — CoordinateEpoch ("coordinateEpoch", conditional) waits for the .NET temporal types.
[Uml("CoordinateMetadata", Specification.Iso19111)]
public interface ICoordinateMetadata
{
    /// <summary>
    /// Gets the coordinate reference system (CRS) in which the coordinate tuples are given.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (ease of use):</b> the ISO specification defines two conditional attributes:
    /// an identifier (<c>crsID</c>) or an association to a CRS object (<c>crs</c>), with the requirement that
    /// at least one of them shall be supplied. GeoAPI retains only the latter for ease of use by client applications,
    /// therefore making this attribute mandatory.
    /// Implementers shall resolve identifiers, for example using <see cref="ICrsAuthorityFactory"/>.
    /// </remarks>
    [Uml("crs", Obligation.Mandatory, Specification.Iso19111)]
    ICoordinateReferenceSystem CoordinateReferenceSystem { get; }
}
