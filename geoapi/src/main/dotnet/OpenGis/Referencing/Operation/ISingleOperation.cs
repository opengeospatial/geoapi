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
using OpenGis.Parameter;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// A parameterized mathematical operation on coordinates that changes coordinates to another CRS.
/// This coordinate operation thus uses an operation method, usually with associated parameter values.
/// This is a single (not <see cref="IConcatenatedOperation">concatenated</see>) coordinate operation.
/// </summary>
[Classifier(Stereotype.Abstract)]
[Uml("SingleOperation", Specification.Iso19111)]
public interface ISingleOperation : ICoordinateOperation
{
    /// <summary>
    /// Gets the algorithm or procedure used by this single operation.
    /// </summary>
    [Uml("method", Obligation.Mandatory, Specification.Iso19111)]
    IOperationMethod Method { get; }

    /// <summary>
    /// Gets the parameter values used by this single operation.
    /// If the operation has no parameter, then this property shall be an empty group (never <see langword="null"/>).
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (ease of use):</b> the sequence of <see cref="IGeneralParameterValue"/> is replaced
    /// by an <see cref="IParameterValueGroup"/> because it provides methods for fetching parameters by their names.
    /// </remarks>
    /// <seealso cref="IOperationMethod.Parameters"/>
    [Uml("parameterValue", Obligation.Optional, Specification.Iso19111)]
    IParameterValueGroup ParameterValues { get; }
}
