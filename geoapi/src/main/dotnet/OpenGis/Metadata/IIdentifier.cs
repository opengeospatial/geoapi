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
using OpenGis.Metadata.Citation;
using OpenGis.Util;

namespace OpenGis.Metadata;

/// <summary>
/// Value uniquely identifying an object within a namespace.
/// </summary>
/// <example>
/// For the WGS 84 geographic coordinate reference system, <see cref="Code"/> is <c>"4326"</c>,
/// <see cref="CodeSpace"/> is <c>"EPSG"</c>, <see cref="Description"/> is <c>"WGS 84"</c>
/// and <see cref="Authority"/> is the IOGP geodetic committee.
/// </example>
[Classifier(Stereotype.DataType)]
[Uml("MD_Identifier", Specification.Iso19115)]
public interface IIdentifier
{
    /// <summary>
    /// Key for the <c>"authority"</c> property to be given to the object factory <c>Create(…)</c> methods.
    /// It sets the value to be returned by <see cref="Authority"/>.
    /// </summary>
    const string AuthorityKey = "authority";

    /// <summary>
    /// Key for the <c>"code"</c> property to be given to the object factory <c>Create(…)</c> methods.
    /// It sets the value to be returned by <see cref="Code"/>.
    /// </summary>
    const string CodeKey = "code";

    /// <summary>
    /// Key for the <c>"codespace"</c> property to be given to the object factory <c>Create(…)</c> methods.
    /// It sets the value to be returned by <see cref="CodeSpace"/>.
    /// </summary>
    const string CodeSpaceKey = "codespace";

    /// <summary>
    /// Key for the <c>"version"</c> property to be given to the object factory <c>Create(…)</c> methods.
    /// It sets the value to be returned by <see cref="Version"/>.
    /// </summary>
    const string VersionKey = "version";

    /// <summary>
    /// Key for the <c>"description"</c> property to be given to the object factory <c>Create(…)</c> methods.
    /// It sets the value to be returned by <see cref="Description"/>.
    /// </summary>
    const string DescriptionKey = "description";

    /// <summary>
    /// Gets the person or party responsible for maintenance of the namespace,
    /// or <see langword="null"/> if none.
    /// </summary>
    [Uml("authority", Obligation.Optional, Specification.Iso19115)]
    ICitation? Authority => null;

    /// <summary>
    /// Gets the alphanumeric value identifying an instance in the namespace.
    /// It should avoid characters that are not legal in URLs.
    /// </summary>
    /// <example><c>"4326"</c>.</example>
    [Uml("code", Obligation.Mandatory, Specification.Iso19115)]
    string Code { get; }

    /// <summary>
    /// Gets the identifier or namespace in which the code is valid, or <see langword="null"/> if none.
    /// </summary>
    /// <example><c>"EPSG"</c>.</example>
    [Uml("codeSpace", Obligation.Optional, Specification.Iso19115)]
    string? CodeSpace => null;

    /// <summary>
    /// Gets the version identifier for the namespace, as specified by the code authority,
    /// or <see langword="null"/> if none.
    /// When appropriate, the edition is identified by the effective date, coded using ISO 8601 date format.
    /// </summary>
    /// <example>The version of the underlying EPSG database.</example>
    [Uml("version", Obligation.Optional, Specification.Iso19115)]
    string? Version => null;

    /// <summary>
    /// Gets the natural language description of the meaning of the code value, or <see langword="null"/> if none.
    /// </summary>
    /// <example>For code space <c>"EPSG"</c> and code <c>"4326"</c>, the description can be "WGS 84".</example>
    [Uml("description", Obligation.Optional, Specification.Iso19115)]
    IInternationalString? Description => null;
}
