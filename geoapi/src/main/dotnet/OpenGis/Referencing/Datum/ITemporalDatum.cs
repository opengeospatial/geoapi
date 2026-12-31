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

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Definition of the relationship of a temporal coordinate system to an object.
/// The object is usually time on Earth.
/// </summary>
/// <remarks>
/// <b>Departure from ISO 19111 (integration):</b> the <c>calendar</c> attribute is omitted because the handling
/// of calendar systems is delegated to the platform.
/// </remarks>
/// <seealso cref="IDatumAuthorityFactory.CreateTemporalDatum"/>
// TODO(SWG): Q2 — Origin ("origin", mandatory) waits for the .NET temporal types.
// Because it is mandatory, adding it will require a change in all implementations of this interface.
[Uml("TemporalDatum", Specification.Iso19111)]
public interface ITemporalDatum : IDatum
{
}
