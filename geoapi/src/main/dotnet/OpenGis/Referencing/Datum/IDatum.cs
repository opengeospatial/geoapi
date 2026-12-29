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
using OpenGis.Referencing.Cs;
using OpenGis.Util;

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Specifies the relationship of a coordinate system to an object.
/// </summary>
/// <remarks>
/// <para>
/// For geodetic and vertical coordinate reference systems (CRS), the datum relates the coordinate system to the Earth
/// or other celestial body. With other types of CRS, the datum may relate the coordinate system to another
/// physical or virtual object.
/// </para>
/// <para>
/// A datum uses a parameter or set of parameters that determine the location of the origin of the CRS.
/// Each datum subtype can be associated with only specific types of
/// <see cref="ICoordinateSystem">coordinate systems</see>, documented in the CRS interfaces.
/// </para>
/// </remarks>
/// <seealso cref="ICoordinateSystem"/>
/// <seealso cref="ICoordinateReferenceSystem"/>
// TODO(SWG): Q2 — AnchorEpoch ("anchorEpoch", optional) and PublicationDate ("publicationDate", optional)
// wait for the .NET temporal types. They will have default implementations.
[Classifier(Stereotype.Abstract)]
[Uml("Datum", Specification.Iso19111)]
public interface IDatum : IIdentifiedObject
{
    /// <summary>
    /// Key for the <c>"anchorDefinition"</c> property to be given to the <see cref="IDatumFactory"/>
    /// <c>Create(…)</c> methods. It sets the value to be returned by <see cref="AnchorDefinition"/>.
    /// </summary>
    const string AnchorDefinitionKey = "anchorDefinition";

    /// <summary>
    /// Key for the <c>"anchorEpoch"</c> property to be given to the <see cref="IDatumFactory"/>
    /// <c>Create(…)</c> methods. It sets the epoch at which a static datum matches a dynamic datum
    /// from which it has been derived.
    /// </summary>
    const string AnchorEpochKey = "anchorEpoch";

    /// <summary>
    /// Key for the <c>"publicationDate"</c> property to be given to the <see cref="IDatumFactory"/>
    /// <c>Create(…)</c> methods. It sets the date on which the datum definition was published.
    /// </summary>
    const string PublicationDateKey = "publicationDate";

    /// <summary>
    /// Key for the <c>"conventionalRS"</c> property to be given to the <see cref="IDatumFactory"/>
    /// <c>Create(…)</c> methods. It sets the value to be returned by <see cref="ConventionalRS"/>.
    /// </summary>
    const string ConventionalRSKey = "conventionalRS";

    /// <summary>
    /// Gets a description of the relationship used to anchor the coordinate system to the Earth or alternate object,
    /// or <see langword="null"/> if none.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The definition may include coordinates of an identified point or points.
    /// Also known as the "origin", especially for <see cref="IEngineeringDatum"/>.
    /// </para>
    /// <list type="bullet">
    ///   <item>For <see cref="IGeodeticDatum"/>, the anchor may be a set of station coordinates.
    ///     If the reference frame is dynamic, it will also include coordinate velocities.
    ///     For a traditional geodetic datum, the anchor may be a point known as the fundamental point,
    ///     which is traditionally the point where the relationship between geoid and ellipsoid is defined,
    ///     together with a direction from that point.</item>
    ///   <item>For <see cref="IVerticalDatum"/>, the anchor may be the zero level at one or more defined locations
    ///     or a conventionally defined surface.</item>
    ///   <item>For <see cref="IEngineeringDatum"/>, the anchor may be an identified physical point
    ///     with the orientation defined relative to the object.</item>
    /// </list>
    /// </remarks>
    [Uml("anchorDefinition", Obligation.Optional, Specification.Iso19111)]
    IInternationalString? AnchorDefinition => null;

    /// <summary>
    /// Gets the name, identifier, alias and remarks for the reference system realized by this reference frame,
    /// or <see langword="null"/> if none.
    /// </summary>
    /// <remarks>
    /// Examples: "ITRS" for ITRF88 through ITRF2008 and ITRF2014, or "EVRS" for EVRF2000 and EVRF2007.
    /// All datums that are members of a <see cref="IDatumEnsemble{TDatum}">datum ensemble</see>
    /// shall have the same conventional reference system.
    /// </remarks>
    [Uml("conventionalRS", Obligation.Optional, Specification.Iso19111)]
    IIdentifiedObject? ConventionalRS => null;
}
