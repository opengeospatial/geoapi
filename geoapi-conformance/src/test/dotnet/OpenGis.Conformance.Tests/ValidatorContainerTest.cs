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
using OpenGis.Metadata;
using OpenGis.Referencing;
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Datum;
using OpenGis.Util.Measure;
using Xunit;

namespace OpenGis.Conformance.Tests;

/// <summary>Tests <see cref="ValidatorContainer"/> and <see cref="ReferencingValidator"/>.</summary>
public class ValidatorContainerTest
{
    private static readonly ValidatorContainer Validators = new();

    private static void AssertFails(string message, object value) =>
        Assert.Contains(message, Assert.Throws<ConformanceException>(() => Validators.Validate(value)).Message, StringComparison.Ordinal);

    /// <summary>Every supported type is sent to its validator: a valid object is accepted and an invalid one is rejected.</summary>
    [Fact]
    public void ValidateSendsEachTypeToItsValidator()
    {
        Validators.Validate(null);
        Validators.Validate(new Text("a"));
        AssertFails("InternationalString", new Text(null!));
        Validators.Validate(new NameSpace("a"));
        AssertFails("NameSpace", new NameSpace("a") { Name = new LocalName(new NameSpace("b"), "a") });
        Validators.Validate(new ScopedName(NameSpace.Global, "a", "b"));
        AssertFails("GenericName", new ScopedName(NameSpace.Global, "a", "b") { WrongDepth = 1 });
        Validators.Validate(new Identifier("a"));
        AssertFails("Identifier", new Identifier(null!));
        Validators.Validate(new Citation());
        AssertFails("Citation", new Citation { Title = null! });
        Validators.Validate(new Extent());
        AssertFails("Extent", new Extent { VerticalElements = null! });
        Validators.Validate(new BoundingBox(0, 1, 0, 1));
        AssertFails("GeographicBoundingBox", new BoundingBox(0, 1, 1, 0));
        Validators.Validate(new VerticalExtent(0, 1));
        AssertFails("VerticalExtent", new VerticalExtent(1, 0));
        Validators.Validate(new Accuracy());
        AssertFails("Element", new Accuracy { Results = [] });
        Validators.Validate(new Domain());
        AssertFails("have a scope", new Domain { Scope = null! });
        AssertFails("domain of validity", new Domain { DomainOfValidity = null! });
        Validators.Validate(new IdentifiedObject());
        AssertFails("have a name", new IdentifiedObject { Name = null! });
        Validators.Validate(new CartesianCs(AxisDirection.East, AxisDirection.North));
        AssertFails("CartesianCS", new CartesianCs(AxisDirection.East));
        Validators.Validate(new Axis(AxisDirection.East));
        AssertFails("CoordinateSystemAxis", new Axis(AxisDirection.East) { Abbreviation = null! });
        Validators.Validate(new Descriptor("a"));
        AssertFails("ParameterDescriptor", new Descriptor("a") { ValueClass = null! });
        Validators.Validate(new Value(new Descriptor("a"), 1.0));
        AssertFails("ParameterValue", new Value(new Descriptor("a"), "text"));
        Validators.Validate(new Transform(2, 2));
        AssertFails("MathTransform", new Transform(0, 2));
        Validators.Validate(new Formula(new Text("a = b"), null));
        AssertFails("Formula", new Formula(null, null));
        Validators.Validate(new Method());
        AssertFails("OperationMethod", new Method { Formula = null! });
    }

    [Fact]
    public void IdentifiedObjectProperties()
    {
        Validators.Validate(new IdentifiedObject
        {
            Aliases = [new LocalName(NameSpace.Global, "a")],
            Identifiers = new HashSet<IIdentifier> { new Identifier("a") },
            Domains = [new Domain()],
            Remarks = new Text("a"),
        });
        AssertFails("GenericName", new IdentifiedObject { Aliases = [new ScopedName(NameSpace.Global, "a", "b") { WrongDepth = 1 }] });
        AssertFails("have a code", new IdentifiedObject { Identifiers = new HashSet<IIdentifier> { new Identifier(null!) } });
        AssertFails("have a scope", new IdentifiedObject { Domains = [new Domain { Scope = null! }] });
        AssertFails("InternationalString", new IdentifiedObject { Remarks = new Text(null!) });
    }

    private sealed class Meridian : IPrimeMeridian
    {
        public IIdentifier Name { get; } = new Identifier("Greenwich");
        public double GreenwichLongitude => 0;
        public IUnitOfMeasure AngularUnit => Unit.Degree;
    }

    /// <summary>Objects without validator are rejected instead of being silently accepted.</summary>
    [Fact]
    public void UnsupportedTypesAreRejected()
    {
        Assert.Throws<NotSupportedException>(() => Validators.Validate(new object()));
        string message = Assert.Throws<NotSupportedException>(() => Validators.Validate(new Meridian())).Message;
        Assert.Contains(nameof(IPrimeMeridian), message, StringComparison.Ordinal);
    }

    private sealed class CustomValidator(ValidatorContainer container) : MetadataValidator(container)
    {
        public int Count { get; private set; }
        public override void Validate(IIdentifier? value) => Count++;
    }

    /// <summary>An overridden validator is used for nested objects too.</summary>
    [Fact]
    public void ValidatorsCanBeReplaced()
    {
        var container = new ValidatorContainer();
        var custom = new CustomValidator(container);
        container.Metadata = custom;
        container.Validate(new IdentifiedObject());
        Assert.Equal(1, custom.Count);
        Assert.Throws<ArgumentNullException>(() => container.Metadata = null!);
    }

    [Fact]
    public void MissingValuesAreWarningsWhenNotRequired()
    {
        var warnings = new List<string>();
        var container = new ValidatorContainer { RequireMandatoryAttributes = false, Warning = warnings.Add };
        container.Validate(new IdentifiedObject { Name = null!, Domains = [new Domain { Scope = null! }] });
        container.Validate(new Text(null!));
        Assert.Equal(4, warnings.Count);
    }
}
