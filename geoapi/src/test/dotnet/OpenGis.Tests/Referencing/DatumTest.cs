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
using System.Collections.Generic;
using System.Linq;
using OpenGis.Metadata.Quality;
using OpenGis.Referencing.Datum;
using OpenGis.Util.Measure;
using Xunit;

namespace OpenGis.Tests.Referencing;

/// <summary>
/// Tests the default members of the datum interfaces.
/// </summary>
public sealed class DatumTest
{
    private sealed class Ellipsoid(double major, double minor, double ivf, bool definitive, double? median = null)
        : Named("Ellipsoid"), IEllipsoid
    {
        public IUnitOfMeasure AxisUnit => Unit.Metre;
        public double SemiMajorAxis => major;
        public double? SemiMedianAxis => median;
        public double SemiMinorAxis => minor;
        public double InverseFlattening => ivf;
        public bool IsIvfDefinitive => definitive;
    }

    private sealed class VerticalDatum(string name) : Named(name), IVerticalDatum;

    private sealed class Ensemble(params VerticalDatum[] members) : Named("Ensemble"), IDatumEnsemble<IVerticalDatum>
    {
        public IReadOnlyCollection<IVerticalDatum> Members => members;
        public IPositionalAccuracy EnsembleAccuracy => null!;
    }

    [Theory]
    [InlineData(6371000, 6371000, double.PositiveInfinity, true, null, true)]
    [InlineData(6371000, 6371000, double.PositiveInfinity, false, null, true)]
    [InlineData(6378137, 6356752, 298.257223563, true, null, false)]
    [InlineData(6378137, 6356752, 298.257223563, false, null, false)]
    [InlineData(6371000, 6371000, double.PositiveInfinity, true, 6370000d, false)]
    public void IsSphere(double major, double minor, double ivf, bool definitive, double? median, bool expected)
    {
        IEllipsoid ellipsoid = new Ellipsoid(major, minor, ivf, definitive, median);
        Assert.Equal(expected, ellipsoid.IsSphere);
    }

    [Fact]
    public void OptionalMembersAreNullByDefault()
    {
        IVerticalDatum datum = new VerticalDatum("Geoid");
        Assert.Null(datum.AnchorDefinition);
        Assert.Null(datum.ConventionalRS);
        Assert.Null(datum.RealizationMethod);
    }

    /// <summary>An ensemble of a specific type of datum can be used where any type of datum is accepted.</summary>
    [Fact]
    public void EnsembleIsCovariant()
    {
        IDatumEnsemble<IDatum> ensemble = new Ensemble(new VerticalDatum("A"), new VerticalDatum("B"));
        Assert.Equal(["A", "B"], ensemble.Members.Select(m => m.Name.Code));
    }

    /// <summary>Keys must have the same values as in Java.</summary>
    [Fact]
    public void PropertyKeys() => Assert.Equal(
        ["anchorDefinition", "anchorEpoch", "publicationDate", "conventionalRS"],
        new[] { IDatum.AnchorDefinitionKey, IDatum.AnchorEpochKey, IDatum.PublicationDateKey, IDatum.ConventionalRSKey });

    [Fact]
    public void RealizationMethods()
    {
        Assert.Equal("levelling geoid tidal", string.Join(' ', RealizationMethod.Values.Select(v => v.Identifier)));
        Assert.Same(RealizationMethod.Tidal, RealizationMethod.ValueOf("TIDAL"));
    }
}
