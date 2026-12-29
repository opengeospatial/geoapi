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
using OpenGis.Coordinate;
using OpenGis.Metadata.Quality;
using OpenGis.Referencing.Crs;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// A mathematical operation on coordinates that transforms or converts coordinates to another CRS or epoch.
/// </summary>
/// <remarks>
/// <para>
/// The <see cref="SourceCrs">source CRS</see> and <see cref="TargetCrs">target CRS</see> properties indicate the CRS
/// from which coordinates are changed and the CRS to which coordinates are changed respectively.
/// They are mandatory for all subtypes of coordinate operation except <see cref="IConversion"/>,
/// but GeoAPI recommends to provide a value even in the latter case.
/// </para>
/// <para>
/// Many but not all coordinate operations (from CRS <em>A</em> to CRS <em>B</em>) also uniquely define the inverse
/// operation (from CRS <em>B</em> to CRS <em>A</em>). In some cases, the operation method algorithm for the inverse
/// operation is the same as for the forward algorithm, but the signs of some operation parameter values must be
/// reversed. In other cases, different algorithms are required for the forward and inverse operations, but the same
/// operation parameter values are used. If (some) entirely different parameter values are needed,
/// a different coordinate operation shall be defined.
/// </para>
/// </remarks>
/// <seealso cref="IRegisterOperations.FindCoordinateOperation"/>
/// <seealso cref="IRegisterOperations.FindCoordinateOperations"/>
/// <seealso cref="ICoordinateOperationAuthorityFactory.CreateFromCoordinateReferenceSystemCodes"/>
// TODO(SWG): Q2 — SourceEpoch ("sourceCoordinateEpoch", conditional) and TargetEpoch ("targetCoordinateEpoch",
// conditional) wait for the .NET temporal types. They will have default implementations, except
// in IPointMotionOperation where they are mandatory.
[Classifier(Stereotype.Abstract)]
[Uml("CoordinateOperation", Specification.Iso19111)]
public interface ICoordinateOperation : IIdentifiedObject
{
    /// <summary>
    /// Key for the <c>"operationVersion"</c> property.
    /// It sets the value to be returned by <see cref="OperationVersion"/>.
    /// </summary>
    const string OperationVersionKey = "operationVersion";

    /// <summary>
    /// Key for the <c>"coordinateOperationAccuracy"</c> property.
    /// It sets the value to be returned by <see cref="CoordinateOperationAccuracy"/>.
    /// </summary>
    const string CoordinateOperationAccuracyKey = "coordinateOperationAccuracy";

    /// <summary>
    /// Gets the CRS from which coordinates are changed. May be <see langword="null"/> for
    /// <see cref="ICoordinateOperationFactory.CreateDefiningConversion">defining conversions</see>, but otherwise
    /// <em>should</em> be specified for other conversions and <em>shall</em> be specified for transformations
    /// and point motion operations.
    /// </summary>
    /// <remarks>
    /// ISO 19111 defines this property as optional for <see cref="IConversion"/> because the source CRS
    /// can be specified by <see cref="IDerivedCrs.BaseCrs"/> instead.
    /// However, GeoAPI recommends to provide a value even in the latter case.
    /// </remarks>
    [Uml("sourceCRS", Obligation.Conditional, Specification.Iso19111)]
    ICoordinateReferenceSystem? SourceCrs { get; }

    /// <summary>
    /// Gets the CRS to which coordinates are changed. May be <see langword="null"/> for
    /// <see cref="ICoordinateOperationFactory.CreateDefiningConversion">defining conversions</see>, but otherwise
    /// <em>should</em> be specified for other conversions and <em>shall</em> be specified for transformations
    /// and point motion operations.
    /// </summary>
    /// <remarks>
    /// ISO 19111 defines this property as optional for <see cref="IConversion"/> because the target CRS
    /// can be specified by the <see cref="IDerivedCrs"/> instance instead.
    /// However, GeoAPI recommends to provide a value even in the latter case.
    /// </remarks>
    [Uml("targetCRS", Obligation.Conditional, Specification.Iso19111)]
    ICoordinateReferenceSystem? TargetCrs { get; }

    /// <summary>
    /// Gets the CRS to be used for interpolations in a grid, or <see langword="null"/> if none.
    /// </summary>
    /// <remarks>
    /// Some single coordinate operations employ methods which include interpolation within a grid to derive the values
    /// of operation parameters. The CRS to be used for the interpolation may be different from either the source CRS or
    /// the target CRS. For example, vertical offsets between two vertical CRS may be interpolated from a grid.
    /// The interpolation CRS is then the geographic CRS to which the grid is referenced.
    /// </remarks>
    [Uml("interpolationCRS", Obligation.Optional, Specification.Iso19111)]
    ICoordinateReferenceSystem? InterpolationCrs => null;

    /// <summary>
    /// Gets the version of this coordinate transformation or point motion operation, or <see langword="null"/> if none.
    /// The version is an identification of the instantiation due to the stochastic nature of the parameters.
    /// It is mandatory when describing a transformation or point motion operation,
    /// and should not be supplied for a conversion.
    /// </summary>
    [Uml("operationVersion", Obligation.Conditional, Specification.Iso19111)]
    string? OperationVersion => null;

    /// <summary>
    /// Gets estimate(s) of the impact of this operation on point accuracy, or an empty collection if not available.
    /// It gives position error estimates for target coordinates of this coordinate operation,
    /// assuming no errors in source coordinates.
    /// </summary>
    [Uml("coordinateOperationAccuracy", Obligation.Optional, Specification.Iso19111)]
    IReadOnlyCollection<IPositionalAccuracy> CoordinateOperationAccuracy => [];

    /// <summary>
    /// Gets the mathematical operation which performs the actual work of changing coordinate values.
    /// The math transform changes positions in the <see cref="SourceCrs">source CRS</see>
    /// into positions in the <see cref="TargetCrs">target CRS</see>.
    /// </summary>
    /// <remarks>
    /// This property may be <see langword="null"/> despite its non-nullable type in the case of
    /// <see cref="ICoordinateOperationFactory.CreateDefiningConversion">defining conversions</see>.
    /// </remarks>
    [Uml("CT_CoordinateTransformation.getMathTransform", Obligation.Mandatory, Specification.Ogc01009)]
    IMathTransform MathTransform { get; }

    /// <summary>
    /// Changes coordinates from being referenced to the source CRS and/or epoch to being referenced
    /// to the target CRS and/or epoch.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The CRS and epoch (if any) of the given data <em>should</em> (see below) be equivalent to the
    /// <see cref="SourceCrs">source CRS</see> and source epoch of this operation. The CRS and epoch (if any) of the
    /// returned data <em>shall</em> be equivalent to the <see cref="TargetCrs">target CRS</see> and target epoch
    /// of this operation. The order of coordinate tuples <em>shall</em> be preserved.
    /// </para>
    /// <para>
    /// This method operates on coordinate tuples and does not deal with interpolation of geometry types.
    /// When a coordinate set is subjected to a coordinate operation, its geometry might or might not be preserved.
    /// </para>
    /// <para>
    /// <b>Implementation flexibility.</b> If the CRS and/or epoch of the given data are not equivalent to the source CRS
    /// and/or epoch of this coordinate operation, implementations can either throw an exception or automatically
    /// prepend an additional operation step.
    /// </para>
    /// <para>
    /// Implementations are free to compute the coordinate changes immediately or to delay the computation.
    /// For example, the coordinate changes may be computed on-the-fly during the enumeration of the returned set.
    /// In the latter case, invalid coordinates may not cause a <see cref="TransformException"/> to be thrown when this
    /// method is invoked, but instead cause the exception to be thrown later, typically during the enumeration.
    /// </para>
    /// </remarks>
    /// <param name="data">The coordinates to change.</param>
    /// <returns>The result of changing coordinates.</returns>
    /// <exception cref="MismatchedCoordinateMetadataException">The CRS or epoch of the given data
    /// is not equivalent to the source of this operation, and the implementation does not adapt to it.</exception>
    /// <exception cref="TransformException">Some coordinates cannot be changed. Note that an absence of exception during
    /// this method call is not a guarantee that the coordinate changes succeeded, because implementations
    /// may have deferred the actual computation.</exception>
    [Uml("transform", Obligation.Mandatory, Specification.Iso19111)]
    ICoordinateSet Transform(ICoordinateSet data);
}
