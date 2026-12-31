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
using OpenGis.Util;
using Xunit;

namespace OpenGis.Conformance.Tests;

/// <summary>Tests <see cref="NameValidator"/>.</summary>
public class NameValidatorTest
{
    private static readonly NameValidator Validator = new ValidatorContainer().Naming;

    private static void AssertFails(string message, Action validation) =>
        Assert.Contains(message, Assert.Throws<ConformanceException>(validation).Message, StringComparison.Ordinal);

    [Theory]
    [InlineData("English")]
    [InlineData("Français")]
    [InlineData("日本語")]
    [InlineData("Valid pair: \U0001F30D")]
    public void ValidInternationalString(string text) => Validator.Validate(new Text(text));

    [Fact]
    public void InvalidInternationalString()
    {
        AssertFails("not return null", () => Validator.Validate(new Text(null!)));
        AssertFails("surrogates", () => Validator.Validate(new Text("a" + '\uD83C')));
        AssertFails("surrogates", () => Validator.Validate(new Text('\uD83C' + "a")));
        AssertFails("surrogates", () => Validator.Validate(new Text('\uDF0D' + "a")));
        AssertFails("return 0", () => Validator.Validate(new Text("a") { SelfComparison = 1 }));
    }

    [Fact]
    public void ValidNames()
    {
        var epsg = new NameSpace("urn", "ogc");
        Validator.Dispatch(new LocalName(NameSpace.Global, "a"));
        Validator.Dispatch(new LocalName(epsg, "a"));
        Validator.Dispatch(new ScopedName(NameSpace.Global, "a", "b"));
        Validator.Dispatch(new ScopedName(epsg, "a", "b", "c"));
        Validator.Validate(epsg);
        Validator.Validate(NameSpace.Global);
    }

    [Fact]
    public void InvalidNameSpace()
    {
        var scope = new NameSpace("urn");
        AssertFails("shall be global", () => Validator.Validate(new NameSpace("a") { Name = new LocalName(scope, "a") }));
        // The namespace of a name is validated too.
        AssertFails("shall be global", () => Validator.Dispatch(
            new LocalName(new NameSpace("a") { Name = new LocalName(scope, "a") }, "b")));
    }

    [Fact]
    public void InvalidScopedName()
    {
        NameSpace g = NameSpace.Global;
        AssertFails("depth shall be", () => Validator.Dispatch(new ScopedName(g, "a", "b") { WrongDepth = 3 }));
        AssertFails("tail shall have all", () => Validator.Dispatch(new ScopedName(g, "a", "b", "c") { Tail = new LocalName(g, "c") }));
        AssertFails("path shall have all", () => Validator.Dispatch(new ScopedName(g, "a", "b", "c") { Path = new LocalName(g, "a") }));
    }

    [Fact]
    public void NullIsIgnored()
    {
        Validator.Validate((IInternationalString?)null);
        Validator.Validate((INameSpace?)null);
        Validator.Dispatch(null);
    }
}
