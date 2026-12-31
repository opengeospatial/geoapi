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
using System.Collections.Generic;
using System.Globalization;

namespace OpenGis.Util;

/// <summary>
/// Factory for <see cref="IGenericName">generic names</see> and
/// <see cref="IInternationalString">international strings</see>.
/// </summary>
/// <remarks>
/// <para>Despite the <c>Create(…)</c> method names, implementations may return cached instances.</para>
/// <para>
/// <b>Departure (extension):</b> added in order to provide constructors for <see cref="IGenericName"/>
/// and related interfaces.
/// </para>
/// </remarks>
// TODO(SWG): Q6 — removed from ISO 19103:2024 (with the whole GenericName family). Kept because Java GeoAPI 4.0
// still has it. The replacement waits for the ISO 19111 revision; revisit last.
public interface INameFactory : IFactory
{
    /// <summary>
    /// Creates an international string from a set of strings in different cultures.
    /// </summary>
    /// <param name="strings">The string value for each culture key.</param>
    /// <returns>The international string.</returns>
    IInternationalString CreateInternationalString(IReadOnlyDictionary<CultureInfo, string> strings);

    /// <summary>
    /// Creates a namespace having the given name and separators.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Implementations are encouraged to recognize at least the properties listed below.
    /// Additional implementation-specific properties can be added. Unknown properties shall be ignored.
    /// </para>
    /// <list type="table">
    ///   <listheader><term>Property name</term><description>Purpose</description></listheader>
    ///   <item><term><c>"separator"</c></term>
    ///     <description>The separator to insert between <see cref="IGenericName.ParsedNames">parsed names</see>
    ///     in that namespace.</description></item>
    ///   <item><term><c>"separator.head"</c></term>
    ///     <description>The separator to insert between the namespace and the <see cref="IGenericName.Head">head</see>.
    ///     If omitted, then the default is the same value as <c>"separator"</c>.</description></item>
    /// </list>
    /// <para>
    /// For a URN namespace, a <c>"separator"</c> of <c>":"</c> is typically sufficient.
    /// For an HTTP namespace, <c>"separator.head"</c> is <c>"://"</c> and <c>"separator"</c> is <c>"."</c>.
    /// </para>
    /// </remarks>
    /// <param name="name">The name of the namespace to be returned. This argument can be created using
    /// <see cref="CreateGenericName"/> with a null scope.</param>
    /// <param name="properties">The properties to be assigned to the namespace,
    /// or <see langword="null"/> if none.</param>
    /// <returns>A namespace having the given name and separators.</returns>
    INameSpace CreateNameSpace(IGenericName name, IReadOnlyDictionary<string, object>? properties);

    /// <summary>
    /// Creates a type name from the given string and an automatically inferred .NET type.
    /// The string shall comply with the same restrictions as in <see cref="CreateLocalName"/>.
    /// </summary>
    /// <param name="scope">The <see cref="IGenericName.Scope">scope</see> of the type name to create,
    /// or <see langword="null"/> for a global namespace.</param>
    /// <param name="name">The type name.</param>
    /// <returns>The type name for the given scope and string.</returns>
    ITypeName CreateTypeName(INameSpace? scope, string name);

    /// <summary>
    /// Creates a type name from the given string and an explicit .NET type.
    /// </summary>
    /// <param name="scope">The <see cref="IGenericName.Scope">scope</see> of the type name to create,
    /// or <see langword="null"/> for a global namespace.</param>
    /// <param name="name">The type name.</param>
    /// <param name="systemType">The value to be returned by <see cref="ITypeName.ToSystemType"/>,
    /// or <see langword="null"/> if none.</param>
    /// <returns>The type name for the given scope, string and .NET type.</returns>
    ITypeName CreateTypeName(INameSpace? scope, string name, Type? systemType);

    /// <summary>
    /// Creates a member name from the given string and attribute type.
    /// </summary>
    /// <param name="scope">The <see cref="IGenericName.Scope">scope</see> of the member name to create,
    /// or <see langword="null"/> for a global namespace.</param>
    /// <param name="name">The member name.</param>
    /// <param name="attributeType">The type of the data associated with the record member.</param>
    /// <returns>The member name for the given scope, string and type name.</returns>
    IMemberName CreateMemberName(INameSpace? scope, string name, ITypeName attributeType);

    /// <summary>
    /// Creates a local name from the given string.
    /// </summary>
    /// <param name="scope">The <see cref="IGenericName.Scope">scope</see> of the local name to create,
    /// or <see langword="null"/> for a global namespace.</param>
    /// <param name="name">The local name.</param>
    /// <returns>The local name for the given scope and string.</returns>
    ILocalName CreateLocalName(INameSpace? scope, string name);

    /// <summary>
    /// Creates a local or scoped name from an array of parsed names.
    /// If the array length is 1, then this method returns an instance of <see cref="ILocalName"/>.
    /// If the length is 2 or more, then this method returns an instance of <see cref="IScopedName"/>.
    /// </summary>
    /// <param name="scope">The <see cref="IGenericName.Scope">scope</see> of the generic name to create,
    /// or <see langword="null"/> for a global namespace.</param>
    /// <param name="parsedNames">The local names. This array must contain at least one element.</param>
    /// <returns>The generic name for the given parsed names.</returns>
    IGenericName CreateGenericName(INameSpace? scope, params string[] parsedNames);

    /// <summary>
    /// Constructs a generic name from a qualified name. This method splits the given name around a separator
    /// inferred from the given scope, or an implementation-dependent default separator if the given scope is null.
    /// </summary>
    /// <example>
    /// If <paramref name="scope"/> is the namespace <c>"urn:ogc:def"</c> with <c>":"</c> as the separator,
    /// and <paramref name="name"/> is <c>"crs:epsg:4326"</c>, then the result is a scoped name having
    /// a <see cref="IGenericName.Depth">depth</see> of 3, which is the length of the list of
    /// <see cref="IGenericName.ParsedNames">parsed names</see> (<c>"crs"</c>, <c>"epsg"</c>, <c>"4326"</c>).
    /// </example>
    /// <param name="scope">The <see cref="IGenericName.Scope">scope</see> of the generic name to create,
    /// or <see langword="null"/> for a global namespace.</param>
    /// <param name="name">The qualified name, as a sequence of names separated by a scope-dependent separator.</param>
    /// <returns>A name parsed from the given string.</returns>
    IGenericName ParseGenericName(INameSpace? scope, string name);
}
