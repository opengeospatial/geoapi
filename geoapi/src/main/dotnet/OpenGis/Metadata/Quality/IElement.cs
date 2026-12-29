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
using System.Collections.Generic;
using OpenGis.Annotation;
using OpenGis.Util;

namespace OpenGis.Metadata.Quality;

/// <summary>
/// Aspect of quantitative quality information.
/// A data quality element is a component describing a certain aspect of the quality of geographic data.
/// </summary>
/// <remarks>
/// ISO 19157 describes the evaluation of a data quality element by a measure (the type of evaluation),
/// an evaluation method (the procedure used to evaluate the measure) and results (the output of the evaluation).
/// The measure and the evaluation method are not yet available in this interface.
/// They will be added with default implementations.
/// </remarks>
[Classifier(Stereotype.Abstract)]
[Uml("DQ_Element", Specification.Iso19157)]
public interface IElement
{
    /// <summary>
    /// Gets the clause in the standalone quality report where this data quality element is described,
    /// or <see langword="null"/> if none.
    /// May apply to any related data quality element (original results in case of derivation or aggregation).
    /// </summary>
    [Uml("standaloneQualityReportDetails", Obligation.Optional, Specification.Iso19157)]
    IInternationalString? StandaloneQualityReportDetails => null;

    /// <summary>
    /// Gets the value (or set of values) obtained from applying a data quality measure.
    /// May be an outcome of evaluating the obtained value (or set of values)
    /// against a specified acceptable conformance quality level.
    /// </summary>
    [Uml("result", Obligation.Mandatory, Specification.Iso19157)]
    IReadOnlyCollection<IResult> Results { get; }

    /// <summary>
    /// Gets the original elements in case of aggregation or derivation, or an empty collection if none.
    /// </summary>
    [Uml("derivedElement", Obligation.Optional, Specification.Iso19157)]
    IReadOnlyCollection<IElement> DerivedElements => [];
}
