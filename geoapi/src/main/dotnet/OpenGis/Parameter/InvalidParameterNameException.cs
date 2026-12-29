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

namespace OpenGis.Parameter;

/// <summary>
/// Thrown when an unexpected parameter was found in a <see cref="IParameterDescriptorGroup">parameter group</see>.
/// For example, this exception may be thrown at construction time if the same parameter name is used twice.
/// </summary>
/// <seealso cref="ParameterNotFoundException"/>
[Uml("GC_InvalidParameterName", Specification.Ogc01004)]
public class InvalidParameterNameException : ArgumentException
{
    /// <summary>
    /// Initializes a new exception with no detail message and no parameter name.
    /// </summary>
    public InvalidParameterNameException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and no parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public InvalidParameterNameException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, inner exception and no parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public InvalidParameterNameException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="parameterName">The invalid parameter name.</param>
    public InvalidParameterNameException(string? message, string? parameterName)
        : base(message)
    {
        ParameterName = parameterName;
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, parameter name and inner exception.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="parameterName">The invalid parameter name.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public InvalidParameterNameException(string? message, string? parameterName, Exception? innerException)
        : base(message, innerException)
    {
        ParameterName = parameterName;
    }

    /// <summary>
    /// Gets the invalid parameter name, or <see langword="null"/> if unknown.
    /// </summary>
    public string? ParameterName { get; }
}
