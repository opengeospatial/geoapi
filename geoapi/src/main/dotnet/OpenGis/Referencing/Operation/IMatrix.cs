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

namespace OpenGis.Referencing.Operation;

/// <summary>
/// A two dimensional array of numbers. Row and column numbering begins with zero.
/// </summary>
[Uml("PT_Matrix", Specification.Ogc01009)]
public interface IMatrix
{
    /// <summary>
    /// Gets the number of rows in this matrix.
    /// </summary>
    [Uml("num_row", Obligation.Mandatory, Specification.Ogc01009)]     // Defined in WKT 1
    int RowCount { get; }

    /// <summary>
    /// Gets the number of columns in this matrix.
    /// </summary>
    [Uml("num_col", Obligation.Mandatory, Specification.Ogc01009)]     // Defined in WKT 1
    int ColumnCount { get; }

    /// <summary>
    /// Gets whether this matrix is an identity matrix.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The default is <see langword="true"/> if this matrix is square and if <see cref="GetElement"/>
    /// returns 1 on the diagonal and 0 everywhere else.
    /// </para>
    /// <para>
    /// <b>Departure from OGC 01-009 (ease of use):</b> added as a convenience for a frequently requested operation.
    /// </para>
    /// </remarks>
    bool IsIdentity
    {
        get
        {
            int n = RowCount;
            if (ColumnCount != n)
            {
                return false;
            }

            for (int row = 0; row < n; row++)
            {
                for (int column = 0; column < n; column++)
                {
                    if (GetElement(row, column) != (row == column ? 1 : 0))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }

    /// <summary>
    /// Returns the value at the specified row and column of this matrix.
    /// </summary>
    /// <param name="row">The row number of the value to get (zero indexed).</param>
    /// <param name="column">The column number of the value to get (zero indexed).</param>
    /// <returns>The value at the indexed element.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The specified row or column is out of bounds.</exception>
    [Uml("elt", Obligation.Mandatory, Specification.Ogc01009)]         // Defined in WKT 1
    double GetElement(int row, int column);

    /// <summary>
    /// Modifies the value at the specified row and column of this matrix. This is an optional operation.
    /// The default implementation throws <see cref="NotSupportedException"/>.
    /// </summary>
    /// <param name="row">The row number of the value to set (zero indexed).</param>
    /// <param name="column">The column number of the value to set (zero indexed).</param>
    /// <param name="value">The new matrix element value.</param>
    /// <exception cref="ArgumentOutOfRangeException">The specified row or column is out of bounds.</exception>
    /// <exception cref="NotSupportedException">This matrix is unmodifiable.</exception>
    void SetElement(int row, int column, double value) => throw new NotSupportedException();

    /// <summary>
    /// Returns a modifiable copy of this matrix.
    /// </summary>
    /// <returns>A modifiable copy of this matrix.</returns>
    IMatrix Clone();
}
