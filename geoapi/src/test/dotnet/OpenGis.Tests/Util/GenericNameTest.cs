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
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests.Util;

/// <summary>
/// Tests the default members of the name interfaces and their [Uml] traceability.
/// </summary>
public sealed class GenericNameTest
{
    private sealed class GlobalNameSpace : INameSpace
    {
        public static readonly GlobalNameSpace Instance = new();
        public bool IsGlobal => true;
        public IGenericName Name => throw new NotSupportedException();
    }

    /// <summary>Minimal local name relying on all default members of <see cref="ILocalName"/>.</summary>
    private sealed class LocalName(string text) : ILocalName
    {
        public INameSpace Scope => GlobalNameSpace.Instance;
        public IGenericName ToFullyQualifiedName() => this;
        public IScopedName Push(IGenericName scope) => throw new NotSupportedException();
        public IInternationalString ToInternationalString() => throw new NotSupportedException();
        public int CompareTo(IGenericName? other) => string.CompareOrdinal(ToString(), other?.ToString());
        public override string ToString() => text;
    }

    /// <summary>Minimal two-level scoped name: head and tip are local names.</summary>
    private sealed class ScopedName(ILocalName head, ILocalName tip) : IScopedName
    {
        public INameSpace Scope => GlobalNameSpace.Instance;
        public int Depth => 2;
        public IReadOnlyList<ILocalName> ParsedNames => [head, tip];
        public ILocalName Head => head;
        public ILocalName Tip => tip;
        public IGenericName Tail => tip;
        public IGenericName Path => head;
        public IGenericName ToFullyQualifiedName() => this;
        public IScopedName Push(IGenericName scope) => throw new NotSupportedException();
        public IInternationalString ToInternationalString() => throw new NotSupportedException();
        public int CompareTo(IGenericName? other) => string.CompareOrdinal(ToString(), other?.ToString());
        public override string ToString() => head + ":" + tip;
    }

    private sealed class TypeName(string text) : ITypeName
    {
        public INameSpace Scope => GlobalNameSpace.Instance;
        public IGenericName ToFullyQualifiedName() => this;
        public IScopedName Push(IGenericName scope) => throw new NotSupportedException();
        public IInternationalString ToInternationalString() => throw new NotSupportedException();
        public int CompareTo(IGenericName? other) => string.CompareOrdinal(ToString(), other?.ToString());
        public override string ToString() => text;
    }

    private sealed class InternationalString(string text) : IInternationalString
    {
        public string ToString(CultureInfo culture) => text;
        public int CompareTo(IInternationalString? other) => string.CompareOrdinal(text, other?.ToString(CultureInfo.InvariantCulture));
        public override string ToString() => text;
    }

    [Fact]
    public void LocalNameDefaultMembers()
    {
        IGenericName name = new LocalName("4326");
        Assert.Equal(1, name.Depth);
        Assert.Same(name, Assert.Single(name.ParsedNames));
        Assert.Same(name, name.Head);
        Assert.Same(name, name.Tip);
        Assert.Equal("4326", name.ToString());
    }

    [Fact]
    public void ScopedNameHeadBridgesToGenericName()
    {
        var head = new LocalName("EPSG");
        var tip = new LocalName("4326");
        IScopedName scoped = new ScopedName(head, tip);
        IGenericName generic = scoped;
        Assert.Same(head, scoped.Head);
        Assert.Same(head, generic.Head);
        Assert.Same(tip, generic.Tip);
        Assert.Equal("EPSG:4326", generic.ToString());
    }

    [Fact]
    public void TypeNameHasNoSystemTypeByDefault()
    {
        ITypeName name = new TypeName("Integer");
        Assert.Null(name.ToSystemType());
    }

    /// <summary>
    /// The <c>ToString()</c> members redeclared in the interfaces are implemented by the usual <c>object</c> override.
    /// CA1304 is suppressed because calling the culture-less <c>IInternationalString.ToString()</c> is the purpose of this test.
    /// </summary>
    [Fact]
#pragma warning disable CA1304
    public void ToStringIsImplementedByObjectOverride()
    {
        ILocalName local = new LocalName("aName");
        IInternationalString text = new InternationalString("free text");
        Assert.Equal("aName", local.ToString());
        Assert.Equal("free text", text.ToString());
        Assert.Equal("free text", text.ToString(CultureInfo.InvariantCulture));
    }
#pragma warning restore CA1304

    [Theory]
    [InlineData(typeof(INameSpace), "NameSpace", Specification.Iso19103)]
    [InlineData(typeof(IGenericName), "GenericName", Specification.Iso19103)]
    [InlineData(typeof(ILocalName), "LocalName", Specification.Iso19103)]
    [InlineData(typeof(IScopedName), "ScopedName", Specification.Iso19103)]
    [InlineData(typeof(IMemberName), "MemberName", Specification.Iso19103)]
    [InlineData(typeof(ITypeName), "TypeName", Specification.Iso19103)]
    [InlineData(typeof(IInternationalString), "PT_FreeText", Specification.Iso19115)]
    public void TypesCarryUmlIdentifier(Type type, string identifier, Specification specification)
    {
        UmlAttribute uml = type.GetCustomAttribute<UmlAttribute>()!;
        Assert.Equal(identifier, uml.Identifier);
        Assert.Equal(specification, uml.Specification);
    }

    [Fact]
    public void GenericNameIsAbstract()
    {
        Assert.Equal(Stereotype.Abstract, typeof(IGenericName).GetCustomAttribute<ClassifierAttribute>()!.Value);
    }

    /// <summary>
    /// UML identifiers copied from the Java <c>@UML</c> annotations of <c>org.opengis.util</c>.
    /// </summary>
    [Theory]
    [InlineData(typeof(INameSpace), "IsGlobal", "isGlobal")]
    [InlineData(typeof(INameSpace), "Name", "name")]
    [InlineData(typeof(IGenericName), "Scope", "scope")]
    [InlineData(typeof(IGenericName), "Depth", "depth")]
    [InlineData(typeof(IGenericName), "ParsedNames", "parsedName")]
    [InlineData(typeof(IGenericName), "Head", "ScopedName.head")]
    [InlineData(typeof(IGenericName), "Push", "push")]
    [InlineData(typeof(ILocalName), "ToString", "aName")]
    [InlineData(typeof(IScopedName), "Head", "head")]
    [InlineData(typeof(IScopedName), "Tail", "tail")]
    [InlineData(typeof(IScopedName), "ToString", "scopedName")]
    [InlineData(typeof(IMemberName), "AttributeType", "attributeType")]
    [InlineData(typeof(IMemberName), "ToString", "aName")]
    [InlineData(typeof(ITypeName), "ToString", "aName")]
    public void MembersCarryUmlIdentifier(Type type, string member, string identifier)
    {
        MemberInfo info = type.GetMember(member, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Single(m => m is PropertyInfo || (m is MethodInfo method && !method.IsSpecialName));
        UmlAttribute uml = info.GetCustomAttribute<UmlAttribute>()!;
        Assert.Equal(identifier, uml.Identifier);
        Assert.Equal(Obligation.Mandatory, uml.Obligation);
        Assert.Equal(Specification.Iso19103, uml.Specification);
    }

    /// <summary>
    /// Members without [Uml] are GeoAPI extensions (departures from ISO 19103).
    /// </summary>
    [Theory]
    [InlineData(typeof(IGenericName), "Tip")]
    [InlineData(typeof(IGenericName), "ToFullyQualifiedName")]
    [InlineData(typeof(IGenericName), "ToInternationalString")]
    [InlineData(typeof(IScopedName), "Path")]
    [InlineData(typeof(ITypeName), "ToSystemType")]
    public void ExtensionsHaveNoUmlIdentifier(Type type, string member)
    {
        MemberInfo info = type.GetMember(member, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Single();
        Assert.Null(info.GetCustomAttribute<UmlAttribute>());
    }

    /// <summary>
    /// Java puts <c>@UML</c> on the <c>LocalName</c> overrides of <c>depth()</c> and <c>getParsedNames()</c>.
    /// In C# those are explicit default implementations, which keep the attribute.
    /// </summary>
    [Theory]
    [InlineData("OpenGis.Util.IGenericName.Depth", "depth")]
    [InlineData("OpenGis.Util.IGenericName.ParsedNames", "parsedName")]
    public void LocalNameDefaultsCarryUmlIdentifier(string member, string identifier)
    {
        PropertyInfo info = typeof(ILocalName).GetProperty(member, BindingFlags.NonPublic | BindingFlags.Instance)!;
        Assert.Equal(identifier, info.GetCustomAttribute<UmlAttribute>()!.Identifier);
    }
}
