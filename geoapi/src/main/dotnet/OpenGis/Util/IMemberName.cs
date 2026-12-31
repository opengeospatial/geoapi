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

namespace OpenGis.Util;

/// <summary>
/// A name that references either an attribute slot in a record, an attribute, operation,
/// or association role in an object instance or a type description in some schema.
/// </summary>
/// <remarks>
/// In a record containing an arbitrary number of attributes, <see cref="IMemberName"/> is the name of an attribute
/// (similar to the name of a field or property in a .NET type), while <see cref="ITypeName"/> is the name of the
/// attribute definition (similar to the name of a .NET type).
/// </remarks>
// TODO(SWG): Q6 — removed from ISO 19103:2024 (with the whole GenericName family). Kept because Java GeoAPI 4.0
// still has it and IIdentifiedObject.Aliases needs it. The replacement waits for the ISO 19111 revision; revisit last.
[Uml("MemberName", Specification.Iso19103)]
public interface IMemberName : ILocalName
{
    /// <summary>
    /// Gets the type of the data associated with the member or record field.
    /// </summary>
    /// <remarks>
    /// A member name is similar to the name of a property in a .NET type,
    /// while the returned type name is similar to the name of the .NET type used for representing
    /// a value in this property.
    /// </remarks>
    [Uml("attributeType", Obligation.Mandatory, Specification.Iso19103)]
    ITypeName AttributeType { get; }

    /// <summary>
    /// Returns the name of the member. Member names typically use a <c>'.'</c> navigation separator,
    /// so that their <see cref="IGenericName.ToFullyQualifiedName">fully qualified name</see>
    /// is of the form <c>"[schema].[type].[member]"</c>.
    /// </summary>
    /// <returns>The name of the member.</returns>
    [Uml("aName", Obligation.Mandatory, Specification.Iso19103)]
    new string ToString();
}
