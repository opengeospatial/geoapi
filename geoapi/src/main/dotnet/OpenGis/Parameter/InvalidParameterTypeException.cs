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

namespace OpenGis.Parameter;

/// <summary>
/// Thrown by <see cref="IParameterValue"/> getter methods when a value cannot be cast to the requested type.
/// For example, this exception is thrown when <see cref="IParameterValue.DoubleValue()"/> is called
/// but the value is not convertible to a <see cref="double"/>.
/// </summary>
/// <remarks>
/// This exception is not an <see cref="ArgumentException"/> because it is not caused by a bad argument.
/// It is rather a consequence of a method without argument called in a context where it is not allowed.
/// </remarks>
/// <seealso cref="InvalidParameterValueException"/>
public class InvalidParameterTypeException : InvalidOperationException
{
    /// <summary>
    /// Initializes a new exception with no detail message and no parameter name.
    /// </summary>
    public InvalidParameterTypeException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and no parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public InvalidParameterTypeException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, inner exception and no parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public InvalidParameterTypeException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="parameterName">The parameter name.</param>
    public InvalidParameterTypeException(string? message, string? parameterName)
        : base(message)
    {
        ParameterName = parameterName;
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, parameter name and inner exception.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="parameterName">The parameter name.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public InvalidParameterTypeException(string? message, string? parameterName, Exception? innerException)
        : base(message, innerException)
    {
        ParameterName = parameterName;
    }

    /// <summary>
    /// Gets the parameter name, or <see langword="null"/> if unknown.
    /// </summary>
    public string? ParameterName { get; }
}
