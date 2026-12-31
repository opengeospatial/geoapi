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
using System.Globalization;
using OpenGis.Annotation;

namespace OpenGis.Util;

/// <summary>
/// A string that has been internationalized into several cultures.
/// This interface is used as a replacement for the <see cref="string"/> type whenever an attribute needs to be
/// internationalization capable.
/// </summary>
/// <remarks>
/// <para>
/// The natural ordering (<see cref="IComparable{T}"/>) is defined by the ordering of the strings
/// in the default culture, as returned by <see cref="ToString()"/>.
/// </para>
/// <para>
/// GeoAPI departure (rename): this is called <c>PT_FreeText</c> in the ISO 19115 standard, and can be applied
/// to all metadata elements whose data type is <c>CharacterString</c> and domain is "free text".
/// GeoAPI uses the <c>InternationalString</c> name for historical reasons.
/// </para>
/// </remarks>
[Uml("PT_FreeText", Specification.Iso19115)]
public interface IInternationalString : IComparable<IInternationalString>
{
    /// <summary>
    /// Returns this string in the given culture. If no string is available in the given culture,
    /// then some fallback culture is used. The fallback culture is implementation-dependent, and
    /// is not necessarily the same as the default culture used by the <see cref="ToString()"/> method.
    /// </summary>
    /// <remarks>
    /// If the application is running on a server, the <paramref name="culture"/> argument should be
    /// determined from the HTTP request headers instead of the platform's current culture.
    /// </remarks>
    /// <param name="culture">The desired culture for the string to be returned.</param>
    /// <returns>
    /// The string in the given culture if available, or in an implementation-dependent fallback culture otherwise.
    /// </returns>
    string ToString(CultureInfo culture);

    /// <summary>
    /// Returns this string in the default culture. The default culture is implementation-dependent.
    /// It may be the <see cref="CultureInfo.CurrentUICulture"/>, the <see cref="CultureInfo.InvariantCulture"/>
    /// or any other culture at implementation choice.
    /// This string is also used as the criterion for natural ordering.
    /// </summary>
    /// <returns>The string in the default culture.</returns>
    string ToString();
}
