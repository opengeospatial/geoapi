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
using OpenGis.Util;

namespace OpenGis.Metadata.Citation;

/// <summary>
/// Standardized resource reference.
/// </summary>
/// <remarks>
/// This interface currently has only the properties needed by the referencing interfaces.
/// The other ISO 19115 properties will be added with default implementations.
/// </remarks>
// TODO(SWG): Q2 — "date" and "editionDate" wait for the .NET type of PositionInTime (Java Temporal).
[Classifier(Stereotype.DataType)]
[Uml("CI_Citation", Specification.Iso19115)]
public interface ICitation
{
    /// <summary>
    /// Gets the name by which the cited resource is known.
    /// </summary>
    [Uml("title", Obligation.Mandatory, Specification.Iso19115)]
    IInternationalString Title { get; }

    /// <summary>
    /// Gets the short names or other language names by which the cited information is known,
    /// or an empty collection if none.
    /// </summary>
    /// <example>"DCW" as an alternative title for "Digital Chart of the World".</example>
    [Uml("alternateTitle", Obligation.Optional, Specification.Iso19115)]
    IReadOnlyCollection<IInternationalString> AlternateTitles => [];

    /// <summary>
    /// Gets the version of the cited resource, or <see langword="null"/> if none.
    /// </summary>
    [Uml("edition", Obligation.Optional, Specification.Iso19115)]
    IInternationalString? Edition => null;

    /// <summary>
    /// Gets the unique identifiers for the resource, or an empty collection if none.
    /// </summary>
    /// <example>Universal Product Code (UPC), National Stock Number (NSN).</example>
    [Uml("identifier", Obligation.Optional, Specification.Iso19115)]
    IReadOnlyCollection<IIdentifier> Identifiers => [];
}
