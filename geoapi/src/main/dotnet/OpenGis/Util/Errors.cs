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
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Referencing;

namespace OpenGis.Util;

/// <summary>
/// Error messages and checks shared by the default implementations of factory methods.
/// </summary>
internal static class Errors
{
    /// <summary>
    /// Returns a message saying that a factory does not support creation of objects of the specified type.
    /// </summary>
    internal static string CannotCreate(IFactory factory, Type type, string? variant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(type);
        string suffix = variant is null ? "" : $" ({variant})";
        return $"The “{GetVendorName(factory)}” implementation does not support the creation of {GetTypeName(type)}{suffix} instances.";
    }

    /// <summary>
    /// Returns the simple name of the given type, without the arity suffix of generic types.
    /// </summary>
    private static string GetTypeName(Type type) => type.Name.Split('`')[0];

    /// <summary>
    /// Returns a message saying that a factory does not support the parsing of the specified format.
    /// </summary>
    internal static string CannotParse(IFactory factory, string format)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return $"The “{GetVendorName(factory)}” implementation does not support the parsing of {format} format.";
    }

    /// <summary>
    /// Returns the given object as an instance of the requested type.
    /// </summary>
    /// <typeparam name="T">The requested type.</typeparam>
    /// <param name="factory">The factory on which a <c>Create(…)</c> method has been invoked.</param>
    /// <param name="code">The user-specified code.</param>
    /// <param name="actual">The object which was found for the specified code.</param>
    /// <returns>The given object, cast to the requested type.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The object is not of the requested type.</exception>
    /// <exception cref="FactoryException">The factory authority cannot be obtained.</exception>
    internal static T CheckType<T>(IAuthorityFactory factory, string code, IIdentifiedObject actual)
        where T : class, IIdentifiedObject
    {
        if (actual is T result)
        {
            return result;
        }

        string? codeSpace = null;
        string? actualCode = null;
        ICitation authority = factory.Authority;
        foreach (IIdentifier id in actual.Identifiers)
        {
            if (Equals(authority, id.Authority))
            {
                codeSpace = id.CodeSpace;
                actualCode = id.Code;
                break;
            }
        }

        throw new NoSuchAuthorityCodeException(
            $"The “{code}” object from the “{GetVendorName(factory)}” implementation is not an instance of {typeof(T).Name}.",
            codeSpace, actualCode, code);
    }

    /// <summary>
    /// Returns the vendor of the given factory, or the implementation class name if the vendor is unspecified.
    /// </summary>
    private static string GetVendorName(IFactory factory)
    {
        try
        {
            // Null checks are for implementations that do not respect the non-null contract.
            string? vendor = factory.Vendor?.Title?.ToString(CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(vendor))
            {
                return vendor;
            }
        }
        catch (FactoryException)
        {
            // The vendor is only informative. Do not hide the exception being constructed.
        }

        return factory.GetType().FullName ?? factory.GetType().Name;
    }
}
