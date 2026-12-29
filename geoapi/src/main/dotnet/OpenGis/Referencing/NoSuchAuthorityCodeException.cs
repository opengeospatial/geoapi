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
using OpenGis.Util;

namespace OpenGis.Referencing;

/// <summary>
/// Thrown when an <see cref="IAuthorityFactory">authority factory</see> cannot find the requested authority code.
/// This is a specialization of <see cref="NoSuchIdentifierException"/> with the identifier separated
/// in its authority and code components.
/// </summary>
public class NoSuchAuthorityCodeException : NoSuchIdentifierException
{
    /// <summary>
    /// Initializes a new exception with no detail message and no authority code.
    /// </summary>
    public NoSuchAuthorityCodeException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and no authority code.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public NoSuchAuthorityCodeException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, inner exception and no authority code.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public NoSuchAuthorityCodeException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, authority and code.
    /// The <see cref="NoSuchIdentifierException.IdentifierCode"/> is set to <c>authority:code</c>,
    /// or to the non-null component if the other one is null.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="authority">The authority, or <see langword="null"/> if unknown.</param>
    /// <param name="code">The invalid authority code, or <see langword="null"/> if unknown.</param>
    public NoSuchAuthorityCodeException(string? message, string? authority, string? code)
        : this(message, authority, code, authority is null ? code : code is null ? authority : authority + ":" + code)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, authority, code and identifier.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="authority">The authority, or <see langword="null"/> if unknown.</param>
    /// <param name="code">The invalid authority code, or <see langword="null"/> if unknown.</param>
    /// <param name="identifier">The full identifier as a concatenation of the authority and the code.</param>
    public NoSuchAuthorityCodeException(string? message, string? authority, string? code, string? identifier)
        : base(message, identifier)
    {
        Authority = authority;
        AuthorityCode = code;
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, authority, code, identifier
    /// and inner exception.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="authority">The authority, or <see langword="null"/> if unknown.</param>
    /// <param name="code">The invalid authority code, or <see langword="null"/> if unknown.</param>
    /// <param name="identifier">The full identifier as a concatenation of the authority and the code.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public NoSuchAuthorityCodeException(
        string? message, string? authority, string? code, string? identifier, Exception? innerException)
        : base(message, identifier, innerException)
    {
        Authority = authority;
        AuthorityCode = code;
    }

    /// <summary>
    /// Gets the authority, or <see langword="null"/> if unknown.
    /// </summary>
    public string? Authority { get; }

    /// <summary>
    /// Gets the invalid authority code, or <see langword="null"/> if unknown.
    /// </summary>
    public string? AuthorityCode { get; }
}
