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
using System.Globalization;
using System.Linq;
using System.Reflection;
using OpenGis.Annotation;
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Referencing;
using OpenGis.Referencing.Cs;
using OpenGis.Util;
using OpenGis.Util.Measure;
using Xunit;

namespace OpenGis.Tests.Referencing;

/// <summary>
/// Tests the coordinate system interfaces, code lists and factories.
/// </summary>
public sealed class CoordinateSystemTest
{
    private sealed class Text(string value) : IInternationalString
    {
        public string ToString(CultureInfo culture) => value;
        public int CompareTo(IInternationalString? other) =>
            string.CompareOrdinal(value, other?.ToString(CultureInfo.InvariantCulture));
        public override string ToString() => value;
    }

    private sealed class SimpleCitation : ICitation
    {
        public IInternationalString Title { get; } = new Text("Acme");
    }

    private sealed class Identifier(ICitation authority, string code) : IIdentifier
    {
        public ICitation? Authority => authority;
        public string? CodeSpace => "EPSG";
        public string Code => code;
    }

    private sealed class Axis : ICoordinateSystemAxis
    {
        public IIdentifier Name => throw new NotSupportedException();
        public string Abbreviation => "t";
        public AxisDirection Direction => AxisDirection.Future;
        public IUnitOfMeasure? Unit => null;
    }

    // Implements no Dimension, in order to test the defaults.
    private abstract class FixedCs
    {
        private ICoordinateSystemAxis Axis0 { get; } = new Axis();
        public IIdentifier Name => throw new NotSupportedException();
        public ICoordinateSystemAxis GetAxis(int dimension) => Axis0;
    }

    private sealed class CylindricalCs : FixedCs, ICylindricalCs;
    private sealed class PolarCs : FixedCs, IPolarCs;
    private sealed class LinearCs : FixedCs, ILinearCs;
    private sealed class ParametricCs : FixedCs, IParametricCs;
    private sealed class VerticalCs : FixedCs, IVerticalCs;
    private sealed class TemporalCs : FixedCs, ITemporalCs
    {
        public CoordinateDataType CoordinateType => CoordinateDataType.Measure;
    }

    private sealed class CartesianCs : FixedCs, ICartesianCs
    {
        public int Dimension => 2;
        public IReadOnlySet<IIdentifier> Identifiers { get; init; } = new HashSet<IIdentifier>();
    }

    private sealed class EmptyFactory : ICsFactory, ICsAuthorityFactory
    {
        public ICitation Vendor { get; } = new SimpleCitation();
        public ICitation Authority => Vendor;
        public IReadOnlySet<string> GetAuthorityCodes(Type type) => new HashSet<string>();
    }

    private sealed class CartesianFactory : ICsAuthorityFactory
    {
        public ICitation Vendor { get; } = new SimpleCitation();
        public ICitation Authority => Vendor;
        public IReadOnlySet<string> GetAuthorityCodes(Type type) => new HashSet<string>();
        public ICoordinateSystem CreateCoordinateSystem(string code) => new CartesianCs
        {
            Identifiers = new HashSet<IIdentifier> { new Identifier(Authority, "4400") },
        };
    }

    public static TheoryData<ICoordinateSystem, int> FixedDimensions => new()
    {
        { new CylindricalCs(), 3 },
        { new PolarCs(), 2 },
        { new LinearCs(), 1 },
        { new ParametricCs(), 1 },
        { new VerticalCs(), 1 },
        { new TemporalCs(), 1 },
    };

    [Theory]
    [MemberData(nameof(FixedDimensions), DisableDiscoveryEnumeration = true)]
    public void DimensionIsFixedByType(ICoordinateSystem cs, int dimension) => Assert.Equal(dimension, cs.Dimension);

    [Fact]
    public void AxisDefaults()
    {
        ICoordinateSystemAxis axis = new Axis();
        Assert.Equal(double.NegativeInfinity, axis.MinimumValue);
        Assert.Equal(double.PositiveInfinity, axis.MaximumValue);
        Assert.Null(axis.RangeMeaning);
    }

    /// <summary>Values in the same order as in Java, with the UML identifier of the attribute.</summary>
    [Fact]
    public void CodeListValues()
    {
        Assert.Equal(
            "north northNorthEast northEast eastNorthEast east eastSouthEast southEast southSouthEast " +
            "south southSouthWest southWest westSouthWest west westNorthWest northWest northNorthWest up down " +
            "geocentricX geocentricY geocentricZ columnPositive columnNegative rowPositive rowNegative " +
            "displayRight displayLeft displayUp displayDown forward aft port starboard clockwise counterClockwise " +
            "towards awayFrom future past unspecified",
            Identifiers(AxisDirection.Values));
        Assert.Equal("exact wraparound", Identifiers(RangeMeaning.Values));
        Assert.Equal("integer measure dateTime", Identifiers(CoordinateDataType.Values));
        Assert.Same(AxisDirection.CounterClockwise, AxisDirection.ValueOf("COUNTER_CLOCKWISE"));
    }

    private static string Identifiers<T>(IReadOnlyList<T> values) where T : CodeList<T>
    {
        FieldInfo[] fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static);
        Assert.Equal(fields.Length, values.Count);
        foreach (FieldInfo field in fields)
        {
            UmlAttribute uml = field.GetCustomAttribute<UmlAttribute>()!;
            T value = (T)field.GetValue(null)!;
            Assert.Equal(field.Name, value.Name);
            Assert.Equal(uml.Identifier, value.Identifier);
            Assert.Equal(Obligation.Conditional, uml.Obligation);
            Assert.Equal(Specification.Iso19111, uml.Specification);
        }
        return string.Join(' ', values.Select(v => v.Identifier));
    }

    [Fact]
    public void OppositeDirections()
    {
        Assert.Same(AxisDirection.South, AxisDirection.North.Opposite);
        Assert.Same(AxisDirection.EastSouthEast, AxisDirection.WestNorthWest.Opposite);
        Assert.Same(AxisDirection.Down, AxisDirection.Up.Opposite);
        Assert.Same(AxisDirection.Starboard, AxisDirection.Port.Opposite);
        Assert.Same(AxisDirection.Past, AxisDirection.Future.Opposite);
        Assert.Same(AxisDirection.Unspecified, AxisDirection.Unspecified.Opposite);
        foreach (AxisDirection direction in AxisDirection.Values)
        {
            if (direction.Opposite is { } opposite)
            {
                Assert.Same(direction, opposite.Opposite);
            }
            else
            {
                Assert.StartsWith("Geocentric", direction.Name, StringComparison.Ordinal);
            }
        }
    }

    [Theory]
    [InlineData(typeof(ICoordinateSystem), "CoordinateSystem")]
    [InlineData(typeof(ICoordinateSystemAxis), "CoordinateSystemAxis")]
    [InlineData(typeof(IAffineCs), "AffineCS")]
    [InlineData(typeof(ICartesianCs), "CartesianCS")]
    [InlineData(typeof(ICylindricalCs), "CylindricalCS")]
    [InlineData(typeof(IEllipsoidalCs), "EllipsoidalCS")]
    [InlineData(typeof(ILinearCs), "LinearCS")]
    [InlineData(typeof(IParametricCs), "ParametricCS")]
    [InlineData(typeof(IPolarCs), "PolarCS")]
    [InlineData(typeof(ISphericalCs), "SphericalCS")]
    [InlineData(typeof(ITemporalCs), "TemporalCS")]
    [InlineData(typeof(IVerticalCs), "VerticalCS")]
    [InlineData(typeof(AxisDirection), "AxisDirection")]
    [InlineData(typeof(RangeMeaning), "RangeMeaning")]
    [InlineData(typeof(CoordinateDataType), "CoordinateDataType")]
    public void TypesCarryUmlIdentifier(Type type, string identifier)
    {
        UmlAttribute uml = type.GetCustomAttribute<UmlAttribute>()!;
        Assert.Equal(identifier, uml.Identifier);
        Assert.Equal(Specification.Iso19111, uml.Specification);
        Stereotype? expected = type == typeof(ICoordinateSystem) ? Stereotype.Abstract : null;
        Assert.Equal(expected, type.GetCustomAttribute<ClassifierAttribute>()?.Value);
    }

    /// <summary>Identifiers and obligations of the Java <c>@UML</c> annotations (M, O, C), or "none".</summary>
    [Theory]
    [InlineData(typeof(ICoordinateSystem), "Dimension=none, GetAxis=axis:M")]
    [InlineData(typeof(ICoordinateSystemAxis),
        "Abbreviation=axisAbbrev:M, Direction=axisDirection:M, MaximumValue=maximumValue:O, " +
        "MinimumValue=minimumValue:O, RangeMeaning=rangeMeaning:C, Unit=axisUnitID:C")]
    [InlineData(typeof(ITemporalCs), "CoordinateType=coordinateType:M")]
    public void MembersCarryUmlIdentifier(Type type, string expected)
    {
        IEnumerable<string> actual = type.GetMembers()
            .Where(m => m is PropertyInfo || (m is MethodInfo method && !method.IsSpecialName))
            .OrderBy(m => m.Name, StringComparer.Ordinal)
            .Select(m => m.GetCustomAttribute<UmlAttribute>() is { } uml
                ? $"{m.Name}={uml.Identifier}:{uml.Obligation.ToString()[0]}"
                : m.Name + "=none");
        Assert.Equal(expected, string.Join(", ", actual));
    }

    /// <summary>Every <c>Create(…)</c> method is optional and reports the type which is not supported.</summary>
    [Theory]
    [InlineData(typeof(ICsFactory), 15)]
    [InlineData(typeof(ICsAuthorityFactory), 11)]
    public void FactoryMethodsAreUnimplementedByDefault(Type factoryType, int count)
    {
        MethodInfo[] methods = factoryType.GetMethods();
        Assert.Equal(count, methods.Length);
        foreach (MethodInfo method in methods)
        {
            var arguments = new object?[method.GetParameters().Length];
            var e = Assert.Throws<TargetInvocationException>(() => method.Invoke(new EmptyFactory(), arguments));
            var cause = Assert.IsType<UnimplementedServiceException>(e.InnerException);

            // Typed authority factory methods delegate to CreateCoordinateSystem.
            bool delegates = factoryType == typeof(ICsAuthorityFactory) && method.Name.EndsWith("Cs", StringComparison.Ordinal);
            string expected = delegates ? nameof(ICoordinateSystem) : method.ReturnType.Name;
            Assert.Contains($"“Acme” implementation does not support the creation of {expected}", cause.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void AuthorityFactoryChecksType()
    {
        ICsAuthorityFactory factory = new CartesianFactory();
        Assert.IsType<CartesianCs>(factory.CreateCartesianCs("4400"));
        var e = Assert.Throws<NoSuchAuthorityCodeException>(() => factory.CreatePolarCs("EPSG:4400"));
        Assert.Equal("EPSG", e.Authority);
        Assert.Equal("4400", e.AuthorityCode);
        Assert.Equal("EPSG:4400", e.IdentifierCode);
        Assert.Contains(nameof(IPolarCs), e.Message, StringComparison.Ordinal);
    }
}
