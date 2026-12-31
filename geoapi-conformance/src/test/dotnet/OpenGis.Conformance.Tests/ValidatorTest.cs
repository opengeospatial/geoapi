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
using Xunit;

namespace OpenGis.Conformance.Tests;

/// <summary>Tests the rules implemented in the <see cref="Validator"/> base class.</summary>
public class ValidatorTest
{
    /// <summary>Gives access to the protected methods.</summary>
    private sealed class Tester(ValidatorContainer container) : Validator(container)
    {
        public void TestMandatory(object? value) => Mandatory(value, "is mandatory");
        public void TestForbidden(object? value) => Forbidden(value, "is forbidden");
        public static void TestBetween(double value) => RequireBetween(0, 1, value, "Wrong.");
        public static void TestEquality(params Element[] values) => ValidateEquality("Test", values);
        public void TestCollection(IEnumerable<string>? values, Action<string> validator, bool mandatory) =>
            ValidateCollection("Test", values, validator, mandatory);
    }

    /// <summary>An element with a configurable implementation of <c>Equals</c>.</summary>
    private sealed class Element(Func<Element, object?, bool> equals, Func<int> hashCode)
    {
        public Element(Func<Element, object?, bool> equals) : this(equals, () => 0) { }
        public override bool Equals(object? obj) => equals(this, obj);
        public override int GetHashCode() => hashCode();
    }

    private static readonly List<int> Empty = [];

    [Fact]
    public void MandatoryRejectsNullAndEmptyCollection()
    {
        var tester = new Tester(new ValidatorContainer());
        Assert.Equal("is mandatory", Assert.Throws<ConformanceException>(() => tester.TestMandatory(null)).Message);
        Assert.Throws<ConformanceException>(() => tester.TestMandatory(Empty));
        tester.TestMandatory(new List<int> { 1 });
        tester.TestMandatory("");
    }

    [Fact]
    public void ForbiddenRejectsPresentValue()
    {
        var tester = new Tester(new ValidatorContainer());
        Assert.Equal("is forbidden", Assert.Throws<ConformanceException>(() => tester.TestForbidden(1)).Message);
        tester.TestForbidden(null);
        tester.TestForbidden(Empty);
    }

    [Fact]
    public void WarningsReplaceErrorsWhenDisabled()
    {
        var warnings = new List<string>();
        var container = new ValidatorContainer
        {
            RequireMandatoryAttributes = false,
            EnforceForbiddenAttributes = false,
            Warning = warnings.Add,
        };
        var tester = new Tester(container);
        tester.TestMandatory(null);
        tester.TestForbidden(1);
        Assert.Equal(["is mandatory", "is forbidden"], warnings);
        container.Warning = null;
        tester.TestMandatory(null);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(double.NaN)]
    public void BetweenAcceptsBoundsAndNaN(double value) => Tester.TestBetween(value);

    [Theory]
    [InlineData(-0.5)]
    [InlineData(1.5)]
    public void BetweenRejectsOutsideValue(double value)
    {
        Assert.StartsWith("Wrong. Value ", Assert.Throws<ConformanceException>(() => Tester.TestBetween(value)).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void CollectionValidatesEachElement()
    {
        var tester = new Tester(new ValidatorContainer());
        var visited = new List<string>();
        tester.TestCollection(["a", "b"], visited.Add, true);
        tester.TestCollection([], visited.Add, false);
        Assert.Equal(["a", "b"], visited);
        Assert.Throws<ConformanceException>(() => tester.TestCollection([], visited.Add, true));
        Assert.Throws<ConformanceException>(() => tester.TestCollection(null, visited.Add, false));
        Assert.Throws<ConformanceException>(() => tester.TestCollection(["a", null!], visited.Add, false));
    }

    [Fact]
    public void EqualityContract()
    {
        static bool Same(object? a, object? b) => ReferenceEquals(a, b);
        Tester.TestEquality(new Element(Same), new Element(Same));
        AssertFails("Equals(this)", new Element((_, _) => false));
        AssertFails("Equals(null)", new Element((_, _) => true));
        AssertFails("symmetric", new Element((_, other) => other is not null), new Element(Same));
        AssertFails("same hash code",
            new Element((_, other) => other is not null, () => 1),
            new Element((_, other) => other is not null, () => 2));
        int count = 0;
        AssertFails("not change", new Element(Same, () => count++));

        // A equals B and B equals C, but A does not equal C.
        var elements = new Element[3];
        for (int i = 0; i < elements.Length; i++)
        {
            int index = i;
            elements[i] = new Element((_, other) =>
                other is Element e && Math.Abs(index - Array.FindIndex(elements, x => ReferenceEquals(x, e))) <= 1);
        }
        AssertFails("transitive", elements);

        static void AssertFails(string message, params Element[] values) =>
            Assert.Contains(message, Assert.Throws<ConformanceException>(() => Tester.TestEquality(values)).Message, StringComparison.Ordinal);
    }
}
