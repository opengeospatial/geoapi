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
using System.IO;
using OpenGis.Parameter;
using OpenGis.Util;
using OpenGis.Util.Measure;
using Xunit;

namespace OpenGis.Tests.Parameter;

/// <summary>
/// Tests the default members of the parameter interfaces and the exceptions.
/// </summary>
public sealed class ParameterTest
{
    private sealed class Descriptor<T>(string name) : Named(name), IParameterDescriptor<T>
    {
        public ITypeName ValueType => throw new NotSupportedException();
        public Type ValueClass => typeof(T);
        public IParameterValue<T> CreateValue() => new Parameter<T>(Name.Code, default);
    }

    private sealed class Parameter<T>(string name, T? value, IUnitOfMeasure? unit = null) : IParameterValue<T>
    {
        public IParameterDescriptor<T> Descriptor { get; } = new Descriptor<T>(name);
        public T? Value { get; private set; } = value;
        public IUnitOfMeasure? Unit { get; private set; } = unit;
        public void SetValue(IReadOnlyList<double> values, IUnitOfMeasure unit) => (Value, Unit) = ((T)values, unit);
        public void SetValue(double value, IUnitOfMeasure unit) => (Value, Unit) = ((T)(object)value, unit);
        public void SetValue(object? value) => Value = (T?)value;
        public IParameterValue<T> Clone() => new Parameter<T>(Descriptor.Name.Code, Value, Unit);
    }

    private static readonly int[] Integers = [1, 2];
    private static readonly double[] Doubles = [2, 0];

    // Clone() returns the interface type, which gives access to the default members.
    private static IParameterValue Create(object? value, IUnitOfMeasure? unit = null)
    {
        IParameterValue parameter = new Parameter<object>("p", value, unit);
        return parameter.Clone();
    }

    [Fact]
    public void DescriptorDefaults()
    {
        IParameterDescriptor descriptor = new Descriptor<double>("Scale factor");
        Assert.Equal(ParameterDirection.In, descriptor.Direction);
        Assert.Equal((1, 1), (descriptor.MinimumOccurs, descriptor.MaximumOccurs));
        Assert.Null(descriptor.Description);
        Assert.Null(descriptor.ValidValues);
        Assert.Null(descriptor.MinimumValue);
        Assert.Null(descriptor.MaximumValue);
        Assert.Null(descriptor.DefaultValue);
        Assert.Null(descriptor.Unit);
    }

    [Fact]
    public void SpecializedMembersAreVisibleFromParents()
    {
        var parameter = new Parameter<string>("p", "text");
        IGeneralParameterValue general = parameter;
        Assert.Same(parameter.Descriptor, general.Descriptor);
        Assert.Equal("text", ((IParameterValue)parameter).Value);
        Assert.Equal("text", Assert.IsType<Parameter<string>>(general.Clone()).Value);
        Assert.IsType<Parameter<string>>(general.Descriptor.CreateValue());
    }

    [Fact]
    public void ValuesAreConverted()
    {
        Assert.Equal(4.5, Create(4.5).DoubleValue());
        Assert.Equal(4, Create(4).DoubleValue());
        Assert.Equal(4, Create(4L).IntegerValue());
        Assert.Equal(4, Create(4.9).IntegerValue());        // Truncated as in Java.
        Assert.True(Create(true).BooleanValue());
        Assert.Equal("a", Create("a").StringValue());
        Assert.Equal([1, 2], Create(Integers).IntegerValueList());
        Assert.Equal([2, 0], Create(Doubles).DoubleValueList());
        Assert.Equal("file:///grid.gsb", Create(new Uri("file:///grid.gsb")).ValueFile()?.ToString());
        Assert.Null(Create(null).StringValue());
        Assert.Null(Create(null).DoubleValueList());
    }

    [Fact]
    public void WrongTypesAreRejected()
    {
        var e = Assert.Throws<InvalidParameterTypeException>(() => Create("a").DoubleValue());
        Assert.Equal("p", e.ParameterName);
        Assert.Throws<InvalidParameterTypeException>(() => Create(null).DoubleValue());
        Assert.Throws<InvalidParameterTypeException>(() => Create(null).BooleanValue());
        Assert.Throws<InvalidParameterTypeException>(() => Create(1L << 40).IntegerValue());
        Assert.Throws<InvalidParameterTypeException>(() => Create(double.NaN).IntegerValue());
        Assert.Throws<InvalidParameterTypeException>(() => Create(4).StringValue());
        Assert.Throws<InvalidParameterTypeException>(() => Create(4).ValueFile());
    }

    [Fact]
    public void SetValueOverloads()
    {
        IParameterValue parameter = Create(null);
        parameter.SetValue(4);
        Assert.IsType<int>(parameter.Value);
        parameter.SetValue(4.0);
        Assert.IsType<double>(parameter.Value);
        parameter.SetValue(true);
        Assert.IsType<bool>(parameter.Value);
        parameter.SetValue("text");
        Assert.Equal("text", parameter.Value);
        parameter.SetValue(2, Unit.Kilometre);
        Assert.Equal(2000, parameter.DoubleValue(Unit.Metre));
    }

    [Fact]
    public void UnitsAreConverted()
    {
        Assert.Equal(2, Create(2000.0, Unit.Metre).DoubleValue(Unit.Kilometre), 12);
        Assert.Equal([2000, 0], Create(Doubles, Unit.Kilometre).DoubleValueList(Unit.Metre));
        Assert.True(double.IsNaN(Create(double.NaN, Unit.Metre).DoubleValue(Unit.Kilometre)));

        // Units with an offset. There is no kind for temperature, so the system unit is compared.
        var kelvin = new Unit(UnitKind.Other, "K", 1);
        var celsius = new Unit(UnitKind.Other, "°C", 1, 273.15, system: kelvin);
        Assert.Equal(-273.15, Create(0.0, kelvin).DoubleValue(celsius), 9);
        Assert.Equal(293.15, Create(20.0, celsius).DoubleValue(kelvin), 9);
    }

    [Fact]
    public void InconvertibleUnitsAreRejected()
    {
        Assert.Throws<ArgumentException>(() => Create(2.0, Unit.Metre).DoubleValue(Unit.Degree));
        Assert.Throws<ArgumentException>(() => Create(2.0).DoubleValue(Unit.Metre));
        Assert.Throws<ArgumentException>(
            () => Create(2.0, new Unit(UnitKind.Other, "K", 1)).DoubleValue(new Unit(UnitKind.Other, "cd", 1)));
        Assert.Throws<ArgumentException>(() => Create(Doubles, Unit.Metre).DoubleValueList(Unit.Degree));
        Assert.Throws<ArgumentNullException>(() => Create(2.0, Unit.Metre).DoubleValue(null!));

        // The interface has no inverse conversion, so units that are not linear cannot be the target.
        var logarithmic = new Unit(UnitKind.Length, "log(m)", 1, logarithmic: true);
        Assert.Throws<ArgumentException>(() => Create(50.0, Unit.Metre).DoubleValue(logarithmic));
        Assert.Equal(100, Create(2.0, logarithmic).DoubleValue(Unit.Metre));
    }

    [Fact]
    public void ExceptionsKeepParameterNameAndCause()
    {
        var cause = new IOException("disk");
        var value = new InvalidParameterValueException("m", "p", -1, cause);
        Assert.Equal(("m", "p", -1), (value.Message, value.ParameterName, value.Value));
        Assert.Same(cause, value.InnerException);
        Assert.Equal("p", new ParameterNotFoundException("m", "p", cause).ParameterName);
        Assert.Equal("p", new InvalidParameterNameException("m", "p", cause).ParameterName);
        Assert.Equal("p", new InvalidParameterCardinalityException("m", "p").ParameterName);
        Assert.Null(new InvalidParameterTypeException("m").ParameterName);
        Assert.IsAssignableFrom<ArgumentException>(value);
        Assert.IsAssignableFrom<InvalidOperationException>(new InvalidParameterTypeException());
    }
}
