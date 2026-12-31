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
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using OpenGis.Annotation;
using OpenGis.Metadata;
using OpenGis.Util;

namespace OpenGis.Referencing;

/// <summary>
/// Identification and remarks information for a reference system or CRS-related object.
/// </summary>
/// <remarks>
/// <para>Identified objects contain the following properties:</para>
/// <list type="bullet">
///   <item>A <see cref="Name">name</see> (e.g. "North American Datum of 1983").</item>
///   <item>Alternative names or <see cref="Aliases">aliases</see> (e.g. "NAD83" abbreviation).</item>
///   <item><see cref="Identifiers">Identifiers</see> allocated by authorities (e.g. a register of geodetic codes
///     and parameters might give the NAD83 datum a unique code of "6269").</item>
///   <item><see cref="Remarks">Remarks</see> about this object, including data source information.</item>
/// </list>
/// <para>
/// Some typical sub-types are geodetic reference frame (e.g. "World Geodetic System 1984"), operation method
/// (e.g. "Mercator (variant A)") and coordinate reference system (e.g. "WGS 84 / World Mercator").
/// </para>
/// <para>
/// When an authority factory is used to create an object, the <see cref="IIdentifier.Authority">authority</see>
/// and <see cref="IIdentifier.Code">authority code</see> values shall be set to the authority name of the factory
/// object, and the authority code supplied by the client, respectively. The other values may or may not be set.
/// If the authority is EPSG, the implementer may consider using the corresponding metadata values in the EPSG tables.
/// </para>
/// </remarks>
[Classifier(Stereotype.Abstract)]
[Uml("IdentifiedObject", Specification.Iso19111)]
public interface IIdentifiedObject
{
    /// <summary>
    /// Key for the <c>"name"</c> property to be given to the <see cref="IObjectFactory"/> <c>Create(…)</c> methods.
    /// It sets the value to be returned by <see cref="Name"/>.
    /// </summary>
    const string NameKey = "name";

    /// <summary>
    /// Key for the <c>"alias"</c> property to be given to the <see cref="IObjectFactory"/> <c>Create(…)</c> methods.
    /// It sets the value to be returned by <see cref="Aliases"/>.
    /// </summary>
    const string AliasKey = "alias";

    /// <summary>
    /// Key for the <c>"identifiers"</c> property to be given to the <see cref="IObjectFactory"/> <c>Create(…)</c>
    /// methods. It sets the value to be returned by <see cref="Identifiers"/>.
    /// </summary>
    const string IdentifiersKey = "identifiers";

    /// <summary>
    /// Key for the <c>"domains"</c> property to be given to the <see cref="IObjectFactory"/> <c>Create(…)</c> methods.
    /// It sets the value to be returned by <see cref="Domains"/>.
    /// </summary>
    const string DomainsKey = "domains";

    /// <summary>
    /// Key for the <c>"remarks"</c> property to be given to the <see cref="IObjectFactory"/> <c>Create(…)</c> methods.
    /// It sets the value to be returned by <see cref="Remarks"/>.
    /// </summary>
    const string RemarksKey = "remarks";

    /// <summary>
    /// Gets the primary name by which this object is identified.
    /// </summary>
    [Uml("name", Obligation.Mandatory, Specification.Iso19111)]
    IIdentifier Name { get; }

    /// <summary>
    /// Gets the alternative names and abbreviations by which this object is identified,
    /// or an empty collection if none.
    /// </summary>
    // TODO(SWG): Q6 — the replacement of IGenericName (removed from ISO 19103:2024) waits for the ISO 19111 revision.
    [Uml("alias", Obligation.Optional, Specification.Iso19111)]
    IReadOnlyCollection<IGenericName> Aliases => [];

    /// <summary>
    /// Gets the identifiers which reference elsewhere the object's defining information,
    /// or an empty set if none.
    /// Alternatively, identifiers by which this object can be referenced.
    /// </summary>
    [Uml("identifier", Obligation.Optional, Specification.Iso19111)]
    IReadOnlySet<IIdentifier> Identifiers => FrozenSet<IIdentifier>.Empty;

    /// <summary>
    /// Gets the usages of this CRS-related object, or an empty collection if none.
    /// A domain includes a scope (description of the primary purpose of this object) together with
    /// a domain of validity (spatial and temporal extent in which the object can be used).
    /// Those properties are paired together for facilitating descriptions of usage such as
    /// "Purpose 1 in area A, purpose 2 in area B".
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (generalization):</b> ISO 19111 defines this property in an <c>ObjectUsage</c>
    /// subtype, so that only datum, coordinate reference system and coordinate operation inherit it.
    /// GeoAPI relaxes this restriction for two reasons:
    /// <list type="bullet">
    ///   <item>A need to specify a scope can also occur in other subtypes. For example, a Minkowski coordinate system
    ///     may want to specify the "For objects moving at relativistic speed" scope.</item>
    ///   <item>The <c>ObjectUsage</c> type name is at odds with the semantics of subclassing as an "is type of"
    ///     hierarchy. A CRS is not a type of object usage; it <em>contains</em> a description of object usage.</item>
    /// </list>
    /// </remarks>
    [Uml("ObjectUsage.domain", Obligation.Optional, Specification.Iso19111)]
    IReadOnlyCollection<IObjectDomain> Domains => [];

    /// <summary>
    /// Gets comments on or information about this object, including data source information,
    /// or <see langword="null"/> if none.
    /// </summary>
    [Uml("remarks", Obligation.Optional, Specification.Iso19111)]
    IInternationalString? Remarks => null;

    /// <summary>
    /// Formats a <i>Well-Known Text</i> (WKT) for this object.
    /// </summary>
    /// <remarks>
    /// <para>Well-Known Texts may come in two formats:</para>
    /// <list type="bullet">
    ///   <item>The current standard, WKT 2, is defined by <see cref="Specification.Iso19162">ISO 19162</see>.</item>
    ///   <item>The legacy format, WKT 1, was defined by <see cref="Specification.Ogc01009">OGC 01-009</see>.</item>
    /// </list>
    /// <para>
    /// Implementations are encouraged to format according to the most recent standard.
    /// This operation may fail if unsupported or if this instance contains elements that do not have
    /// a WKT representation. The default implementation always throws <see cref="NotSupportedException"/>.
    /// </para>
    /// <para>
    /// <b>Departure (extension):</b> this method is not part of the OGC specification. It has been added in order
    /// to provide the converse of the creation of a CRS from a WKT, which is defined in OGC 01-009.
    /// </para>
    /// </remarks>
    /// <returns>The Well-Known Text (WKT) for this object.</returns>
    /// <exception cref="NotSupportedException">This object cannot be formatted as WKT.</exception>
    string ToWkt() => throw new NotSupportedException();
}
