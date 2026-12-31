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
using Xunit;

namespace OpenGis.Tests.Geometry;

/// <summary>
/// Tests the default members of <see cref="IDirectPosition"/>.
/// </summary>
public sealed class GeometryTest
{
    private sealed class Position(params double[] coordinates) : IDirectPosition
    {
        public int Dimension => coordinates.Length;
        public double GetCoordinate(int dimension) => coordinates[dimension];
    }

    [Fact]
    public void DirectPositionDefaults()
    {
        IDirectPosition position = new Position(3, 4, 5);
        Assert.Null(position.CoordinateReferenceSystem);
        Assert.Throws<NotSupportedException>(() => position.SetCoordinate(0, 1));

        double[] copy = position.GetCoordinates();
        Assert.Equal([3, 4, 5], copy);
        copy[0] = 9;
        Assert.Equal(3, position.GetCoordinate(0));
    }
}
