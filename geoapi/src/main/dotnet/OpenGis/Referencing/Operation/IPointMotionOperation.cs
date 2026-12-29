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
/// Change of coordinate values within one CRS due to the motion of the point between two coordinate epochs.
/// The motion is typically due to tectonic plate movement or deformation.
/// </summary>
// TODO(SWG): Q2 — SourceEpoch ("sourceCoordinateEpoch") and TargetEpoch ("targetCoordinateEpoch") are mandatory
// in this interface and wait for the .NET temporal types. Adding them will require a change in all implementations.
[Uml("PointMotionOperation", Specification.Iso19111)]
public interface IPointMotionOperation : ISingleOperation
{
    /// <summary>
    /// Gets the CRS from which coordinates are changed.
    /// This attribute is mandatory in all point motion operations.
    /// It shall be the same as the <see cref="TargetCrs">target CRS</see>.
    /// </summary>
    [Uml("sourceCRS", Obligation.Mandatory, Specification.Iso19111)]
    new ICoordinateReferenceSystem SourceCrs { get; }

    /// <inheritdoc/>
    ICoordinateReferenceSystem? ICoordinateOperation.SourceCrs => SourceCrs;

    /// <summary>
    /// Gets the CRS to which coordinates are changed.
    /// This attribute is mandatory in all point motion operations.
    /// It shall be the same as the <see cref="SourceCrs">source CRS</see>.
    /// The default implementation returns the source CRS.
    /// </summary>
    [Uml("targetCRS", Obligation.Mandatory, Specification.Iso19111)]
    new ICoordinateReferenceSystem TargetCrs => SourceCrs;

    /// <inheritdoc/>
    ICoordinateReferenceSystem? ICoordinateOperation.TargetCrs => TargetCrs;

    /// <summary>
    /// Gets the version of this point motion operation.
    /// The version is an identification of the instantiation due to the stochastic nature of the parameters.
    /// This attribute is mandatory in all point motion operations.
    /// </summary>
    [Uml("operationVersion", Obligation.Mandatory, Specification.Iso19111)]
    new string OperationVersion { get; }

    /// <inheritdoc/>
    string? ICoordinateOperation.OperationVersion => OperationVersion;
}
