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
using System.Linq;
using System.Reflection;
using OpenGis.Annotation;
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Referencing;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests.Referencing;

/// <summary>
/// Tests the base referencing interfaces: default members, property keys, [Uml] traceability and exception.
/// </summary>
public sealed class ReferencingTest
{
    // Each class implements only the members without default implementation.
    private sealed class SimpleReferenceSystem : IReferenceSystem
    {
        public IIdentifier Name => throw new NotSupportedException();
    }

    private sealed class SimpleAuthorityFactory : IAuthorityFactory
    {
        public ICitation Vendor => throw new NotSupportedException();
        public ICitation Authority => throw new NotSupportedException();
        public IReadOnlySet<string> GetAuthorityCodes(Type type) => new HashSet<string>();
    }

    [Fact]
    public void OptionalMembersAreNullOrEmptyByDefault()
    {
        IIdentifiedObject instance = new SimpleReferenceSystem();
        Assert.Empty(instance.Aliases);
        Assert.Empty(instance.Identifiers);
        Assert.Empty(instance.Domains);
        Assert.Null(instance.Remarks);
        Assert.Null(((IReferenceSystem)instance).ReferenceSystemType);

        IAuthorityFactory factory = new SimpleAuthorityFactory();
        Assert.Null(factory.GetDescriptionText(typeof(IReferenceSystem), "4326"));
    }

    [Fact]
    public void WktIsNotSupportedByDefault()
    {
        IIdentifiedObject instance = new SimpleReferenceSystem();
        Assert.Throws<NotSupportedException>(instance.ToWkt);
    }

    /// <summary>Keys must have the same values as in Java.</summary>
    [Fact]
    public void PropertyKeys()
    {
        Assert.Equal(
            ["name", "alias", "identifiers", "domains", "remarks", "scope", "domainOfValidity"],
            new[]
            {
                IIdentifiedObject.NameKey, IIdentifiedObject.AliasKey, IIdentifiedObject.IdentifiersKey,
                IIdentifiedObject.DomainsKey, IIdentifiedObject.RemarksKey,
                IObjectDomain.ScopeKey, IObjectDomain.DomainOfValidityKey,
            });
    }

    /// <summary>Type identifiers and stereotypes copied from the Java annotations.</summary>
    [Theory]
    [InlineData(typeof(IIdentifiedObject), "IdentifiedObject", Specification.Iso19111, Stereotype.Abstract)]
    [InlineData(typeof(IObjectDomain), "ObjectDomain", Specification.Iso19111, null)]
    [InlineData(typeof(IReferenceSystem), "MD_ReferenceSystem", Specification.Iso19115, null)]
    [InlineData(typeof(IAuthorityFactory), "CS_CoordinateSystemAuthorityFactory", Specification.Ogc01009, null)]
    public void TypesCarryUmlIdentifier(Type type, string identifier, Specification specification, Stereotype? stereotype)
    {
        UmlAttribute uml = type.GetCustomAttribute<UmlAttribute>()!;
        Assert.Equal(identifier, uml.Identifier);
        Assert.Equal(specification, uml.Specification);
        Assert.Equal(stereotype, type.GetCustomAttribute<ClassifierAttribute>()?.Value);
    }

    /// <summary>
    /// All properties and methods of each type, with the identifiers and obligations of the Java <c>@UML</c>
    /// annotations (M for mandatory, O for optional), or "none" for GeoAPI extensions.
    /// </summary>
    [Theory]
    [InlineData(typeof(IIdentifiedObject),
        "Aliases=alias:O, Domains=ObjectUsage.domain:O, Identifiers=identifier:O, Name=name:M, Remarks=remarks:O, ToWkt=none")]
    [InlineData(typeof(IObjectDomain), "DomainOfValidity=domainOfValidity:M, Scope=scope:M")]
    [InlineData(typeof(IAuthorityFactory),
        "Authority=getAuthority:M, GetAuthorityCodes=none, GetDescriptionText=descriptionText:O")]
    public void MembersCarryUmlIdentifier(Type type, string expected)
    {
        Specification specification = type.GetCustomAttribute<UmlAttribute>()!.Specification;
        IEnumerable<string> actual = type.GetMembers()
            .Where(m => m is PropertyInfo || (m is MethodInfo method && !method.IsSpecialName))
            .OrderBy(m => m.Name, StringComparer.Ordinal)
            .Select(m =>
            {
                UmlAttribute? uml = m.GetCustomAttribute<UmlAttribute>();
                if (uml is null)
                {
                    return m.Name + "=none";
                }
                Assert.Equal(specification, uml.Specification);
                return $"{m.Name}={uml.Identifier}:{uml.Obligation.ToString()[0]}";
            });
        Assert.Equal(expected, string.Join(", ", actual));
    }

    [Theory]
    [InlineData("EPSG", "4326", "EPSG:4326")]
    [InlineData(null, "4326", "4326")]
    [InlineData("EPSG", null, "EPSG")]
    [InlineData(null, null, null)]
    public void ExceptionInfersIdentifier(string? authority, string? code, string? identifier)
    {
        var e = new NoSuchAuthorityCodeException("not found", authority, code);
        Assert.IsAssignableFrom<NoSuchIdentifierException>(e);
        Assert.Equal("not found", e.Message);
        Assert.Equal(authority, e.Authority);
        Assert.Equal(code, e.AuthorityCode);
        Assert.Equal(identifier, e.IdentifierCode);
    }

    [Fact]
    public void ExceptionKeepsExplicitIdentifierAndCause()
    {
        var cause = new IOException("disk");
        var e = new NoSuchAuthorityCodeException("not found", "EPSG", "4326", "urn:ogc:def:crs:EPSG::4326", cause);
        Assert.Equal("EPSG", e.Authority);
        Assert.Equal("4326", e.AuthorityCode);
        Assert.Equal("urn:ogc:def:crs:EPSG::4326", e.IdentifierCode);
        Assert.Same(cause, e.InnerException);
    }
}
