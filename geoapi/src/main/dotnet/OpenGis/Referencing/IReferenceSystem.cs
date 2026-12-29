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

namespace OpenGis.Referencing;

/// <summary>
/// Base interface of reference systems by coordinates or by identifiers.
/// A reference system contains the metadata required to interpret spatial location information unambiguously.
/// </summary>
/// <remarks>
/// <para>Two methods to describe spatial location are distinguished:</para>
/// <list type="bullet">
///   <item>Spatial referencing by geographic identifier. Geographic identifiers are location descriptors
///     such as addresses and grid indexes.</item>
///   <item>Spatial referencing by coordinates. This specialized case is handled by the
///     coordinate reference system subtype.</item>
/// </list>
/// <para>Reference systems contain the following properties, inherited from <see cref="IIdentifiedObject"/>:</para>
/// <list type="bullet">
///   <item>A <see cref="IIdentifiedObject.Name">name</see> (e.g. "WGS 84 / World Mercator").</item>
///   <item>Alternative names or <see cref="IIdentifiedObject.Aliases">aliases</see>, sometimes used for abbreviations.</item>
///   <item><see cref="IIdentifiedObject.Identifiers">Identifiers</see> allocated by authorities (e.g. "EPSG:3395").</item>
///   <item>The <see cref="IObjectDomain.DomainOfValidity">domain of validity</see> in which this reference system
///     is valid (e.g. "World - between 80°S and 84°N").</item>
///   <item>The <see cref="IObjectDomain.Scope">scope</see> or intended usage for this reference system
///     (e.g. "Very small scale mapping").</item>
///   <item><see cref="IIdentifiedObject.Remarks">Remarks</see> about this object, including data source information
///     (e.g. "Euro-centric view of world excluding polar areas").</item>
/// </list>
/// <para>
/// <b>Departure from ISO 19115 (harmonization):</b> the type defined in ISO 19115:2019 has no relationship with
/// ISO 19111. But in the ISO 19115:2003 version, it was the parent of CRS definitions. GeoAPI follows that spirit
/// by defining this type as a subtype of <see cref="IIdentifiedObject"/> and the common parent of
/// coordinate reference systems and reference systems using identifiers.
/// </para>
/// </remarks>
[Uml("MD_ReferenceSystem", Specification.Iso19115)]
public interface IReferenceSystem : IIdentifiedObject
{
    /// <summary>
    /// Gets the type of this reference system, or <see langword="null"/> if unknown.
    /// </summary>
    /// <remarks>
    /// The value depends on the subtype of this reference system and, in the case of a compound CRS,
    /// on the type of each component. It may also depend on the type and number of dimensions
    /// of the associated coordinate system.
    /// </remarks>
    /// <seealso cref="ReferenceSystemType.IsInstance"/>
    [Uml("referenceSystemType", Obligation.Optional, Specification.Iso19115)]
    ReferenceSystemType? ReferenceSystemType
    {
        get
        {
            foreach (ReferenceSystemType candidate in ReferenceSystemType.Values)
            {
                if (candidate.IsInstance(this))
                {
                    return candidate;
                }
            }

            return null;
        }
    }
}
