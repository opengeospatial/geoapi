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
using OpenGis.Referencing.Crs;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// Operation in which parameters are empirically derived from a series of points in both CRS.
/// </summary>
/// <remarks>
/// This computational process is usually "over-determined", allowing derivation of error (or accuracy) estimates for the
/// transformation. Also, the stochastic nature of the parameters may result in multiple (different) versions of the same
/// coordinate transformation. Because of this, several transformations may exist for a given pair of coordinate
/// reference systems, differing in their transformation method, parameter values and accuracy characteristics.
/// </remarks>
/// <seealso cref="IConversion"/>
// TODO(SWG): Q2 — the epochs inherited from ICoordinateOperation will be forbidden in this interface.
[Uml("Transformation", Specification.Iso19111)]
public interface ITransformation : ISingleOperation
{
    /// <summary>
    /// Gets the CRS from which coordinates are changed.
    /// This attribute is mandatory in all transformations.
    /// </summary>
    [Uml("sourceCRS", Obligation.Mandatory, Specification.Iso19111)]
    new ICoordinateReferenceSystem SourceCrs { get; }

    /// <inheritdoc/>
    ICoordinateReferenceSystem? ICoordinateOperation.SourceCrs => SourceCrs;

    /// <summary>
    /// Gets the CRS to which coordinates are changed.
    /// This attribute is mandatory in all transformations.
    /// </summary>
    [Uml("targetCRS", Obligation.Mandatory, Specification.Iso19111)]
    new ICoordinateReferenceSystem TargetCrs { get; }

    /// <inheritdoc/>
    ICoordinateReferenceSystem? ICoordinateOperation.TargetCrs => TargetCrs;

    /// <summary>
    /// Gets the version of this coordinate transformation.
    /// The version is an identification of the instantiation due to the stochastic nature of the parameters.
    /// This attribute is mandatory in all transformations.
    /// </summary>
    [Uml("operationVersion", Obligation.Mandatory, Specification.Iso19111)]
    new string OperationVersion { get; }

    /// <inheritdoc/>
    string? ICoordinateOperation.OperationVersion => OperationVersion;
}
