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
using OpenGis.Referencing.Crs;

namespace OpenGis.Geometry;

/// <summary>
/// Holds the coordinates for a position within some coordinate reference system.
/// </summary>
/// <remarks>
/// <para>
/// A direct position can optionally be modifiable. If it is unmodifiable, then <see cref="SetCoordinate"/>
/// throws <see cref="NotSupportedException"/>.
/// </para>
/// <para>
/// Implementations should override <see cref="object.Equals(object)"/> and <see cref="object.GetHashCode"/>.
/// Two direct positions should be considered equal if they have the same number of dimensions, the same coordinate
/// values in the sense of <see cref="double.Equals(double)"/>, and equal coordinate reference systems.
/// </para>
/// <para>
/// <b>Departure from ISO 19107 (ease of use):</b> the ISO specification defines this interface in the <c>coordinate</c>
/// sub-package. GeoAPI moved this interface into the root geometry namespace for convenience,
/// because it is extensively used.
/// </para>
/// </remarks>
[Classifier(Stereotype.DataType)]
[Uml("DirectPosition", Specification.Iso19107, Version = 2003)]
public interface IDirectPosition
{
    /// <summary>
    /// Gets the coordinate reference system (CRS) in which the coordinate tuple is given.
    /// May be <see langword="null"/> if this particular position is included in a larger object
    /// with such a reference to a CRS.
    /// </summary>
    /// <remarks>
    /// If null, the CRS is implicitly assumed to take on the value of the containing object's CRS.
    /// The default implementation returns <see langword="null"/>. Implementations should provide a value
    /// if the CRS is known or can be taken from the containing object.
    /// </remarks>
    [Uml("coordinateReferenceSystem", Obligation.Mandatory, Specification.Iso19107, Version = 2003)]
    ICoordinateReferenceSystem? CoordinateReferenceSystem => null;

    /// <summary>
    /// Gets the length of the coordinate sequence (the number of entries).
    /// This is determined by the <see cref="CoordinateReferenceSystem">coordinate reference system</see>.
    /// </summary>
    [Uml("dimension", Obligation.Mandatory, Specification.Iso19107, Version = 2003)]
    int Dimension { get; }

    /// <summary>
    /// Returns a <em>copy</em> of the coordinates as an array of length equal to the <see cref="Dimension"/>.
    /// Changes to the returned array will not affect this position.
    /// </summary>
    /// <returns>A copy of the coordinates.</returns>
    [Uml("coordinate", Obligation.Mandatory, Specification.Iso19107, Version = 2003)]
    double[] GetCoordinates()
    {
        double[] coordinates = new double[Dimension];
        for (int i = 0; i < coordinates.Length; i++)
        {
            coordinates[i] = GetCoordinate(i);
        }

        return coordinates;
    }

    /// <summary>
    /// Returns the coordinate at the specified dimension.
    /// </summary>
    /// <param name="dimension">The dimension in the range 0 to <see cref="Dimension"/> - 1.</param>
    /// <returns>The coordinate at the specified dimension.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The given index is negative or is equal or greater
    /// than the <see cref="Dimension">number of dimensions</see>.</exception>
    double GetCoordinate(int dimension);

    /// <summary>
    /// Sets the coordinate value along the specified dimension. This is an optional operation.
    /// The default implementation throws <see cref="NotSupportedException"/>.
    /// </summary>
    /// <param name="dimension">The dimension for the coordinate of interest.</param>
    /// <param name="value">The coordinate value of interest.</param>
    /// <exception cref="ArgumentOutOfRangeException">The given index is negative or is equal or greater
    /// than the <see cref="Dimension">number of dimensions</see>.</exception>
    /// <exception cref="NotSupportedException">This direct position is immutable.</exception>
    void SetCoordinate(int dimension, double value) => throw new NotSupportedException();
}
