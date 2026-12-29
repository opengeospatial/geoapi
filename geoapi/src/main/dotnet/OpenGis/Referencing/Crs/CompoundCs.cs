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
using OpenGis.Metadata;
using OpenGis.Referencing.Cs;

namespace OpenGis.Referencing.Crs;

/// <summary>
/// Default coordinate system of a compound CRS as a view over the CRS components.
/// </summary>
/// <remarks>
/// All operations are delegated to the compound CRS provided by the implementer. There is intentionally no caching,
/// in order to make no assumption about the behavior of the implementer's CRS (in particular whether it is immutable).
/// </remarks>
/// <param name="crs">The CRS provided by the implementer.</param>
internal sealed class CompoundCs(ICompoundCrs crs) : ICoordinateSystem, IIdentifier
{
    /// <summary>
    /// Gets a synthetic name for this coordinate system. Only the <see cref="Code"/> is provided.
    /// </summary>
    public IIdentifier Name => this;

    /// <summary>
    /// Gets a synthetic code for this coordinate system.
    /// </summary>
    public string Code => $"Coordinate system of {crs.Name?.Code ?? crs.ToString()}";

    /// <summary>
    /// Gets the total number of dimensions of all components.
    /// </summary>
    public int Dimension
    {
        get
        {
            int dimension = 0;
            foreach (ICoordinateReferenceSystem component in crs.Components)
            {
                dimension += component.CoordinateSystem.Dimension;
            }

            return dimension;
        }
    }

    /// <summary>
    /// Returns the axis at the specified dimension.
    /// </summary>
    /// <param name="dimension">The zero-based index of the axis.</param>
    /// <returns>The axis at the specified dimension.</returns>
    public ICoordinateSystemAxis GetAxis(int dimension)
    {
        int i = dimension;
        if (i >= 0)
        {
            foreach (ICoordinateReferenceSystem component in crs.Components)
            {
                ICoordinateSystem cs = component.CoordinateSystem;
                int n = cs.Dimension;
                if (i < n)
                {
                    return cs.GetAxis(i);
                }

                i -= n;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(dimension), dimension, null);
    }
}
