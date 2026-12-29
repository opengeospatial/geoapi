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
/// Thrown when a factory cannot create an instance of the requested object.
/// </summary>
/// <remarks>
/// If the failure is caused by an illegal authority code, then the actual exception should be
/// <see cref="OpenGis.Referencing.NoSuchAuthorityCodeException"/>. Otherwise, if the failure is caused by some error in the underlying
/// database (e.g. <see cref="System.IO.IOException"/> or a database exception),
/// then that error should be given as the inner exception.
/// </remarks>
public class FactoryException : Exception
{
    /// <summary>
    /// Initializes a new exception with no detail message.
    /// </summary>
    public FactoryException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public FactoryException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and inner exception.
    /// The inner exception is the error thrown in the underlying database
    /// (e.g. <see cref="System.IO.IOException"/> or a database exception).
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public FactoryException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
