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
using OpenGis.Annotation;
using OpenGis.Metadata.Citation;
using OpenGis.Util;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// Specification of the coordinate operation method formula.
/// A formula may be <see cref="Formula">given textually</see>,
/// or may be a <see cref="Citation">reference to a publication</see>.
/// If the operation method is not analytic, then this object actually gives the procedure
/// rather than an analytic formula.
/// </summary>
/// <remarks>
/// Formulas are given by <see cref="IOperationMethod.Formula"/>. They are for human reading; the object that actually
/// does the work of applying the formula or procedure to coordinate values is <see cref="IMathTransform"/>.
/// </remarks>
[Classifier(Stereotype.Union)]
[Uml("Formula", Specification.Iso19111)]
public interface IFormula
{
    /// <summary>
    /// Gets the formula(s) or procedure used by the operation method, or <see langword="null"/> if none.
    /// At least one of <see cref="Formula"/> and <see cref="Citation"/> shall be supplied.
    /// </summary>
    [Uml("formula", Obligation.Conditional, Specification.Iso19111)]
    IInternationalString? Formula { get; }

    /// <summary>
    /// Gets a reference to a publication giving the formula(s) or procedure used by the operation method,
    /// or <see langword="null"/> if none.
    /// At least one of <see cref="Formula"/> and <see cref="Citation"/> shall be supplied.
    /// </summary>
    [Uml("formulaCitation", Obligation.Conditional, Specification.Iso19111)]
    ICitation? Citation { get; }
}
