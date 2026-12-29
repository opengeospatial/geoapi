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
using OpenGis.Metadata.Citation;

namespace OpenGis.Util;

/// <summary>
/// Base interface for all factories.
/// </summary>
/// <remarks>
/// <para>
/// Factories can be grouped in two categories. Authority factories create objects from a compact string
/// defined by an authority. Object factories allow applications to make objects that cannot be created
/// by an authority factory. Object factories are very flexible, whereas authority factories are easier to use.
/// </para>
/// <para>
/// <b>Departure (harmonization):</b> this interface is not part of the OGC specification.
/// It is added for uniformity, in order to provide a common base interface for all factories.
/// </para>
/// </remarks>
public interface IFactory
{
    /// <summary>
    /// Gets the vendor responsible for creating this factory implementation.
    /// Many implementations may be available for the same factory interface.
    /// </summary>
    /// <exception cref="FactoryException">An error occurred while fetching the vendor information.</exception>
    ICitation Vendor { get; }
}
