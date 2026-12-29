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
using OpenGis.Metadata.Quality;
using OpenGis.Referencing.Crs;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// An operation specifying a subset of a coordinate tuple subjected to a specific coordinate operation.
/// Coordinates in the coordinate tuple other than the subset remain unchanged.
/// </summary>
/// <remarks>
/// For example, it may be required to transform only the horizontal or only the vertical component of a compound
/// three-dimensional coordinate reference system (CRS). This operation takes the form of referencing another coordinate
/// operation and specifying a sequence of numbers defining the positions in the coordinate tuple of the coordinates
/// affected by that operation. The order of the coordinates in a coordinate tuple shall agree with the order
/// of the coordinate system axes as defined for the associated coordinate system.
/// </remarks>
[Uml("PassThroughOperation", Specification.Iso19111)]
public interface IPassThroughOperation : ICoordinateOperation
{
    /// <summary>
    /// Gets the operation to apply on the subset of a coordinate tuple.
    /// </summary>
    [Uml("coordOperation", Obligation.Mandatory, Specification.Iso19111)]
    ICoordinateOperation Operation { get; }

    /// <summary>
    /// Gets the zero-based positions in a source coordinate tuple of the coordinates affected
    /// by this pass-through operation.
    /// This is an ordered sequence: coordinates will be given to the <see cref="Operation">operation</see>
    /// in the same order as the indices in this list.
    /// </summary>
    [Uml("modifiedCoordinate", Obligation.Mandatory, Specification.Iso19111)]
    IReadOnlyList<int> ModifiedCoordinates { get; }

    /// <summary>
    /// Gets the CRS to be used for interpolations in a grid.
    /// By default, this is the interpolation CRS of the <see cref="Operation">operation</see>.
    /// </summary>
    [Uml("interpolationCRS", Obligation.Optional, Specification.Iso19111)]
    ICoordinateReferenceSystem? ICoordinateOperation.InterpolationCrs => Operation.InterpolationCrs;

    /// <summary>
    /// Gets the usages of this operation.
    /// By default, they are the domains of the <see cref="Operation">operation</see>.
    /// </summary>
    [Uml("ObjectUsage.domain", Obligation.Optional, Specification.Iso19111)]
    IReadOnlyCollection<IObjectDomain> IIdentifiedObject.Domains => Operation.Domains;

    /// <summary>
    /// Gets estimate(s) of the impact of this operation on point accuracy.
    /// By default, this is the accuracy of the <see cref="Operation">operation</see>.
    /// </summary>
    [Uml("coordinateOperationAccuracy", Obligation.Optional, Specification.Iso19111)]
    IReadOnlyCollection<IPositionalAccuracy> ICoordinateOperation.CoordinateOperationAccuracy =>
        Operation.CoordinateOperationAccuracy;
}
