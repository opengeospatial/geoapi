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
using OpenGis.Referencing.Operation;

namespace OpenGis.Conformance;

/// <summary>
/// Validates math transforms, operation methods and formulas.
/// Coordinate operations are not supported yet.
/// </summary>
// TODO(SWG): Q2, Q7 — coordinate operations wait for the types of dates and epochs, and for the CRS validator.
public class OperationValidator : ReferencingValidator
{
    /// <summary>
    /// Creates a new validator.
    /// </summary>
    /// <param name="container">The validators to use for validating other kinds of objects.</param>
    public OperationValidator(ValidatorContainer container)
        : base(container)
    {
    }

    /// <summary>
    /// Validates the number of dimensions of a transform. This method does not transform coordinates.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IMathTransform? value)
    {
        if (value is null)
        {
            return;
        }
        int source = value.SourceDimensions;
        int target = value.TargetDimensions;
        Require(source > 0, "MathTransform: the number of source dimensions shall be greater than zero.");
        Require(target > 0, "MathTransform: the number of target dimensions shall be greater than zero.");
        Require(value is not IMathTransform1D || (source == 1 && target == 1),
            "MathTransform1D: the number of source and target dimensions shall be 1.");
        Require(value is not IMathTransform2D || (source == 2 && target == 2),
            "MathTransform2D: the number of source and target dimensions shall be 2.");
        Require(!value.IsIdentity || source == target,
            "MathTransform: an identity transform shall have the same number of source and target dimensions.");
    }

    /// <summary>
    /// Validates an operation method, its formula and its parameters.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IOperationMethod? value)
    {
        if (value is null)
        {
            return;
        }
        ValidateIdentifiedObject(value);
        Mandatory(value.Formula, "OperationMethod: shall have a formula.");
        Validate(value.Formula);
        Mandatory(value.Parameters, "OperationMethod: shall have a group of parameters, which can be empty.");
        Container.Parameter.Validate(value.Parameters);
    }

    /// <summary>
    /// Validates a formula, which must have a text or a citation.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IFormula? value)
    {
        if (value is null)
        {
            return;
        }
        Mandatory((object?)value.Formula ?? value.Citation, "Formula: shall have a text or a citation.");
        Container.Naming.Validate(value.Formula);
        Container.Metadata.Validate(value.Citation);
    }
}
