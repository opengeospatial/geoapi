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

namespace OpenGis.Conformance;

/// <summary>
/// Thrown when an object does not comply with a rule of the GeoAPI interface that it implements.
/// </summary>
/// <remarks>
/// This exception does not depend on a test framework. All of them report it as a test failure.
/// </remarks>
public class ConformanceException : Exception
{
    /// <summary>Creates an exception with a default message.</summary>
    public ConformanceException()
    {
    }

    /// <summary>Creates an exception with the specified message.</summary>
    /// <param name="message">The rule that is violated, or <see langword="null"/> if unspecified.</param>
    public ConformanceException(string? message)
        : base(message)
    {
    }

    /// <summary>Creates an exception with the specified message and cause.</summary>
    /// <param name="message">The rule that is violated, or <see langword="null"/> if unspecified.</param>
    /// <param name="innerException">The cause, or <see langword="null"/> if none.</param>
    public ConformanceException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
