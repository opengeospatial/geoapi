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
/// Thrown by <see cref="IParameterValue"/> setter methods when they are given an invalid value.
/// The value may be invalid because it is not assignable to the
/// <see cref="IParameterDescriptor.ValueClass">value class</see>, not a member of the
/// <see cref="IParameterDescriptor.ValidValues">valid values</see> set, or any other reason.
/// </summary>
/// <seealso cref="InvalidParameterTypeException"/>
[Uml("GC_InvalidParameterValue", Specification.Ogc01004)]
public class InvalidParameterValueException : ArgumentException
{
    /// <summary>
    /// Initializes a new exception with no detail message and no parameter name.
    /// </summary>
    public InvalidParameterValueException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and no parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public InvalidParameterValueException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, inner exception and no parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public InvalidParameterValueException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, parameter name and value.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="parameterName">The parameter name.</param>
    /// <param name="value">The invalid parameter value.</param>
    public InvalidParameterValueException(string? message, string? parameterName, object? value)
        : base(message)
    {
        ParameterName = parameterName;
        Value = value;
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, parameter name, value and inner exception.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="parameterName">The parameter name.</param>
    /// <param name="value">The invalid parameter value.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public InvalidParameterValueException(string? message, string? parameterName, object? value, Exception? innerException)
        : base(message, innerException)
    {
        ParameterName = parameterName;
        Value = value;
    }

    /// <summary>
    /// Gets the parameter name, or <see langword="null"/> if unknown.
    /// </summary>
    public string? ParameterName { get; }

    /// <summary>
    /// Gets the invalid parameter value. May be <see langword="null"/>.
    /// </summary>
    public object? Value { get; }
}
