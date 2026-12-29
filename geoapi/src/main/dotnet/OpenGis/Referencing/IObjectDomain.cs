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
using OpenGis.Metadata.Extent;
using OpenGis.Util;

namespace OpenGis.Referencing;

/// <summary>
/// Scope and domain of validity of a CRS-related object.
/// The scope is a description of the primary purpose to which a coordinate reference system,
/// datum or coordinate system is applied. The domain of validity describes the spatial and
/// temporal extent in which the object can be used.
/// </summary>
[Uml("ObjectDomain", Specification.Iso19111)]
public interface IObjectDomain
{
    /// <summary>
    /// Key for the <c>"scope"</c> property to be given to the <see cref="IObjectFactory"/> <c>Create(…)</c> methods.
    /// It can be used as an alternative to <see cref="IIdentifiedObject.DomainsKey"/>
    /// for setting the value to be returned by <see cref="Scope"/>.
    /// </summary>
    const string ScopeKey = "scope";

    /// <summary>
    /// Key for the <c>"domainOfValidity"</c> property to be given to the <see cref="IObjectFactory"/>
    /// <c>Create(…)</c> methods. It can be used as an alternative to <see cref="IIdentifiedObject.DomainsKey"/>
    /// for setting the value to be returned by <see cref="DomainOfValidity"/>.
    /// </summary>
    const string DomainOfValidityKey = "domainOfValidity";

    /// <summary>
    /// Gets the description of usage, or limitations of usage, for which this object is valid.
    /// If unknown, the text should be "not known".
    /// </summary>
    [Uml("scope", Obligation.Mandatory, Specification.Iso19111)]
    IInternationalString Scope { get; }

    /// <summary>
    /// Gets the spatial and temporal extent in which this object is valid.
    /// </summary>
    [Uml("domainOfValidity", Obligation.Mandatory, Specification.Iso19111)]
    IExtent DomainOfValidity { get; }
}
