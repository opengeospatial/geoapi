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

namespace OpenGis.Util;

/// <summary>
/// A composite of an <see cref="ILocalName"/> (as head) for locating another namespace,
/// and an <see cref="IGenericName"/> (as tail) valid in that namespace.
/// </summary>
/// <remarks>
/// <para>
/// For example, if this name is <c>"org.opengis.util.Record"</c>, then the <see cref="Head"/> is <c>"org"</c>,
/// the <see cref="Tail"/> is <c>"opengis.util.Record"</c>, the <see cref="Path"/> is <c>"org.opengis.util"</c>
/// and the <see cref="IGenericName.Tip"/> is <c>"Record"</c>.
/// </para>
/// <para>
/// This definition allows for iteration. The tail may be either a local name or another scoped name.
/// If it is a scoped name, then another step towards a remote local name is taken.
/// In this way, a scoped name may represent an arbitrarily distant local name simply by the number of times
/// the <see cref="Tail"/> property evaluates to a scoped name before finally terminating on a local name.
/// </para>
/// <para>
/// A scoped name is the means by which fully qualified names are expressed. However, a scoped name is not,
/// in itself, what is commonly thought of as a <i>fully qualified</i> name: it is one link in the chain,
/// not the entire chain. A scoped name is a fully qualified name only if its
/// <see cref="IGenericName.Scope">scope</see> is <see cref="INameSpace.IsGlobal">global</see>.
/// </para>
/// </remarks>
// TODO(SWG): Q6 — removed from ISO 19103:2024 (with the whole GenericName family). Kept because Java GeoAPI 4.0
// still has it and IIdentifiedObject.Aliases needs it. The replacement waits for the ISO 19111 revision; revisit last.
[Uml("ScopedName", Specification.Iso19103)]
public interface IScopedName : IGenericName
{
    /// <summary>
    /// Gets the first element in the sequence of <see cref="IGenericName.ParsedNames">parsed names</see>.
    /// The head element must exist in the same <see cref="INameSpace">namespace</see> as this scoped name.
    /// In other words, <c>Head.Scope</c> must be equal to <c>this.Scope</c>.
    /// </summary>
    /// <example>If this name is <c>"org.opengis.util.Record"</c>, then the head is <c>"org"</c>.</example>
    [Uml("head", Obligation.Mandatory, Specification.Iso19103)]
    new ILocalName Head { get; }

    /// <inheritdoc cref="Head"/>
    ILocalName IGenericName.Head => Head;

    /// <summary>
    /// Gets every element in the sequence of <see cref="IGenericName.ParsedNames">parsed names</see>
    /// except for the <see cref="Head"/>. In other words, <c>Tail.ParsedNames</c> is equal to
    /// <c>this.ParsedNames</c> without its first element.
    /// </summary>
    [Uml("tail", Obligation.Mandatory, Specification.Iso19103)]
    IGenericName Tail { get; }

    /// <summary>
    /// Gets every element in the sequence of <see cref="IGenericName.ParsedNames">parsed names</see>
    /// except for the <see cref="IGenericName.Tip">tip</see>. In other words, <c>Path.ParsedNames</c> is equal to
    /// <c>this.ParsedNames</c> without its last element.
    /// </summary>
    /// <remarks>
    /// GeoAPI departure (ease of use): this property is not part of the ISO specification.
    /// It has been added as a complement of the ISO <c>tail</c> property.
    /// </remarks>
    IGenericName Path { get; }

    /// <summary>
    /// Returns a culture-independent string representation of this scoped name.
    /// This method encapsulates the domain logic which formats the <see cref="IGenericName.ParsedNames">parsed names</see>
    /// into a legal string representation of the name. There will be variants on this theme.
    /// XML aficionados may require URIs. For .NET types, a dotted notation is more appropriate,
    /// for C++, a double colon, for directories, a forward or reverse slash, and for coordinate reference systems,
    /// it will depend on the mode of expression: URN or <c>Authority:Identifier</c> notation.
    /// </summary>
    /// <returns>The culture-independent string representation of this name.</returns>
    [Uml("scopedName", Obligation.Mandatory, Specification.Iso19103)]
    new string ToString();
}
