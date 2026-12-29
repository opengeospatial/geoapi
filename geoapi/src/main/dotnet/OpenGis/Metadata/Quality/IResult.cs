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

namespace OpenGis.Metadata.Quality;

/// <summary>
/// Base interface of more specific result classes.
/// At least one data quality result shall be provided for each <see cref="IElement">data quality element</see>.
/// </summary>
/// <remarks>
/// ISO 19157 defines quantitative, conformance, descriptive and coverage results.
/// Those subtypes, and the optional scope and date of a result, are not yet available in this library.
/// The scope and date will be added with default implementations.
/// </remarks>
// TODO: "resultScope" and the result subtypes come with the full metadata (Phase 2).
// TODO(SWG): Q2 — "dateTime" waits for the .NET type of PositionInTime (Java Temporal).
[Classifier(Stereotype.Abstract)]
[Uml("DQ_Result", Specification.Iso19157)]
public interface IResult
{
}
