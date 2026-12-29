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
/// A domain in which <see cref="IGenericName">names</see> are defined.
/// </summary>
/// <remarks>
/// Every <see cref="IGenericName"/> must be valid in a namespace. For an <see cref="ILocalName"/>, this means
/// that the name must exist in the current namespace. For an <see cref="IScopedName"/>, this means:
/// <list type="number">
///   <item>The <see cref="IScopedName.Head">head</see> of a scoped name must be a local name
///         which is valid in this namespace.</item>
///   <item>The <see cref="IScopedName.Tail">tail</see> must either be a local name which is valid in the namespace
///         associated with the head, or another scoped name with these same constraints on head and tail,
///         applied to the namespace associated with the head.</item>
/// </list>
/// </remarks>
// TODO(SWG): Q6 — removed from ISO 19103:2024 (with the whole GenericName family). Kept because Java GeoAPI 4.0
// still has it and IIdentifiedObject.Aliases needs it. The replacement waits for the ISO 19111 revision; revisit last.
[Uml("NameSpace", Specification.Iso19103)]
public interface INameSpace
{
    /// <summary>
    /// Gets whether this namespace is a "top level" namespace. Global, or top-level namespaces
    /// are not contained within another namespace. The global namespace has no parent.
    /// </summary>
    [Uml("isGlobal", Obligation.Mandatory, Specification.Iso19103)]
    bool IsGlobal { get; }

    /// <summary>
    /// Gets the identifier of this namespace. Namespace identifiers shall be
    /// <see cref="IGenericName.ToFullyQualifiedName">fully qualified names</see>,
    /// meaning that <c>Name.Scope.IsGlobal</c> is <see langword="true"/>.
    /// </summary>
    [Uml("name", Obligation.Mandatory, Specification.Iso19103)]
    IGenericName Name { get; }
}
