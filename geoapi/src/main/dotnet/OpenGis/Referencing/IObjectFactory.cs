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
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Metadata.Extent;
using OpenGis.Util;

namespace OpenGis.Referencing;

/// <summary>
/// Base interface for all factories of identified objects.
/// Factories build up complex objects from simpler objects or values.
/// </summary>
/// <remarks>
/// <para>
/// This factory allows applications to make coordinate systems, datums or coordinate reference systems
/// that cannot be created by an <see cref="IAuthorityFactory">authority factory</see>.
/// This factory is very flexible, whereas the authority factory is easier to use.
/// </para>
/// <para>
/// <b>Metadata.</b> All factory methods expect metadata as key-value pairs in a dictionary argument,
/// sometimes followed by one or more arguments of specific types. As a general rule, the dictionary contains
/// metadata having no incidence on the numerical results of coordinate operations, while changes in the other
/// arguments can cause changes in the numerical results. The standard keys are listed below, together with the
/// type of values that implementations should accept. Most metadata are optional,
/// except <see cref="IIdentifiedObject.NameKey"/> which is mandatory.
/// Factory methods shall ignore unknown or unsupported properties.
/// </para>
/// <list type="table">
///   <listheader><term>Standard key</term><description>Value type</description></listheader>
///   <item><term><see cref="IIdentifiedObject.NameKey">"name"</see></term>
///     <description><see cref="IIdentifier"/>. Implementations may also accept <see cref="string"/>
///     (see the convenience keys).</description></item>
///   <item><term><see cref="IIdentifiedObject.AliasKey">"alias"</see></term>
///     <description>Collection of <see cref="IGenericName"/>. Implementations may also accept a single
///     <see cref="IGenericName"/>, a <see cref="string"/> or a collection of strings.</description></item>
///   <item><term><see cref="IIdentifiedObject.IdentifiersKey">"identifiers"</see></term>
///     <description>Collection of <see cref="IIdentifier"/>. Implementations may also accept a single
///     <see cref="IIdentifier"/>.</description></item>
///   <item><term><see cref="IIdentifiedObject.DomainsKey">"domains"</see></term>
///     <description>Collection of <see cref="IObjectDomain"/>. Implementations may also accept a single
///     <see cref="IObjectDomain"/> (see also the convenience keys).</description></item>
///   <item><term><see cref="IIdentifiedObject.RemarksKey">"remarks"</see></term>
///     <description><see cref="IInternationalString"/>. Implementations may also accept <see cref="string"/>
///     (see localization).</description></item>
/// </list>
/// <para>
/// Collections are any <see cref="System.Collections.Generic.IReadOnlyCollection{T}"/>, including arrays.
/// </para>
/// <para>
/// Implementations may allow alternative ways to define the <c>"name"</c> and <c>"domains"</c> properties
/// for user convenience:
/// </para>
/// <list type="table">
///   <listheader><term>Convenience key (non-standard)</term><description>Value type</description></listheader>
///   <item><term><see cref="IIdentifier.AuthorityKey">"authority"</see></term>
///     <description><see cref="ICitation"/> or <see cref="string"/>,
///     for <see cref="IIdentifier.Authority"/>.</description></item>
///   <item><term><see cref="IIdentifier.CodeSpaceKey">"codespace"</see></term>
///     <description><see cref="string"/>, for <see cref="IIdentifier.CodeSpace"/>.</description></item>
///   <item><term><see cref="IIdentifier.VersionKey">"version"</see></term>
///     <description><see cref="string"/>, for <see cref="IIdentifier.Version"/>.</description></item>
///   <item><term><see cref="IObjectDomain.ScopeKey">"scope"</see></term>
///     <description><see cref="IInternationalString"/> or <see cref="string"/> (see localization),
///     for <see cref="IObjectDomain.Scope"/>.</description></item>
///   <item><term><see cref="IObjectDomain.DomainOfValidityKey">"domainOfValidity"</see></term>
///     <description><see cref="IExtent"/>, for <see cref="IObjectDomain.DomainOfValidity"/>.</description></item>
/// </list>
/// <para>
/// <b>Localization.</b> Localizable properties like <c>"remarks"</c> can be specified either as a single
/// <see cref="IInternationalString"/>, or as one or many strings associated to keys suffixed by a language and
/// country code. For example, the <c>"remarks_fr"</c> key stands for remarks in French and the
/// <c>"remarks_fr_CA"</c> key stands for remarks in Canadian French.
/// </para>
/// <para>
/// <b>Departure (harmonization):</b> this interface is not part of any OGC specification. It is added for uniformity,
/// in order to provide a common base interface for all referencing factories producing
/// <see cref="IIdentifiedObject"/> instances.
/// </para>
/// </remarks>
public interface IObjectFactory : IFactory
{
}
