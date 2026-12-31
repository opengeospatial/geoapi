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
using OpenGis.Annotation;

namespace OpenGis.Util;

/// <summary>
/// A local name that references an object type in some schema.
/// Can be used as the name of a record type, the name of a feature type,
/// the name of a data quality result type or the <see cref="IMemberName.AttributeType">name of a member type</see>,
/// among other usages.
/// </summary>
/// <remarks>
/// <para>
/// It is sometimes useful to establish a bidirectional mapping between type names and .NET types.
/// For types defined by an OGC/ISO standard, the type name should be the
/// <see cref="UmlAttribute.Identifier">UML identifier</see> in the "OGC" <see cref="IGenericName.Scope">namespace</see>.
/// That namespace is consistent with the data type URN standard values
/// (<c>https://schemas.opengis.net/definitions/1.1.0/dataType.xml</c>):
/// </para>
/// <list type="table">
///   <listheader><term>.NET type</term><description>Scoped type name (data type URN standard value)</description></listheader>
///   <item><term><see cref="bool"/></term><description><c>OGC:Boolean</c> (<c>urn:ogc:def:dataType:OGC:1.1:boolean</c>)</description></item>
///   <item><term><see cref="int"/></term><description><c>OGC:Integer</c> (<c>urn:ogc:def:dataType:OGC:1.1:nonNegativeInteger</c>)</description></item>
///   <item><term><see cref="float"/>, <see cref="double"/></term><description><c>OGC:Real</c></description></item>
///   <item><term><see cref="decimal"/></term><description><c>OGC:Decimal</c></description></item>
///   <item><term><see cref="string"/></term><description><c>OGC:CharacterString</c> (<c>urn:ogc:def:dataType:OGC:1.1:string</c>)</description></item>
///   <item><term><see cref="IInternationalString"/></term><description><c>OGC:FreeText</c></description></item>
///   <item><term><see cref="System.Globalization.CultureInfo"/></term><description><c>OGC:PT_Locale</c></description></item>
///   <item><term><see cref="DateTimeOffset"/></term><description><c>OGC:DateTime</c></description></item>
///   <item><term><see cref="Uri"/></term><description><c>OGC:URI</c> (<c>urn:ogc:def:dataType:OGC:1.1:anyURI</c>)</description></item>
/// </list>
/// <para>
/// Implementations should define explicitly the mapping to .NET types by implementing the
/// <see cref="ToSystemType"/> method. It avoids the need to assume any particular convention.
/// </para>
/// </remarks>
// TODO(SWG): Q6 — removed from ISO 19103:2024 (with the whole GenericName family). Kept because Java GeoAPI 4.0
// still has it and IIdentifiedObject.Aliases needs it. The replacement waits for the ISO 19111 revision; revisit last.
[Uml("TypeName", Specification.Iso19103)]
public interface ITypeName : ILocalName
{
    /// <summary>
    /// Returns the local name of the type as a string.
    /// The local name is the name without namespace, for example <c>"Integer"</c>.
    /// </summary>
    /// <remarks>
    /// The <see cref="IGenericName.ToFullyQualifiedName">fully qualified name</see> may use different separators
    /// between path components depending on what the name represents. For example if this type name is part of a URN,
    /// then it will use the <c>':'</c> separator as in <c>"[schema]:[type]"</c>. But if this type name is the name
    /// of a .NET type, then the fully qualified name will use the <c>'.'</c> separator as in <c>"[namespace].[type]"</c>.
    /// </remarks>
    /// <returns>The local name of the type.</returns>
    [Uml("aName", Obligation.Mandatory, Specification.Iso19103)]
    new string ToString();

    /// <summary>
    /// Returns the .NET type represented by this name, or <see langword="null"/> if unknown.
    /// For example, the <c>"OGC:Integer"</c> type name may be mapped to the <see cref="int"/> type.
    /// The mapping may follow the convention documented in this interface, but not necessarily.
    /// Implementations can use their own convention. The default implementation returns <see langword="null"/>.
    /// </summary>
    /// <remarks>
    /// GeoAPI departure (integration): added for allowing implementations to define their own mapping
    /// to a type of the .NET platform. Java: <c>toJavaType()</c>.
    /// </remarks>
    /// <returns>The .NET type for this type name, or <see langword="null"/> if unknown.</returns>
    Type? ToSystemType() => null;
}
