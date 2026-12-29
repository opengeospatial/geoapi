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

namespace OpenGis.Referencing.Operation;

/// <summary>
/// Common base class for a number of transformation-related exceptions.
/// </summary>
/// <remarks>
/// Transform exceptions are thrown by <see cref="IMathTransform"/> when a coordinate transformation cannot be
/// <see cref="IMathTransform.Inverse">inverted</see> (<see cref="NoninvertibleTransformException"/>), when the
/// <see cref="IMathTransform.Derivative">derivative</see> cannot be computed or when a coordinate
/// cannot be transformed.
/// </remarks>
public class TransformException : Exception
{
    /// <summary>
    /// Initializes a new exception with no detail message.
    /// </summary>
    public TransformException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public TransformException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and inner exception.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public TransformException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Gets or sets the last transform that either transformed successfully all coordinates, or filled the
    /// untransformable coordinates with <see cref="double.NaN"/> values. This information is useful
    /// in the context of concatenated transforms. May be <see langword="null"/> if unknown.
    /// </summary>
    public IMathTransform? LastCompletedTransform { get; set; }
}
