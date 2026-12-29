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
using OpenGis.Referencing.Crs;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// An ordered sequence of two or more single coordinate operations.
/// </summary>
/// <remarks>
/// <para>
/// The sequence of operations is constrained by the requirement that the source coordinate reference system
/// of step (n+1) must be the same as the target coordinate reference system of step (n).
/// The source coordinate reference system of the first step and the target coordinate reference system of the last step
/// are the source and target coordinate reference system associated with the concatenated operation.
/// Instead of a forward operation, an inverse operation may be used for one or more of the operation steps
/// mentioned above, if the inverse operation is uniquely defined by the forward operation.
/// </para>
/// <para>
/// The concatenated coordinate operation is primarily intended to provide a mechanism that forces application software
/// to use a preferred path to go from source to target coordinate reference system,
/// if a direct transformation between the two is not available.
/// </para>
/// </remarks>
/// <seealso cref="ICoordinateOperationFactory.CreateConcatenatedOperation"/>
[Uml("ConcatenatedOperation", Specification.Iso19111)]
public interface IConcatenatedOperation : ICoordinateOperation
{
    /// <summary>
    /// Gets the sequence of operations that are steps in this concatenated operation.
    /// The sequence can contain <see cref="ISingleOperation"/> or <see cref="IPassThroughOperation"/> instances,
    /// but should not contain other concatenated operations.
    /// The sequence shall contain at least two elements.
    /// </summary>
    [Uml("coordOperation", Obligation.Mandatory, Specification.Iso19111)]
    IReadOnlyList<ICoordinateOperation> Operations { get; }

    /// <summary>
    /// Gets the CRS from which coordinates are changed.
    /// By default, this is the source CRS of the first operation.
    /// </summary>
    [Uml("sourceCRS", Obligation.Conditional, Specification.Iso19111)]
    ICoordinateReferenceSystem? ICoordinateOperation.SourceCrs => Operations[0].SourceCrs;

    /// <summary>
    /// Gets the CRS to which coordinates are changed.
    /// By default, this is the target CRS of the last operation.
    /// </summary>
    [Uml("targetCRS", Obligation.Conditional, Specification.Iso19111)]
    ICoordinateReferenceSystem? ICoordinateOperation.TargetCrs => Operations[^1].TargetCrs;

    /// <summary>
    /// Gets the CRS to be used for interpolations in a grid.
    /// By default, this is the interpolation CRS of the first operation step in which such CRS is defined.
    /// </summary>
    [Uml("interpolationCRS", Obligation.Optional, Specification.Iso19111)]
    ICoordinateReferenceSystem? ICoordinateOperation.InterpolationCrs
    {
        get
        {
            foreach (ICoordinateOperation step in Operations)
            {
                if (step.InterpolationCrs is { } crs)
                {
                    return crs;
                }
            }

            return null;
        }
    }
}
