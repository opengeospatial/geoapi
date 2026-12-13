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

    static SampleCode() { }
    private SampleCode(string name, string? identifier = null) : base(name, identifier) { }

    public static IReadOnlyList<SampleCode> Values => GetValues();
    public static SampleCode ValueOf(string name) => ValueOf(name, static n => new SampleCode(n));

    /// <summary>Calls the constructor directly, to test duplicate detection.</summary>
    public static SampleCode CreateDirectly(string name) => new(name);
}

/// <summary>
/// A code list touched only by <see cref="CodeListTest.ValueOfAsFirstAccessReturnsPredefinedValue"/>,
/// so <c>ValueOf</c> is its very first access.
/// </summary>
public sealed class ColdStartCode : CodeList<ColdStartCode>
{
    public static readonly ColdStartCode Alpha = new(nameof(Alpha), "alpha");
    public static readonly ColdStartCode Beta = new(nameof(Beta), "beta");

    static ColdStartCode() { }
    private ColdStartCode(string name, string? identifier = null) : base(name, identifier) { }

    public static IReadOnlyList<ColdStartCode> Values => GetValues();
    public static ColdStartCode ValueOf(string name) => ValueOf(name, static n => new ColdStartCode(n));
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
    public void ConstructorRejectsDuplicateName()
    {
        Assert.Throws<ArgumentException>(() => SampleCode.CreateDirectly("north_east"));
    }

    [Fact]
    public void ConcurrentValueOfCreatesASingleValue()
    {
        var results = new SampleCode[64];
        Parallel.For(0, results.Length, i => results[i] = SampleCode.ValueOf("ConcurrentDirection"));
        Assert.Single(results.Distinct());
        Assert.Single(SampleCode.Values, v => v.Name == "ConcurrentDirection");
    }

    [Fact]
    public void ValueOfAsFirstAccessReturnsPredefinedValue()
    {
        ColdStartCode beta = ColdStartCode.ValueOf("beta");
        Assert.Same(ColdStartCode.Beta, beta);
        Assert.Equal(2, ColdStartCode.Values.Count);
    }

    [Fact]
    public void ImplementsControlledVocabulary()
    {
        IControlledVocabulary north = SampleCode.North;
        Assert.Equal("North", north.Name);
        Assert.Equal("north", north.Identifier);
        Assert.Equal(["North", "north"], north.Names);
        Assert.Equal(0, north.Ordinal);
        Assert.Equal(SampleCode.Values, north.Family);
        Assert.Equal(SampleCode.Values, SampleCode.North.Family);
        Assert.Equal("North", north.ToString());
    }

    [Fact]
    public void NamesOmitsMissingIdentifier()
    {
        IControlledVocabulary created = SampleCode.ValueOf("NoIdentifier");
        Assert.Equal(["NoIdentifier"], created.Names);
    }

    /// <summary>
    /// Every code list must declare a static constructor (no <c>beforefieldinit</c>), otherwise
    /// <c>Values</c> or <c>ValueOf</c> could run before the predefined values are created.
    /// Checks the library and this test assembly.
    /// </summary>
    [Fact]
    public void EveryCodeListDeclaresStaticConstructor()
    {
        Type[] codeLists = [.. new[] { typeof(CodeList<>).Assembly, typeof(SampleCode).Assembly }
            .SelectMany(a => a.GetTypes())
            .Where(t => !t.IsAbstract && IsCodeList(t))];
        Assert.NotEmpty(codeLists);
        foreach (Type type in codeLists)
        {
            Assert.False(type.Attributes.HasFlag(TypeAttributes.BeforeFieldInit), $"{type.Name} needs a static constructor.");
        }
    }

    private static bool IsCodeList(Type type)
    {
        for (Type? t = type.BaseType; t is not null; t = t.BaseType)
        {
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(CodeList<>))
            {
                return true;
            }
        }
        return false;
    }
}
