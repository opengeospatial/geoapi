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
using System.Collections.Generic;
using OpenGis.Annotation;

namespace OpenGis.Util;

/// <summary>
/// Identifier within a <see cref="INameSpace">namespace</see> for a local object.
/// Local names are names which are directly accessible to and maintained by a namespace.
/// Names are local to one and only one namespace.
/// The namespace within which they are local is indicated by the <see cref="IGenericName.Scope">scope</see>.
/// </summary>
/// <remarks>
/// This interface provides default implementations of <see cref="IGenericName.Depth"/> (always 1),
/// <see cref="IGenericName.ParsedNames"/> (a list containing only this name),
/// <see cref="IGenericName.Head"/> and <see cref="IGenericName.Tip"/> (both this name).
/// </remarks>
// TODO(SWG): Q6 — removed from ISO 19103:2024 (with the whole GenericName family). Kept because Java GeoAPI 4.0
// still has it and IIdentifiedObject.Aliases needs it. The replacement waits for the ISO 19111 revision; revisit last.
[Uml("LocalName", Specification.Iso19103)]
public interface ILocalName : IGenericName
{
    /// <summary>
    /// Gets the number of levels specified by this name, which is always 1 for a local name.
    /// </summary>
    [Uml("depth", Obligation.Mandatory, Specification.Iso19103)]
    int IGenericName.Depth => 1;

    /// <summary>
    /// Gets the sequence of local names. Since this object is itself a local name,
    /// this is always a singleton list containing only this name.
    /// </summary>
    [Uml("parsedName", Obligation.Mandatory, Specification.Iso19103)]
    IReadOnlyList<ILocalName> IGenericName.ParsedNames => [this];

    /// <summary>
    /// Gets this name, since this object is already a local name.
    /// </summary>
    ILocalName IGenericName.Head => this;

    /// <summary>
    /// Gets this name, since this object is already a local name.
    /// </summary>
    ILocalName IGenericName.Tip => this;

    /// <summary>
    /// Returns a culture-independent string representation of this local name.
    /// </summary>
    /// <returns>The culture-independent string representation of this name.</returns>
    [Uml("aName", Obligation.Mandatory, Specification.Iso19103)]
    new string ToString();
}
