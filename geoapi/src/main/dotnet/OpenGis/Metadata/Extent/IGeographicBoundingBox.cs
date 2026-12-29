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
/// Geographic position of the resource. This is only an approximate reference,
/// so specifying the coordinate reference system is unnecessary.
/// A precision up to 2 decimal places is usually sufficient.
/// </summary>
[Uml("EX_GeographicBoundingBox", Specification.Iso19115)]
public interface IGeographicBoundingBox : IGeographicExtent
{
    /// <summary>
    /// Gets the western-most coordinate of the limit of the resource extent.
    /// The value is a longitude between -180° and +180°, in decimal degrees (positive east).
    /// </summary>
    [Uml("westBoundLongitude", Obligation.Mandatory, Specification.Iso19115)]
    double WestBoundLongitude { get; }

    /// <summary>
    /// Gets the eastern-most coordinate of the limit of the resource extent.
    /// The value is a longitude between -180° and +180°, in decimal degrees (positive east).
    /// </summary>
    [Uml("eastBoundLongitude", Obligation.Mandatory, Specification.Iso19115)]
    double EastBoundLongitude { get; }

    /// <summary>
    /// Gets the southern-most coordinate of the limit of the resource extent.
    /// The value is a latitude between -90° and +90°, in decimal degrees (positive north).
    /// </summary>
    [Uml("southBoundLatitude", Obligation.Mandatory, Specification.Iso19115)]
    double SouthBoundLatitude { get; }

    /// <summary>
    /// Gets the northern-most coordinate of the limit of the resource extent.
    /// The value is a latitude between -90° and +90°, in decimal degrees (positive north).
    /// </summary>
    [Uml("northBoundLatitude", Obligation.Mandatory, Specification.Iso19115)]
    double NorthBoundLatitude { get; }
}
