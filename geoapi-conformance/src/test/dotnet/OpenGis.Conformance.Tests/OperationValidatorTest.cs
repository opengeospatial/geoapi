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
using Xunit;

namespace OpenGis.Conformance.Tests;

/// <summary>Tests <see cref="OperationValidator"/>.</summary>
public class OperationValidatorTest
{
    private static readonly OperationValidator Validator = new ValidatorContainer().CoordinateOperation;

    private static void AssertFails(string message, Action validation) =>
        Assert.Contains(message, Assert.Throws<ConformanceException>(validation).Message, StringComparison.Ordinal);

    [Fact]
    public void MathTransforms()
    {
        Validator.Validate(new Transform(3, 2));
        Validator.Validate(new Transform(3, 3) { IsIdentity = true });
        Validator.Validate(new Transform1D(1, 1));
        Validator.Validate(new Transform2D(2, 2));
        AssertFails("source dimensions", () => Validator.Validate(new Transform(0, 2)));
        AssertFails("target dimensions", () => Validator.Validate(new Transform(2, 0)));
        AssertFails("identity", () => Validator.Validate(new Transform(3, 2) { IsIdentity = true }));
        AssertFails("MathTransform1D", () => Validator.Validate(new Transform1D(1, 2)));
        AssertFails("MathTransform2D", () => Validator.Validate(new Transform2D(3, 2)));
    }

    [Fact]
    public void Formulas()
    {
        Validator.Validate(new Formula(new Text("a = b"), null));
        Validator.Validate(new Formula(null, new Citation()));
        AssertFails("text or a citation", () => Validator.Validate(new Formula(null, null)));
        AssertFails("have a title", () => Validator.Validate(new Formula(null, new Citation { Title = null! })));
    }

    [Fact]
    public void OperationMethods()
    {
        Validator.Validate(new Method());
        Validator.Validate(new Method { Parameters = new DescriptorGroup("Method", new Descriptor("a")) });
        AssertFails("have a name", () => Validator.Validate(new Method { Name = null! }));
        AssertFails("have a formula", () => Validator.Validate(new Method { Formula = null! }));
        AssertFails("group of parameters", () => Validator.Validate(new Method { Parameters = null! }));
        AssertFails("value class", () => Validator.Validate(
            new Method { Parameters = new DescriptorGroup("Method", new Descriptor("a") { ValueClass = null! }) }));
    }
}
