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
/// Thrown when a factory does not implement a method.
/// The unimplemented service may be the creation of instances of some type, or the parsing of texts
/// in <i>Well-Known Text</i> (WKT) or <i>Geographic Markup Language</i> (GML) formats.
/// </summary>
public class UnimplementedServiceException : FactoryException
{
    /// <summary>
    /// Initializes a new exception with no detail message.
    /// </summary>
    public UnimplementedServiceException()
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message.
    /// </summary>
    /// <param name="message">The detail message.</param>
    public UnimplementedServiceException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new exception with the specified detail message and inner exception.
    /// </summary>
    /// <param name="message">The detail message.</param>
    /// <param name="innerException">The cause of this exception.</param>
    public UnimplementedServiceException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new exception with a message inferred from the specified factory and object type.
    /// </summary>
    /// <param name="factory">The factory on which a <c>Create(…)</c> method has been invoked.</param>
    /// <param name="type">The type of object that the user requested.</param>
    public UnimplementedServiceException(IFactory factory, Type type)
        : this(factory, type, null)
    {
    }

    /// <summary>
    /// Initializes a new exception with a message inferred from the specified factory, object type and variant.
    /// The exact message formatted by this constructor is unspecified.
    /// </summary>
    /// <param name="factory">The factory on which a <c>Create(…)</c> method has been invoked.</param>
    /// <param name="type">The type of object that the user requested.</param>
    /// <param name="variant">The variant of the type (e.g. "2D", "3D", "spherical", "Cartesian"),
    /// or <see langword="null"/> if none.</param>
    public UnimplementedServiceException(IFactory factory, Type type, string? variant)
        : base(Errors.CannotCreate(factory, type, variant))
    {
    }
}
