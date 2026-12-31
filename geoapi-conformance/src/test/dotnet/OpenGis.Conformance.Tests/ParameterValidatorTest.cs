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
using OpenGis.Parameter;
using Xunit;

namespace OpenGis.Conformance.Tests;

/// <summary>Tests <see cref="ParameterValidator"/>.</summary>
public class ParameterValidatorTest
{
    private static readonly ParameterValidator Validator = new ValidatorContainer().Parameter;

    private static void AssertFails(string message, Action validation) =>
        Assert.Contains(message, Assert.Throws<ConformanceException>(validation).Message, StringComparison.Ordinal);

    [Fact]
    public void ValidDescriptors()
    {
        Validator.Dispatch(new Descriptor("a"));
        Validator.Dispatch(new Descriptor("a") { MinimumValue = -1.0, MaximumValue = 1.0, DefaultValue = 1.0, MinimumOccurs = 0 });
        Validator.Dispatch(new Descriptor("a")
        {
            ValueClass = typeof(string),
            ValidValues = new HashSet<object> { "x", "y" },
            DefaultValue = "x",
        });
    }

    [Fact]
    public void InvalidDescriptors()
    {
        AssertFails("have a name", () => Validator.Dispatch(new Descriptor("a") { Name = null! }));
        AssertFails("value type", () => Validator.Dispatch(new Descriptor("a") { ValueType = null! }));
        AssertFails("value class", () => Validator.Dispatch(new Descriptor("a") { ValueClass = null! }));
        AssertFails("type of valid value", () => Validator.Dispatch(new Descriptor("a") { ValidValues = new HashSet<object> { "x" } }));
        AssertFails("type of minimum", () => Validator.Dispatch(new Descriptor("a") { MinimumValue = 1 }));
        AssertFails("type of maximum", () => Validator.Dispatch(new Descriptor("a") { MaximumValue = 1 }));
        AssertFails("type of default", () => Validator.Dispatch(new Descriptor("a") { DefaultValue = 1 }));
        AssertFails("minimum value (2)", () => Validator.Dispatch(new Descriptor("a") { MinimumValue = 2.0, MaximumValue = 1.0 }));
        AssertFails("default value is outside", () => Validator.Dispatch(new Descriptor("a") { MinimumValue = 2.0, DefaultValue = 1.0 }));
        AssertFails("default value is outside", () => Validator.Dispatch(new Descriptor("a") { MaximumValue = 0.0, DefaultValue = 1.0 }));
        AssertFails("illegal minimum", () => Validator.Dispatch(new Descriptor("a") { MinimumOccurs = 2 }));
        AssertFails("illegal maximum", () => Validator.Dispatch(new Descriptor("a") { MaximumOccurs = 2 }));
        AssertFails("not comparable", () => Validator.Dispatch(
            new Descriptor("a") { ValueClass = typeof(object), MinimumValue = 1, MaximumValue = "x" }));
    }

    [Fact]
    public void DescriptorGroups()
    {
        var a = new Descriptor("a");
        var b = new DescriptorGroup("b", new Descriptor("c"));
        Validator.Dispatch(new DescriptorGroup("group"));
        Validator.Dispatch(new DescriptorGroup("group", a, b) { MinimumOccurs = 0, MaximumOccurs = 5 });
        AssertFails("Descriptors", () => Validator.Dispatch(new DescriptorGroup("group") { Descriptors = null! }));
        AssertFails("null elements", () => Validator.Dispatch(new DescriptorGroup("group") { Descriptors = [null!] }));
        AssertFails("not found by its name", () => Validator.Dispatch(new DescriptorGroup("group") { Descriptors = [a] }));
        AssertFails("not consistent", () => Validator.Dispatch(new DescriptorGroup("group", a) { Search = _ => b }));
        AssertFails("negative", () => Validator.Dispatch(new DescriptorGroup("group") { MinimumOccurs = -1 }));
        AssertFails("maximum occurrences", () => Validator.Dispatch(new DescriptorGroup("group") { MaximumOccurs = 0 }));
        AssertFails("value class", () => Validator.Dispatch(
            new DescriptorGroup("group", new DescriptorGroup("b", new Descriptor("c") { ValueClass = null! }))));
    }

    [Fact]
    public void Values()
    {
        var descriptor = new Descriptor("a") { MinimumValue = 0.0, MaximumValue = 2.0, ValidValues = new HashSet<object> { 1.0, 3.0 } };
        Validator.Dispatch(new Value(descriptor, 1.0));
        Validator.Dispatch(new Value(descriptor, null));
        AssertFails("have a descriptor", () => Validator.Dispatch(new Value(null!, 1.0)));
        AssertFails("type of value", () => Validator.Dispatch(new Value(descriptor, 1)));
        AssertFails("greater than 2", () => Validator.Dispatch(new Value(descriptor, 3.0)));
        AssertFails("less than 0", () => Validator.Dispatch(new Value(descriptor, -1.0)));
        AssertFails("valid values", () => Validator.Dispatch(new Value(descriptor, 2.0)));
        AssertFails("illegal maximum", () => Validator.Dispatch(new Value(new Descriptor("a") { MaximumOccurs = 2 }, 1.0)));
    }

    /// <summary>A value and its descriptor can have different units.</summary>
    [Fact]
    public void ValuesInOtherUnits()
    {
        var latitude = new Descriptor("a") { MinimumValue = -90.0, MaximumValue = 90.0, Unit = Unit.Degree };
        Validator.Dispatch(new Value(latitude, 45.0));
        Validator.Dispatch(new Value(latitude, Math.PI / 2) { Unit = Unit.Radian });
        Validator.Dispatch(new Value(latitude, -Math.PI / 2) { Unit = Unit.Radian });
        AssertFails("outside", () => Validator.Dispatch(new Value(latitude, 2.0) { Unit = Unit.Radian }));
        AssertFails("not compatible", () => Validator.Dispatch(new Value(latitude, 2.0) { Unit = Unit.Metre }));

        var radians = new Descriptor("a") { MinimumValue = -Math.PI / 2, MaximumValue = Math.PI / 2, Unit = Unit.Radian };
        Validator.Dispatch(new Value(radians, 45.0) { Unit = Unit.Degree });
        Validator.Dispatch(new Value(new Descriptor("a") { Unit = Unit.Radian }, 1E+6) { Unit = Unit.Degree });
    }

    [Fact]
    public void ValueGroups()
    {
        var a = new Descriptor("a");
        var b = new DescriptorGroup("b", a);
        var group = new DescriptorGroup("group", a, b);
        var value = new Value(a, 1.0);
        Validator.Dispatch(new ValueGroup(group));
        Validator.Dispatch(new ValueGroup(group, value, new ValueGroup(b, new Value(a, 2.0)), new ValueGroup(b)));
        AssertFails("have a descriptor", () => Validator.Dispatch(new ValueGroup(null!)));
        AssertFails("Values", () => Validator.Dispatch(new ValueGroup(group) { Values = null! }));
        AssertFails("null elements", () => Validator.Dispatch(new ValueGroup(group) { Values = [null!] }));
        AssertFails("not found by its name", () => Validator.Dispatch(new ValueGroup(b, new Value(new Descriptor("x"), 1.0))));
        AssertFails("descriptor of \"a\"", () => Validator.Dispatch(new ValueGroup(b, new Value(new Descriptor("a"), 1.0))));
        AssertFails("GetParameter(\"a\")", () => Validator.Dispatch(new ValueGroup(b, value) { Search = _ => new Value(a, 1.0) }));
        AssertFails("not found by its name", () => Validator.Dispatch(
            new ValueGroup(b, value) { Search = name => throw new ParameterNotFoundException("Not found", name) }));
        AssertFails("type of value", () => Validator.Dispatch(new ValueGroup(group, new ValueGroup(b, new Value(a, "x")))));
    }

    /// <summary>An implementation in progress can be validated without a cascade of errors.</summary>
    [Fact]
    public void MissingValuesAreWarningsWhenNotRequired()
    {
        var warnings = new List<string>();
        var container = new ValidatorContainer { RequireMandatoryAttributes = false, Warning = warnings.Add };
        container.Validate(new Value(null!, 1.0));
        container.Validate(new ValueGroup(null!, new Value(null!, 1.0)));
        container.Validate(new Descriptor("a") { ValueClass = null!, ValueType = null!, MinimumValue = 1.0 });
        container.Validate(new Method { Formula = null!, Parameters = null! });
        container.Validate(new CartesianCs(null!, null!));
        Assert.Equal(9, warnings.Count);
    }
}
