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
using OpenGis.Annotation;

namespace OpenGis.Util;

/// <summary>
/// A sequence of identifiers rooted within the context of a <see cref="INameSpace">namespace</see>.
/// The job of a "name" is to associate that name with an object.
/// </summary>
/// <remarks>
/// <para>
/// For example, generic names could be keys in a dictionary, in which case the namespace is materialized
/// by the dictionary. Names are often used in the context of reading data from various formats such as XML,
/// shapefiles or netCDF, which have different constraints for names in their namespaces.
/// When reading data from a file, names are often used for identifying attributes in records.
/// In such case, specialized types are used: <see cref="ITypeName"/> is the name of a record type,
/// and <see cref="IMemberName"/> is the name of an attribute in a record or record type.
/// </para>
/// <para>
/// Names can be <see cref="ToFullyQualifiedName">fully qualified</see> (e.g. <c>"urn:ogc:def:crs:EPSG::4326"</c>)
/// or relative to a <see cref="Scope"/> (e.g. <c>"EPSG::4326"</c> in the <c>"urn:ogc:def:crs"</c> namespace).
/// All names have the ability to provide a <see cref="ParsedNames">parsed</see> version of themselves.
/// For the abridged name <c>"urn:crs:epsg:4326"</c>, possible constructions are:
/// </para>
/// <list type="table">
///   <listheader><term>scope:name</term><description>head:tail, path:tip, type</description></listheader>
///   <item><term><c>urn:crs:epsg:4326</c> (global scope)</term>
///         <description><c>urn</c>:<c>crs:epsg:4326</c>, <c>urn:crs:epsg</c>:<c>4326</c>, <see cref="IScopedName"/></description></item>
///   <item><term><c>urn</c>:<c>crs:epsg:4326</c></term>
///         <description><c>crs</c>:<c>epsg:4326</c>, <c>crs:epsg</c>:<c>4326</c>, <see cref="IScopedName"/></description></item>
///   <item><term><c>urn:crs</c>:<c>epsg:4326</c></term>
///         <description><c>epsg</c>:<c>4326</c>, <c>epsg</c>:<c>4326</c>, <see cref="IScopedName"/></description></item>
///   <item><term><c>urn:crs:epsg</c>:<c>4326</c></term>
///         <description><c>4326</c>, <c>4326</c>, <see cref="ILocalName"/></description></item>
/// </list>
/// <para>
/// A generic name is similar to a file path relative to a default directory: <see cref="Scope"/> is the
/// default directory, <see cref="IScopedName.Path"/> the parent directory, <see cref="Tip"/> the file name,
/// <see cref="ToFullyQualifiedName"/> the absolute path, and <see cref="Depth"/> the number of path components.
/// </para>
/// </remarks>
// TODO(SWG): Q6 — removed from ISO 19103:2024 (with the whole GenericName family). Kept because Java GeoAPI 4.0
// still has it and IIdentifiedObject.Aliases needs it. The replacement waits for the ISO 19111 revision; revisit last.
[Classifier(Stereotype.Abstract)]   // This is said in the text (not the UML) of ISO 19103.
[Uml("GenericName", Specification.Iso19103)]
public interface IGenericName : IComparable<IGenericName>
{
    /// <summary>
    /// Gets the scope (namespace) in which this name is local.
    /// All names carry an association with their scope in which they are considered local,
    /// but the scope can be the <see cref="INameSpace.IsGlobal">global namespace</see>.
    /// The scope of a name determines where a name starts.
    /// The scope is set on creation and is not modifiable.
    /// </summary>
    /// <example>
    /// For a fully qualified name <c>"org.opengis.util.Record"</c>, if this instance is the <c>"util.Record"</c> name,
    /// then the scope of this instance has the <c>"org.opengis"</c> <see cref="INameSpace.Name">name</see>.
    /// </example>
    [Uml("scope", Obligation.Mandatory, Specification.Iso19103)]
    INameSpace Scope { get; }

    /// <summary>
    /// Gets the number of levels specified by this name. The depth is the size of the <see cref="ParsedNames"/> list.
    /// As such it is a derived parameter. For any <see cref="ILocalName"/>, it is always one.
    /// For an <see cref="IScopedName"/> it is some number greater than or equal to 2.
    /// </summary>
    /// <example>
    /// If this name is <c>"urn:ogc:def:crs:EPSG:8.2:4326"</c> with <c>':'</c> as separator, then the depth is 7.
    /// If this name is <c>"EPSG:8.2:4326"</c> in the <c>"urn:ogc:def:crs"</c> scope, then the depth is 3.
    /// </example>
    [Uml("depth", Obligation.Mandatory, Specification.Iso19103)]
    int Depth { get; }

    /// <summary>
    /// Gets the sequence of <see cref="ILocalName">local names</see> making this generic name.
    /// The length of this sequence is the <see cref="Depth"/>. It does not include the <see cref="Scope"/>.
    /// Never null and never empty.
    /// </summary>
    /// <example>
    /// If this name is <c>"urn:ogc:def:crs:EPSG::4326"</c>, then this list contains
    /// <c>{"urn", "ogc", "def", "crs", "EPSG", "", "4326"}</c> in that order.
    /// If this name is <c>"EPSG::4326"</c> in scope <c>"urn:ogc:def:crs"</c>,
    /// then this list contains only <c>{"EPSG", "", "4326"}</c>.
    /// </example>
    [Uml("parsedName", Obligation.Mandatory, Specification.Iso19103)]
    IReadOnlyList<ILocalName> ParsedNames { get; }

    /// <summary>
    /// Gets the first element in the sequence of <see cref="ParsedNames">parsed names</see>.
    /// For any <see cref="ILocalName"/>, this is always <c>this</c>.
    /// </summary>
    /// <remarks>
    /// GeoAPI departure (generalization): ISO defines this property in <c>ScopedName</c> only.
    /// GeoAPI defines it in the base type since <see cref="ILocalName"/> can return a sensible value for it.
    /// This reduces the need for casts.
    /// </remarks>
    /// <example>If this name is <c>"urn:ogc:def:crs:EPSG::4326"</c>, then the head is <c>"urn"</c>.</example>
    [Uml("ScopedName.head", Obligation.Mandatory, Specification.Iso19103)]
    ILocalName Head { get; }

    /// <summary>
    /// Gets the last element in the sequence of <see cref="ParsedNames">parsed names</see>.
    /// For any <see cref="ILocalName"/>, this is always <c>this</c>.
    /// </summary>
    /// <remarks>
    /// GeoAPI departure (ease of use): this property is not part of the ISO specification.
    /// It provides easier access to frequently requested information.
    /// </remarks>
    /// <example>
    /// If this name is <c>"urn:ogc:def:crs:EPSG::4326"</c> (no matter its scope), then the tip is <c>"4326"</c>.
    /// </example>
    ILocalName Tip { get; }

    /// <summary>
    /// Returns a view of this name as a fully qualified name. The <see cref="Scope"/> of a fully qualified name
    /// must be <see cref="INameSpace.IsGlobal">global</see>. If the scope of this name is already global,
    /// then this method returns <c>this</c>.
    /// </summary>
    /// <remarks>
    /// GeoAPI departure (ease of use): this method is not part of the ISO specification.
    /// It provides easier access to frequently requested information.
    /// </remarks>
    /// <example>
    /// If this name is <c>"EPSG::4326"</c> (depth of 3) and its scope is <c>"urn:ogc:def:crs"</c>,
    /// then the fully qualified name is <c>"urn:ogc:def:crs:EPSG::4326"</c>.
    /// </example>
    /// <returns>The fully qualified name (never null).</returns>
    IGenericName ToFullyQualifiedName();

    /// <summary>
    /// Returns this name expanded with the specified scope. One may represent this operation as a concatenation
    /// of the specified <paramref name="scope"/> with this name. The following relationships must hold:
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    ///   <item><c>Push(foo : ILocalName).Head</c> = <c>foo</c></item>
    ///   <item><c>Push(foo : ILocalName).Tail</c> = <c>this</c></item>
    ///   <item><c>Push(foo : IGenericName).Scope</c> = <c>foo.Scope</c></item>
    ///   <item><c>Push(foo : IGenericName).ParsedNames</c> = <c>foo.ParsedNames</c> followed by <c>this.ParsedNames</c></item>
    /// </list>
    /// </remarks>
    /// <example>
    /// If this name is <c>"EPSG::4326"</c> and the given <paramref name="scope"/> is <c>"urn:ogc:def:crs"</c>,
    /// then the result is <c>"urn:ogc:def:crs:EPSG::4326"</c>.
    /// </example>
    /// <param name="scope">The name to use as prefix.</param>
    /// <returns>A concatenation of the given scope with this name.</returns>
    [Uml("push", Obligation.Mandatory, Specification.Iso19103)]
    IScopedName Push(IGenericName scope);

    /// <summary>
    /// Returns a culture-independent string representation of this generic name.
    /// It contains all elements listed by <see cref="ParsedNames"/> separated by a namespace-dependent character
    /// (usually <c>'.'</c>, <c>':'</c> or <c>'/'</c>). This rule implies that the result may or may not be fully qualified.
    /// </summary>
    /// <remarks>
    /// <para>Special cases:</para>
    /// <list type="bullet">
    ///   <item><c>ToFullyQualifiedName().ToString()</c> is guaranteed to format the scope (if any) before this name.</item>
    ///   <item><c>Tip.ToString()</c> is guaranteed to <strong>not</strong> format any scope.</item>
    /// </list>
    /// <para>In the <see cref="ILocalName"/> sub-type, this method maps to the <c>aName</c> ISO 19103 attribute.
    /// In the <see cref="IScopedName"/> sub-type, this method maps to the <c>scopedName</c> ISO 19103 attribute.</para>
    /// </remarks>
    /// <returns>The culture-independent string representation of this name.</returns>
    string ToString();

    /// <summary>
    /// Returns a culture-dependent string representation of this generic name. This string is similar to the one
    /// returned by <see cref="ToString()"/> except that each element has been localized in the
    /// <see cref="IInternationalString.ToString(System.Globalization.CultureInfo)">specified culture</see>.
    /// If no international string is available, then this method returns an implementation mapping
    /// to <see cref="ToString()"/> for all cultures.
    /// </summary>
    /// <remarks>
    /// GeoAPI departure (extension): this method is not part of the ISO specification.
    /// It has been added to provide a way to localize the name.
    /// </remarks>
    /// <example>
    /// An implementation may want to localize the <c>"My Documents"</c> directory name
    /// into <c>"Mes Documents"</c> on French installations of the Windows operating system.
    /// </example>
    /// <returns>A localizable string representation of this name.</returns>
    IInternationalString ToInternationalString();
}
