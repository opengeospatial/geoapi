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
/// Thrown if adding or removing a <see cref="IParameterValue">parameter value</see> in a
/// <see cref="IParameterValueGroup">group</see> would result in more or less parameters than the expected range.
/// The minimum and maximum occurrences are defined by the descriptor of the group.
/// </summary>
/// <remarks>
/// <para>
/// The <em>cardinality</em> is the number of elements in a set. Contrast with <em>multiplicity</em>,
/// which is the range of possible cardinalities a set can hold.
/// </para>
/// <para>
/// This exception is not an <see cref="ArgumentException"/> because it is not caused by a bad argument.
/// It is rather a consequence of a group being "full".
/// </para>
/// </remarks>
public class InvalidParameterCardinalityException : InvalidOperationException
{
    /// <summary>
    /// Initializes a new exception with no detail message and no parameter name.
    /// </summary>
    public InvalidParameterCardinalityException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and no parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public InvalidParameterCardinalityException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, inner exception and no parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public InvalidParameterCardinalityException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and parameter name.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="parameterName">The name of the parameter with invalid cardinality.</param>
    public InvalidParameterCardinalityException(string? message, string? parameterName)
        : base(message)
    {
        ParameterName = parameterName;
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message, parameter name and inner exception.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="parameterName">The name of the parameter with invalid cardinality.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public InvalidParameterCardinalityException(string? message, string? parameterName, Exception? innerException)
        : base(message, innerException)
    {
        ParameterName = parameterName;
    }

    /// <summary>
    /// Gets the name of the parameter with invalid cardinality, or <see langword="null"/> if unknown.
    /// </summary>
    public string? ParameterName { get; }
}
