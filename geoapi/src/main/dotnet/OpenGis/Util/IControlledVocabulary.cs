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

namespace OpenGis.Util;

/// <summary>
/// Common interface of all code lists defined in GeoAPI.
/// </summary>
/// <remarks>
/// <para>
/// Enumerations are <em>closed</em> controlled vocabularies: it is not possible to add new members
/// (except by releasing new versions of the library). By contrast, code lists are <em>open</em> vocabularies:
/// they provide a basic set of members defined at compile time, but users are free to add new members at run time.
/// </para>
/// <para>
/// GeoAPI departure (integration): provided for allowing developers to handle enumerations and code lists
/// in the same way for some common tasks.
/// </para>
/// </remarks>
// TODO(SWG): Q1 — C# enums cannot implement this interface, so in .NET only code lists implement it
// (in Java, both enumerations and code lists do). Options: accept the gap, or make enumerations sealed classes.
public interface IControlledVocabulary
{
    /// <summary>
    /// Gets the programmatic name of this enumeration constant or code list value.
    /// For predefined values, this is the C# member name.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets all the names of this constant: the programmatic <see cref="Name"/>,
    /// followed by the UML <see cref="Identifier"/> if it differs.
    /// </summary>
    /// <remarks>
    /// Those names are typically equal except for the case (programmatic names are Pascal case
    /// while UML names are camel case) and special characters such as <c>'-'</c>.
    /// Implementations may add other special cases, such as legacy names or American spellings.
    /// The returned list is never empty.
    /// </remarks>
    IReadOnlyList<string> Names => Identifier is { } id && id != Name ? [Name, id] : [Name];

    /// <summary>
    /// Gets the identifier declared in the <see cref="Annotation.UmlAttribute"/> of this constant,
    /// or <see langword="null"/> if none. The UML identifier is the ISO or OGC name for this constant.
    /// </summary>
    string? Identifier => null;

    /// <summary>
    /// Gets the position of this constant in its elements declaration,
    /// where the initial constant is assigned an ordinal of zero.
    /// </summary>
    int Ordinal { get; }

    /// <summary>
    /// Gets the enumeration or list of codes of the same kind as this item, in ordinal order.
    /// </summary>
    /// <remarks>
    /// This gives the same result as the static <c>Values</c> property of code list subclasses,
    /// except that it does not require the type to be known at compile time,
    /// provided that at least one instance of the family is available.
    /// </remarks>
    IReadOnlyList<IControlledVocabulary> Family { get; }
}
