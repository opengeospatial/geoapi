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
using System.Collections;
using System.Collections.Generic;
using OpenGis.Annotation;
using OpenGis.Geometry;
using OpenGis.Referencing.Operation;

namespace OpenGis.Coordinate;

/// <summary>
/// A collection of coordinate tuples referenced to the same coordinate reference system (CRS).
/// If the CRS is dynamic, the metadata of the coordinate set also contains a coordinate epoch.
/// Operations on the geometry of the tuples within the coordinate set are valid only if all
/// tuples are referenced to the same coordinate epoch.
/// </summary>
/// <remarks>
/// Coordinate sets referenced to one CRS may be referenced to another CRS through the application
/// of a <see cref="ICoordinateOperation">coordinate operation</see>. If the CRS is dynamic, the coordinate set may be
/// converted to another coordinate epoch through a point motion coordinate operation that includes time evolution.
/// </remarks>
/// <seealso cref="ICoordinateOperation.Transform"/>
[Uml("CoordinateSet", Specification.Iso19111)]
public interface ICoordinateSet : IEnumerable<IDirectPosition>
{
    /// <summary>
    /// Gets the coordinate metadata to which this coordinate set is referenced.
    /// Coordinate metadata includes a coordinate reference system (CRS) and,
    /// if the CRS is dynamic, a coordinate epoch.
    /// </summary>
    [Uml("coordinateMetadata", Obligation.Mandatory, Specification.Iso19111)]
    ICoordinateMetadata CoordinateMetadata { get; }

    /// <summary>
    /// Gets the number of dimensions of coordinate tuples. This is determined by the
    /// <see cref="ICoordinateMetadata.CoordinateReferenceSystem">coordinate reference system</see>.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (ease of use):</b> this shortcut has been added
    /// because this is a frequently used information.
    /// </remarks>
    int Dimension => CoordinateMetadata.CoordinateReferenceSystem.CoordinateSystem.Dimension;

    /// <summary>
    /// Returns an enumerator over the positions described by coordinate tuples.
    /// The positions shall be in a well-defined encounter order.
    /// </summary>
    /// <remarks>
    /// <para>For each element, the following constraints shall be met:</para>
    /// <list type="bullet">
    ///   <item><see cref="IDirectPosition.Dimension"/> is equal to <see cref="Dimension"/>.</item>
    ///   <item><see cref="IDirectPosition.CoordinateReferenceSystem"/> is null or equal to
    ///     <see cref="ICoordinateMetadata.CoordinateReferenceSystem"/>.</item>
    /// </list>
    /// <para>
    /// If the coordinates are computed on-the-fly by a coordinate operation, then the enumeration
    /// may throw a <see cref="TransformException"/>.
    /// </para>
    /// </remarks>
    /// <returns>A new enumerator over the positions described by coordinate tuples.</returns>
    [Uml("coordinateTuple", Obligation.Mandatory, Specification.Iso19111)]
    new IEnumerator<IDirectPosition> GetEnumerator();

    /// <inheritdoc/>
    IEnumerator<IDirectPosition> IEnumerable<IDirectPosition>.GetEnumerator() => GetEnumerator();

    /// <inheritdoc/>
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// If the coordinates are packed in sequences of double-precision floating point values, returns views over
    /// those sequences. Otherwise returns <see langword="null"/>. For example, if the number of dimensions is 3,
    /// then the coordinates can be packed in this order: (x₀, y₀, z₀, x₁, y₁, z₁, …).
    /// </summary>
    /// <remarks>
    /// <para>
    /// The coordinates may be packed in a single buffer, or may be partitioned in many buffers. For each buffer,
    /// the number of coordinate tuples is <see cref="ReadOnlyMemory{T}.Length"/> / <see cref="Dimension"/>.
    /// Each buffer may have a different number of coordinate tuples. Each buffer should be a <em>view</em>
    /// over an underlying coordinate array, those arrays should not be copied.
    /// </para>
    /// <para>
    /// Null and empty are not synonymous. A null value means that this coordinate set is not backed by sequences of
    /// double-precision values, or that those values are not packed in the way described above, or are not accessible
    /// for any reason. An empty sequence means that the coordinates are accessible by this method, but there is none
    /// (i.e., this coordinate set is empty). The default implementation returns <see langword="null"/>.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (integration):</b> added for allowing developers to access coordinate tuples
    /// efficiently, including the case where the coordinate values are in the memory of a native application.
    /// </para>
    /// </remarks>
    /// <example>
    /// For an implementation with all coordinates packed in a single array:
    /// <code>
    /// private readonly double[] coordinates = …;
    ///
    /// public IEnumerable&lt;ReadOnlyMemory&lt;double&gt;&gt;? AsDoubleBuffers() => [coordinates];
    /// </code>
    /// </example>
    /// <returns>Views over the sequences of coordinates as double-precision floating point values,
    /// or <see langword="null"/> if not available.</returns>
    /// <seealso cref="IMathTransform.Transform(ReadOnlySpan{double}, Span{double})"/>
    IEnumerable<ReadOnlyMemory<double>>? AsDoubleBuffers() => null;
}
