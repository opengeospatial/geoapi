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
using System.Reflection;
using System.Threading.Tasks;
using OpenGis.Annotation;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests.Util;

/// <summary>
/// A code list used only by <see cref="CodeListTest"/>, following the documented subclass pattern.
/// </summary>
public sealed class SampleCode : CodeList<SampleCode>
{
    [Uml("north", Obligation.Conditional, Specification.Iso19111)]
    public static readonly SampleCode North = new(nameof(North), "north");

    [Uml("northEast", Obligation.Conditional, Specification.Iso19111)]
    public static readonly SampleCode NorthEast = new(nameof(NorthEast), "northEast");

    [Uml("east", Obligation.Conditional, Specification.Iso19111)]
    public static readonly SampleCode East = new(nameof(East), "east");

    public const int PredefinedCount = 3;

    private static SampleCode[] values = InitialValues(North, NorthEast, East);

    private SampleCode(string name, string? identifier = null) : base(name, identifier) { }

    public static IReadOnlyList<SampleCode> Values => GetValues(ref values);
    public static SampleCode ValueOf(string name) => ValueOf(ref values, name, static n => new SampleCode(n));
    public override IReadOnlyList<SampleCode> Family => Values;

    /// <summary>Builds an initial list from new values with the given names, to test <c>InitialValues</c> checks.</summary>
    public static SampleCode[] CreateList(params string[] names) => InitialValues([.. names.Select(n => new SampleCode(n))]);

    /// <summary>Builds an initial list containing an already listed value.</summary>
    public static SampleCode[] CreateListWithListedValue() => InitialValues(North);

    /// <summary>Builds an initial list containing a null value, as when the list field is declared too early.</summary>
    public static SampleCode[] CreateListWithNull() => InitialValues([null!]);
}

/// <summary>
/// A code list touched only by <see cref="CodeListTest.ConcurrentValueOfAsFirstAccessSeesPredefinedValues"/>,
/// so <c>ValueOf</c> is its very first access, from many threads at once.
/// No static constructor: the list field alone guarantees initialization order.
/// </summary>
public sealed class ColdStartCode : CodeList<ColdStartCode>
{
    public static readonly ColdStartCode Alpha = new(nameof(Alpha), "alpha");
    public static readonly ColdStartCode Beta = new(nameof(Beta), "beta");

    private static ColdStartCode[] values = InitialValues(Alpha, Beta);

    private ColdStartCode(string name, string? identifier = null) : base(name, identifier) { }

    public static IReadOnlyList<ColdStartCode> Values => GetValues(ref values);
    public static ColdStartCode ValueOf(string name) => ValueOf(ref values, name, static n => new ColdStartCode(n));
    public override IReadOnlyList<ColdStartCode> Family => Values;
}

public sealed class CodeListTest
{
    [Fact]
    public void BaseClassCarriesUmlIdentifier()
    {
        UmlAttribute uml = typeof(CodeList<>).GetCustomAttribute<UmlAttribute>()!;
        Assert.Equal("CodeList", uml.Identifier);
        Assert.Equal(Specification.Iso19103, uml.Specification);
    }

    [Fact]
    public void PredefinedValuesAreInDeclarationOrder()
    {
        Assert.Same(SampleCode.North, SampleCode.Values[0]);
        Assert.Same(SampleCode.NorthEast, SampleCode.Values[1]);
        Assert.Same(SampleCode.East, SampleCode.Values[2]);
        for (int i = 0; i < SampleCode.PredefinedCount; i++)
        {
            Assert.Equal(i, SampleCode.Values[i].Ordinal);
        }
    }

    /// <summary>
    /// The UML identifier is given twice: in [Uml] and in the constructor. Both must agree,
    /// and the name given to the constructor must be the field name.
    /// </summary>
    [Fact]
    public void UmlAttributeMatchesConstructorArguments()
    {
        FieldInfo[] fields = typeof(SampleCode).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(SampleCode)).ToArray();
        Assert.Equal(SampleCode.PredefinedCount, fields.Length);
        foreach (FieldInfo field in fields)
        {
            var value = (SampleCode)field.GetValue(null)!;
            UmlAttribute uml = field.GetCustomAttribute<UmlAttribute>()!;
            Assert.Equal(field.Name, value.Name);
            Assert.Equal(uml.Identifier, value.Identifier);
        }
    }

    [Theory]
    [InlineData("NorthEast")]   // C# name
    [InlineData("northEast")]   // UML identifier
    [InlineData("NORTH_EAST")]  // Java constant name
    [InlineData("north-east")]
    public void ValueOfFindsPredefinedValue(string name)
    {
        Assert.Same(SampleCode.NorthEast, SampleCode.ValueOf(name));
    }

    [Fact]
    public void ValueOfCreatesNewValueOnce()
    {
        SampleCode created = SampleCode.ValueOf("CustomDirection");
        Assert.Equal("CustomDirection", created.Name);
        Assert.Null(created.Identifier);
        Assert.True(created.Ordinal >= SampleCode.PredefinedCount);
        Assert.Same(created, SampleCode.Values[created.Ordinal]);
        Assert.Same(created, SampleCode.ValueOf("custom_direction"));
    }

    /// <summary>
    /// Names are not restricted to US-ASCII: Unicode letters, including letters outside
    /// the Basic Multilingual Plane, are kept when comparing names.
    /// </summary>
    [Fact]
    public void ValueOfAcceptsUnicodeLetters()
    {
        SampleCode created = SampleCode.ValueOf("Nord-Est-\u00C9t\u00E9");
        Assert.Same(created, SampleCode.ValueOf("nord_est_\u00C9T\u00C9"));
        SampleCode supplementary = SampleCode.ValueOf("Code\U0001D49C");      // MATHEMATICAL SCRIPT CAPITAL A
        Assert.Same(supplementary, SampleCode.ValueOf("code-\U0001D49C"));
        Assert.NotSame(supplementary, SampleCode.ValueOf("Code"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("__")]
    public void ValueOfRejectsNamesWithoutLettersOrDigits(string name)
    {
        Assert.Throws<ArgumentException>(() => SampleCode.ValueOf(name));
    }

    [Fact]
    public void ValueOfRejectsNull()
    {
        Assert.Throws<ArgumentNullException>(() => SampleCode.ValueOf(null!));
    }

    [Fact]
    public void InitialValuesRejectsDuplicateName()
    {
        Assert.Throws<ArgumentException>(() => SampleCode.CreateList("Up", "UP"));
    }

    [Fact]
    public void InitialValuesRejectsValueAlreadyListed()
    {
        Assert.Throws<ArgumentException>(SampleCode.CreateListWithListedValue);
    }

    [Fact]
    public void InitialValuesRejectsNull()
    {
        Assert.Throws<ArgumentNullException>(SampleCode.CreateListWithNull);
    }

    [Fact]
    public void ConcurrentValueOfCreatesASingleValue()
    {
        var results = new SampleCode[64];
        Parallel.For(0, results.Length, i => results[i] = SampleCode.ValueOf("ConcurrentDirection"));
        Assert.Single(results.Distinct());
        Assert.Single(SampleCode.Values, v => v.Name == "ConcurrentDirection");
        IReadOnlyList<SampleCode> all = SampleCode.Values;
        for (int i = 0; i < all.Count; i++)
        {
            Assert.Equal(i, all[i].Ordinal);
        }
    }

    /// <summary>
    /// Many threads call <c>ValueOf</c> as the very first access to a code list type.
    /// The predefined values must be found (not duplicated), and no thread may block.
    /// </summary>
    [Fact]
    public void ConcurrentValueOfAsFirstAccessSeesPredefinedValues()
    {
        var results = new ColdStartCode[64];
        Parallel.For(0, results.Length, i => results[i] = ColdStartCode.ValueOf(i % 2 == 0 ? "beta" : "Alpha"));
        for (int i = 0; i < results.Length; i++)
        {
            Assert.Same(i % 2 == 0 ? ColdStartCode.Beta : ColdStartCode.Alpha, results[i]);
        }
        Assert.Equal(2, ColdStartCode.Values.Count);
    }

    [Fact]
    public void ExposesNamesOrdinalAndFamily()
    {
        SampleCode north = SampleCode.North;
        Assert.Equal("North", north.Name);
        Assert.Equal("north", north.Identifier);
        Assert.Equal(["North", "north"], north.Names);
        Assert.Equal(0, north.Ordinal);
        Assert.Equal(SampleCode.Values, north.Family);
        Assert.Equal("North", north.ToString());
    }

    [Fact]
    public void NamesOmitsMissingIdentifier()
    {
        SampleCode created = SampleCode.ValueOf("NoIdentifier");
        Assert.Equal(["NoIdentifier"], created.Names);
    }
}
