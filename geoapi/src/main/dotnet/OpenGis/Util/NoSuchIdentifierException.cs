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

namespace OpenGis.Util;

/// <summary>
/// Thrown when an identifier provided to a factory method cannot be found.
/// The identifier may be provided by the name of an identified object.
/// In the common case where the identifier is an "authority:code" pair,
/// the <c>NoSuchAuthorityCodeException</c> specialization should be used.
/// </summary>
/// <example>
/// This exception is thrown when a math transform has been requested with an unknown operation method name.
/// </example>
public class NoSuchIdentifierException : FactoryException
{
    /// <summary>
    /// Initializes a new exception with no detail message and no identifier.
    /// </summary>
    public NoSuchIdentifierException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and no identifier.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public NoSuchIdentifierException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, inner exception and no identifier.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public NoSuchIdentifierException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and identifier.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="identifier">The identifier code which was not found.</param>
    public NoSuchIdentifierException(string? message, string? identifier)
        : base(message)
    {
        IdentifierCode = identifier;
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, identifier and inner exception.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="identifier">The identifier code which was not found.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public NoSuchIdentifierException(string? message, string? identifier, Exception? innerException)
        : base(message, innerException)
    {
        IdentifierCode = identifier;
    }

    /// <summary>
    /// Gets the identifier code which was not found, or <see langword="null"/> if unspecified.
    /// </summary>
    public string? IdentifierCode { get; }
}
