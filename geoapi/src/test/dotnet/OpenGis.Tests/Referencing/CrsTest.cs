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
using System.Collections.Generic;
using System.Linq;
using OpenGis.Metadata.Quality;
using OpenGis.Referencing;
using OpenGis.Referencing.Crs;
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Datum;
using OpenGis.Referencing.Operation;
using Xunit;

namespace OpenGis.Tests.Referencing;

/// <summary>
/// Tests the default members of the CRS interfaces and the inference of reference system types.
/// </summary>
public sealed class CrsTest
{
    private sealed class GeodeticDatum() : Named("WGS 84"), IGeodeticDatum
    {
        public IEllipsoid Ellipsoid => null!;
        public IPrimeMeridian PrimeMeridian => null!;
    }

    private sealed class Ensemble() : Named("WGS 84 ensemble"), IDatumEnsemble<IGeodeticDatum>
    {
        public IReadOnlyCollection<IGeodeticDatum> Members => [];
        public IPositionalAccuracy EnsembleAccuracy => null!;
    }

    private sealed class GeographicCrs(string name = "WGS 84", int dimension = 2) : Named(name), IGeographicCrs
    {
        public IGeodeticDatum? Datum { get; } = new GeodeticDatum();
        public IDatumEnsemble<IGeodeticDatum>? DatumEnsemble { get; } = new Ensemble();
        public IEllipsoidalCs CoordinateSystem { get; } = dimension == 2
            ? new EllipsoidalCs(AxisDirection.North, AxisDirection.East)
            : new EllipsoidalCs(AxisDirection.North, AxisDirection.East, AxisDirection.Up);
    }

    private sealed class GeocentricCrs() : Named("Geocentric"), IGeodeticCrs
    {
        public IGeodeticDatum? Datum => null;
        public ICoordinateSystem CoordinateSystem { get; } = new CartesianCs(
            AxisDirection.GeocentricX, AxisDirection.GeocentricY, AxisDirection.GeocentricZ);
    }

    private sealed class ProjectedCrs(IGeodeticCrs baseCrs) : Named("Projected"), IProjectedCrs
    {
        public IGeodeticCrs BaseCrs => baseCrs;
        public IConversion ConversionFromBase => null!;
        public ICartesianCs CoordinateSystem { get; } = new CartesianCs(AxisDirection.East, AxisDirection.North);
    }

    // A CRS which is both derived and geodetic has two default implementations of the base datum. It must choose.
    private sealed class DerivedGeodeticCrs(IGeodeticCrs baseCrs) : Named("Derived"), IDerivedCrs, IGeodeticCrs
    {
        public ISingleCrs BaseCrs => baseCrs;
        public IConversion ConversionFromBase => null!;
        public ICoordinateSystem CoordinateSystem => baseCrs.CoordinateSystem;
        public IGeodeticDatum? Datum => baseCrs.Datum;
        IDatum? ISingleCrs.Datum => Datum;
        IDatumEnsemble<IDatum>? ISingleCrs.DatumEnsemble => baseCrs.DatumEnsemble;
    }

    private sealed class VerticalCrs(string name = "Height") : Named(name), IVerticalCrs
    {
        public IVerticalDatum? Datum => null;
        public IVerticalCs CoordinateSystem { get; } = new VerticalCs();
    }

    private sealed class TemporalCrs(string name = "Time") : Named(name), ITemporalCrs
    {
        public ITemporalDatum? Datum => null;
        public ITemporalCs CoordinateSystem { get; } = new TemporalCs();
    }

    private sealed class EngineeringCrs(ICoordinateSystem cs) : Named("Engineering"), IEngineeringCrs
    {
        public IEngineeringDatum? Datum => null;
        public ICoordinateSystem CoordinateSystem => cs;
    }

    private sealed class CompoundCrs(string name, params ICoordinateReferenceSystem[] components)
        : Named(name), ICompoundCrs
    {
        public ICoordinateReferenceSystem[] Array => components;
        public IReadOnlyList<ICoordinateReferenceSystem> Components => components;
    }

    [Fact]
    public void SpecializedPropertiesAreVisibleFromParents()
    {
        var crs = new GeographicCrs();
        Assert.Same(crs.CoordinateSystem, ((ISingleCrs)crs).CoordinateSystem);
        Assert.Same(crs.CoordinateSystem, ((ICoordinateReferenceSystem)crs).CoordinateSystem);
        Assert.Same(crs.Datum, ((ISingleCrs)crs).Datum);
        Assert.Same(crs.DatumEnsemble, ((ISingleCrs)crs).DatumEnsemble);
        Assert.Null(((ISingleCrs)new VerticalCrs()).DatumEnsemble);
    }

    [Fact]
    public void DerivedCrsInheritsDatumOfBase()
    {
        var geographic = new GeographicCrs();
        IProjectedCrs projected = new ProjectedCrs(geographic);
        Assert.Same(geographic.Datum, projected.Datum);
        Assert.Same(geographic.DatumEnsemble, projected.DatumEnsemble);
        foreach (ISingleCrs crs in new ISingleCrs[] { projected, new DerivedGeodeticCrs(geographic) })
        {
            Assert.Same(geographic, Assert.IsAssignableFrom<IDerivedCrs>(crs).BaseCrs);
            Assert.Same(geographic.Datum, crs.Datum);
            Assert.Same(geographic.DatumEnsemble, crs.DatumEnsemble);
        }
    }

    /// <summary>Two nested compound CRS are not a recursion. Java fails in this case.</summary>
    [Fact]
    public void CompoundCrsIsFlattened()
    {
        var horizontal = new CompoundCrs("A", new GeographicCrs("G"), new VerticalCrs("V"));
        var other = new CompoundCrs("B", new TemporalCrs("T1"), new TemporalCrs("T2"));
        ICompoundCrs crs = new CompoundCrs("C", horizontal, other);
        Assert.Equal(["G", "V", "T1", "T2"], crs.SingleComponents.Select(c => c.Name.Code));

        // Same component twice.
        crs = new CompoundCrs("D", other, other);
        Assert.Equal(["T1", "T2", "T1", "T2"], crs.SingleComponents.Select(c => c.Name.Code));
    }

    [Fact]
    public void RecursiveCompoundCrsIsDetected()
    {
        var inner = new CompoundCrs("Inner", new VerticalCrs(), new VerticalCrs());
        var outer = new CompoundCrs("Outer", new GeographicCrs(), inner);
        inner.Array[1] = outer;
        Assert.Throws<InvalidOperationException>(() => ((ICompoundCrs)outer).SingleComponents);
    }

    [Fact]
    public void CompoundCoordinateSystem()
    {
        ICoordinateReferenceSystem crs = new CompoundCrs("GVT", new GeographicCrs(), new VerticalCrs(), new TemporalCrs());
        ICoordinateSystem cs = crs.CoordinateSystem;
        Assert.Equal("Coordinate system of GVT", cs.Name.Code);
        Assert.Equal(4, cs.Dimension);
        Assert.Equal(
            [AxisDirection.North, AxisDirection.East, AxisDirection.Up, AxisDirection.Future],
            Enumerable.Range(0, 4).Select(i => cs.GetAxis(i).Direction));
        Assert.Throws<ArgumentOutOfRangeException>(() => cs.GetAxis(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => cs.GetAxis(4));
    }

    public static TheoryData<IReferenceSystem, string> Types => new()
    {
        { new GeographicCrs(), "geodeticGeographic2D" },
        { new GeographicCrs("3D", 3), "geodeticGeographic3D" },
        { new GeocentricCrs(), "geodeticGeocentric" },
        { new ProjectedCrs(new GeographicCrs()), "projected" },
        { new VerticalCrs(), "vertical" },
        { new TemporalCrs(), "temporal" },
        { new CompoundCrs("GV", new GeographicCrs(), new VerticalCrs()), "compoundGeographic2DVertical" },
        { new CompoundCrs("GT", new GeographicCrs("3D", 3), new TemporalCrs()), "compoundGeographic3DTemporal" },
        {
            new CompoundCrs("PVT", new CompoundCrs("PV", new ProjectedCrs(new GeographicCrs()), new VerticalCrs()), new TemporalCrs()),
            "compoundProjectedVerticalTemporal"
        },
        // "engineering" is the most general value, used only if the other engineering types do not match.
        { new EngineeringCrs(new LinearCs()), "linear" },
        { new EngineeringCrs(new CartesianCs(AxisDirection.ColumnPositive, AxisDirection.RowPositive)), "engineeringImage" },
        { new EngineeringCrs(new CartesianCs(AxisDirection.East, AxisDirection.North)), "engineering" },
    };

    [Theory]
    [MemberData(nameof(Types), DisableDiscoveryEnumeration = true)]
    public void ReferenceSystemTypeIsInferred(IReferenceSystem crs, string expected) =>
        Assert.Equal(expected, crs.ReferenceSystemType?.Identifier);

    [Fact]
    public void ReferenceSystemTypeIsNullIfUnknown()
    {
        IReferenceSystem crs = new CompoundCrs("VV", new VerticalCrs(), new VerticalCrs());
        Assert.Null(crs.ReferenceSystemType);
    }

    [Fact]
    public void ReferenceSystemTypeConditions()
    {
        var image = new EngineeringCrs(new CartesianCs(AxisDirection.ColumnPositive, AxisDirection.RowPositive));
        var plan = new EngineeringCrs(new CartesianCs(AxisDirection.East, AxisDirection.North));
        Assert.True(ReferenceSystemType.EngineeringImage.IsInstance(image));
        Assert.False(ReferenceSystemType.EngineeringImage.IsInstance(plan));
        Assert.True(ReferenceSystemType.Linear.IsInstance(new EngineeringCrs(new LinearCs())));
        Assert.False(ReferenceSystemType.Linear.IsInstance(plan));
        Assert.False(ReferenceSystemType.Vertical.IsInstance(null));
        Assert.False(ReferenceSystemType.GeographicIdentifier.IsInstance(plan));
        Assert.Equal(28, ReferenceSystemType.Values.Count(v => v.Identifier is not null));
    }

    [Fact]
    public void CustomReferenceSystemTypes()
    {
        ReferenceSystemType type = ReferenceSystemType.ValueOf("TestSingle", typeof(ISingleCrs));
        Assert.Same(type, ReferenceSystemType.ValueOf("TestSingle", typeof(ISingleCrs)));
        Assert.Throws<ArgumentException>(() => ReferenceSystemType.ValueOf("TestSingle", typeof(IVerticalCrs)));
        Assert.Throws<ArgumentException>(() => ReferenceSystemType.ValueOf("TestString", typeof(string)));

        ReferenceSystemType compound = ReferenceSystemType.Vertical.Compound("TestVerticalTwice", ReferenceSystemType.Vertical);
        Assert.True(compound.IsInstance(new CompoundCrs("VV", new VerticalCrs(), new VerticalCrs())));
        Assert.Same(ReferenceSystemType.CompoundGeographic2DVertical,
            ReferenceSystemType.GeodeticGeographic2D.Compound("CompoundGeographic2DVertical", ReferenceSystemType.Vertical));
        Assert.Throws<InvalidOperationException>(
            () => ReferenceSystemType.EngineeringDesign.Compound("TestDesign", ReferenceSystemType.Vertical));
    }
}
