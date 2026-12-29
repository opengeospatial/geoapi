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
using System.Linq;
using OpenGis.Coordinate;
using OpenGis.Geometry;
using OpenGis.Referencing.Crs;
using OpenGis.Referencing.Cs;
using Xunit;

namespace OpenGis.Tests.Coordinate;

/// <summary>
/// Tests the default members of <see cref="ICoordinateSet"/> and the mismatch exceptions.
/// </summary>
public sealed class CoordinateTest
{
    private sealed class Crs() : Named("Plan"), ICoordinateReferenceSystem
    {
        public ICoordinateSystem CoordinateSystem { get; } = new CartesianCs(AxisDirection.East, AxisDirection.North);
    }

    private sealed class Metadata : ICoordinateMetadata
    {
        public ICoordinateReferenceSystem CoordinateReferenceSystem { get; } = new Crs();
    }

    private sealed class Position(ReadOnlyMemory<double> coordinates) : IDirectPosition
    {
        public int Dimension => coordinates.Length;
        public double GetCoordinate(int dimension) => coordinates.Span[dimension];
    }

    /// <summary>Provides only the mandatory members. A single <c>GetEnumerator()</c> method is sufficient.</summary>
    private class CoordinateSet(params double[] coordinates) : ICoordinateSet
    {
        public ICoordinateMetadata CoordinateMetadata { get; } = new Metadata();
        public IEnumerator<IDirectPosition> GetEnumerator()
        {
            for (int i = 0; i < coordinates.Length; i += 2)
            {
                yield return new Position(coordinates.AsMemory(i, 2));
            }
        }
    }

    private sealed class PackedCoordinateSet(double[] coordinates) : CoordinateSet(coordinates), ICoordinateSet
    {
        private readonly ReadOnlyMemory<double> buffer = coordinates;
        public IEnumerable<ReadOnlyMemory<double>>? AsDoubleBuffers() => [buffer];
    }

    [Fact]
    public void Defaults()
    {
        ICoordinateSet set = new CoordinateSet(1, 2, 3, 4);
        Assert.Equal(2, set.Dimension);
        Assert.Null(set.AsDoubleBuffers());
    }

    [Fact]
    public void AllEnumeratorsAreEquivalent()
    {
        ICoordinateSet set = new CoordinateSet(1, 2, 3, 4);
        var x = new List<double>();
        foreach (IDirectPosition position in set)
        {
            x.Add(position.GetCoordinate(0));
        }
        Assert.Equal([1, 3], x);
        Assert.Equal([2, 4], set.Select(p => p.GetCoordinate(1)));
        Assert.Equal(2, ((IEnumerable)set).Cast<IDirectPosition>().Count());
    }

    [Fact]
    public void BuffersAreViews()
    {
        double[] coordinates = [1, 2, 3, 4];
        ICoordinateSet set = new PackedCoordinateSet(coordinates);
        ReadOnlyMemory<double> buffer = Assert.Single(set.AsDoubleBuffers()!);
        coordinates[3] = 9;
        Assert.Equal([1, 2, 3, 9], buffer.ToArray());
        Assert.Equal(set.Count(), buffer.Length / set.Dimension);
    }

    [Fact]
    public void Exceptions()
    {
        var cause = new InvalidOperationException();
        var e = new MismatchedDimensionException("m", cause);
        Assert.Equal("m", e.Message);
        Assert.Same(cause, e.InnerException);
        Assert.IsAssignableFrom<MismatchedCoordinateMetadataException>(e);
        Assert.IsAssignableFrom<ArgumentException>(e);
    }
}
