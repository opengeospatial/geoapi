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
using OpenGis.Geometry;

namespace OpenGis.Coordinate;

/// <summary>
/// Indicates that an operation cannot be completed properly because of a mismatch in the number of dimensions
/// of an argument given to a method. For example, this exception may be thrown if a method expects a two-dimensional
/// <see cref="IDirectPosition"/> argument but the <see cref="IDirectPosition.Dimension">dimension</see>
/// of a given position was 3.
/// </summary>
public class MismatchedDimensionException : MismatchedCoordinateMetadataException
{
    /// <summary>
    /// Initializes a new exception with no detail message.
    /// </summary>
    public MismatchedDimensionException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public MismatchedDimensionException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and inner exception.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public MismatchedDimensionException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
