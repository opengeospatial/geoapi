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
using OpenGis.Geometry;
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Parameter;
using OpenGis.Referencing;
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Operation;
using OpenGis.Util;
using OpenGis.Util.Measure;

namespace OpenGis.Conformance.Tests;

// Minimal implementations. They are valid by default, and each test breaks a single rule.
internal sealed class Unit(UnitKind kind, string symbol, double scale) : IUnitOfMeasure
{
    public static readonly Unit Metre = new(UnitKind.Length, "m", 1);
    public static readonly Unit Degree = new(UnitKind.Angle, "°", Math.PI / 180);
    public static readonly Unit Radian = new(UnitKind.Angle, "rad", 1);
    public string Symbol => symbol;
    public string Name => symbol;
    public UnitKind Kind => kind;
    public IUnitOfMeasure SystemUnit => this;
    public double ToSystemUnit(double value) => value * scale;
}

internal abstract class Named(string name) : IIdentifiedObject
{
    public IIdentifier Name { get; init; } = new Identifier(name);
}

internal sealed class Axis(AxisDirection direction) : Named("Axis"), ICoordinateSystemAxis
{
    public string Abbreviation { get; init; } = "a";
    public AxisDirection Direction => direction;
    public IUnitOfMeasure? Unit { get; init; } = Tests.Unit.Metre;
    public double MinimumValue { get; init; } = double.NegativeInfinity;
    public double MaximumValue { get; init; } = double.PositiveInfinity;
}

internal class CoordinateSystem(params Axis[] axes) : Named("CS"), ICoordinateSystem
{
    public CoordinateSystem(int dimension)
        : this([.. Enumerable.Range(0, dimension).Select(_ => new Axis(AxisDirection.Unspecified))]) { }
    public int Dimension => axes.Length;
    public ICoordinateSystemAxis GetAxis(int dimension) => axes[dimension];
}

internal sealed class CartesianCs(params AxisDirection[] directions)
    : CoordinateSystem(Array.ConvertAll(directions, static d => new Axis(d))), ICartesianCs;
internal sealed class AffineCs(params AxisDirection[] directions)
    : CoordinateSystem(Array.ConvertAll(directions, static d => new Axis(d))), IAffineCs;
internal sealed class EllipsoidalCs(int dimension) : CoordinateSystem(dimension), IEllipsoidalCs;
internal sealed class SphericalCs(int dimension) : CoordinateSystem(dimension), ISphericalCs;
internal sealed class CylindricalCs(int dimension) : CoordinateSystem(dimension), ICylindricalCs;
internal sealed class PolarCs(int dimension) : CoordinateSystem(dimension), IPolarCs;
internal sealed class LinearCs(int dimension) : CoordinateSystem(dimension), ILinearCs;
internal sealed class VerticalCs(params Axis[] axes) : CoordinateSystem(axes), IVerticalCs;
internal sealed class ParametricCs(int dimension) : CoordinateSystem(dimension), IParametricCs;
internal sealed class TemporalCs(CoordinateDataType type, params Axis[] axes) : CoordinateSystem(axes), ITemporalCs
{
    public CoordinateDataType CoordinateType => type;
}

internal sealed class TypeName(string name) : ITypeName
{
    private readonly LocalName name = new(NameSpace.Global, name);
    public INameSpace Scope => name.Scope;
    public IGenericName ToFullyQualifiedName() => this;
    public IScopedName Push(IGenericName scope) => name.Push(scope);
    public IInternationalString ToInternationalString() => name.ToInternationalString();
    public int CompareTo(IGenericName? other) => name.CompareTo(other);
    public override string ToString() => name.ToString();
}

internal sealed class Descriptor(string name) : Named(name), IParameterDescriptor
{
    public ITypeName ValueType { get; init; } = new TypeName("Real");
    public Type ValueClass { get; init; } = typeof(double);
    public IReadOnlySet<object>? ValidValues { get; init; }
    public IComparable? MinimumValue { get; init; }
    public IComparable? MaximumValue { get; init; }
    public object? DefaultValue { get; init; }
    public IUnitOfMeasure? Unit { get; init; }
    public int MinimumOccurs { get; init; } = 1;
    public int MaximumOccurs { get; init; } = 1;
    public IParameterValue CreateValue() => new Value(this, DefaultValue);
}

internal sealed class DescriptorGroup(string name, params IGeneralParameterDescriptor[] descriptors) : Named(name), IParameterDescriptorGroup
{
    public IReadOnlyList<IGeneralParameterDescriptor> Descriptors { get; init; } = descriptors;
    public int MinimumOccurs { get; init; } = 1;
    public int MaximumOccurs { get; init; } = 1;
    public Func<string, IGeneralParameterDescriptor>? Search { get; init; }
    public IGeneralParameterDescriptor GetDescriptor(string name) => Search is { } search ? search(name)
        : descriptors.FirstOrDefault(d => d.Name.Code == name) ?? throw new ParameterNotFoundException("Not found", name);
    public IParameterValueGroup CreateValue() => throw new NotSupportedException();
}

internal sealed class Value(IParameterDescriptor descriptor, object? value) : IParameterValue
{
    public IParameterDescriptor Descriptor => descriptor;
    object? IParameterValue.Value => value;
    public IUnitOfMeasure? Unit { get; init; } = descriptor?.Unit;
    public void SetValue(IReadOnlyList<double> values, IUnitOfMeasure unit) => throw new NotSupportedException();
    public void SetValue(double value, IUnitOfMeasure unit) => throw new NotSupportedException();
    public void SetValue(object? value) => throw new NotSupportedException();
    public IParameterValue Clone() => throw new NotSupportedException();
}

internal sealed class ValueGroup(IParameterDescriptorGroup descriptor, params IGeneralParameterValue[] values) : IParameterValueGroup
{
    public IParameterDescriptorGroup Descriptor => descriptor;
    public IReadOnlyList<IGeneralParameterValue> Values { get; init; } = values;
    public Func<string, IParameterValue>? Search { get; init; }
    public IParameterValue GetParameter(string name) => Search is { } search ? search(name)
        : values.OfType<IParameterValue>().First(v => v.Descriptor.Name.Code == name);
    public IReadOnlyList<IParameterValueGroup> GetGroups(string name) => throw new NotSupportedException();
    public IParameterValueGroup AddGroup(string name) => throw new NotSupportedException();
    public IParameterValueGroup Clone() => throw new NotSupportedException();
}

internal class Transform(int source, int target) : IMathTransform
{
    public int SourceDimensions => source;
    public int TargetDimensions => target;
    public bool IsIdentity { get; init; }
    IDirectPosition IMathTransform.Transform(IDirectPosition source, IDirectPosition? target) => throw new NotSupportedException();
    void IMathTransform.Transform(ReadOnlySpan<double> source, Span<double> target) => throw new NotSupportedException();
    public IMatrix Derivative(IDirectPosition? point) => throw new NotSupportedException();
}

internal sealed class Transform1D(int source, int target) : Transform(source, target), IMathTransform1D
{
    double IMathTransform1D.Transform(double value) => value;
    public double Derivative(double value) => 1;
}

internal sealed class Transform2D(int source, int target) : Transform(source, target), IMathTransform2D
{
    (double X, double Y) IMathTransform2D.Transform(double x, double y) => (x, y);
    public IMatrix Derivative(double x, double y) => throw new NotSupportedException();
}

internal sealed class Formula(IInternationalString? text, ICitation? citation) : IFormula
{
    IInternationalString? IFormula.Formula => text;
    public ICitation? Citation => citation;
}

internal sealed class Method() : Named("Method"), IOperationMethod
{
    public IFormula Formula { get; init; } = new Formula(new Text("a = b"), null);
    public IParameterDescriptorGroup Parameters { get; init; } = new DescriptorGroup("Method");
}
