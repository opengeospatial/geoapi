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
/// Reference frame in which some of the defining parameters have time dependency.
/// The time-varying parameters can describe time evolution of defining station coordinates.
/// </summary>
/// <remarks>
/// <para>Examples:</para>
/// <list type="bullet">
///   <item>Horizontally: defining station coordinates having linear velocities to account for crustal motion.</item>
///   <item>Vertically: defining station heights having velocity to account for post-glacial isostatic
///     rebound motion.</item>
/// </list>
/// <para>
/// This interface should not be implemented alone, but combined with the <see cref="IGeodeticDatum"/>
/// or <see cref="IVerticalDatum"/> interface.
/// </para>
/// <para>
/// <b>Departure from ISO 19111 (harmonization):</b> ISO 19111 defines two distinct interfaces,
/// <c>DynamicGeodeticReferenceFrame</c> and <c>DynamicVerticalReferenceFrame</c>. GeoAPI defines a single interface
/// for all cases, with the requirement that implementers shall combine this interface with the geodetic or vertical
/// one. This design is similar to derived CRS.
/// </para>
/// </remarks>
// TODO(SWG): Q2 — FrameReferenceEpoch ("frameReferenceEpoch", mandatory) waits for the .NET temporal types.
// Because it is mandatory, adding it will require a change in all implementations of this interface.
[Classifier(Stereotype.Abstract)]
public interface IDynamicReferenceFrame : IDatum
{
}
