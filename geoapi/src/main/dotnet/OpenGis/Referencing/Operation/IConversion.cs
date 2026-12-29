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
/// Operation in which the parameter values are defined rather than empirically derived.
/// </summary>
/// <remarks>
/// <para>
/// Coordinate conversions are coordinate operations that make use of exact, defined (rather than measured or computed),
/// and therefore error-free parameter values. Corresponding pairs of coordinate tuples in each of the two coordinate
/// reference systems connected through a coordinate conversion have a fixed arithmetic relationship.
/// Additionally one of the two tuples cannot exist without specification of the coordinate conversion and the source
/// coordinate reference system. Coordinate conversions are therefore intimately related to the concept of
/// <see cref="IDerivedCrs">derived CRS</see>.
/// </para>
/// <para>
/// The best-known examples of coordinate conversions are map projections. A map projection is a conversion from an
/// ellipsoidal coordinate system to a Cartesian coordinate system in CRS associated to the same datum.
/// Another example is the change of units such as from radians to degrees or feet to meters.
/// </para>
/// </remarks>
/// <seealso cref="ITransformation"/>
/// <seealso cref="ICoordinateOperationFactory.CreateDefiningConversion"/>
// TODO(SWG): Q2 — the epochs inherited from ICoordinateOperation will be forbidden in this interface.
[Uml("Conversion", Specification.Iso19111)]
public interface IConversion : ISingleOperation
{
    /// <summary>
    /// Gets the CRS from which coordinates are changed, or <see langword="null"/> if not available.
    /// If this conversion is part of a derived CRS, then this CRS should be the same as
    /// <see cref="IDerivedCrs.BaseCrs"/>.
    /// </summary>
    /// <remarks>
    /// ISO 19111 declares this property as optional in conversions because its value can be inferred from the derived
    /// CRS. However, GeoAPI recommends to provide a non-null value anyway, except for defining conversions.
    /// </remarks>
    [Uml("sourceCRS", Obligation.Optional, Specification.Iso19111)]
    abstract ICoordinateReferenceSystem? ICoordinateOperation.SourceCrs { get; }

    /// <summary>
    /// Gets the CRS to which coordinates are changed, or <see langword="null"/> if not available.
    /// If this conversion is part of a derived CRS, then this CRS should be the same as
    /// the <see cref="IDerivedCrs"/> instance.
    /// </summary>
    /// <remarks>
    /// ISO 19111 declares this property as optional in conversions because its value can be inferred from the derived
    /// CRS. However, GeoAPI recommends to provide a non-null value anyway, except for defining conversions.
    /// </remarks>
    [Uml("targetCRS", Obligation.Optional, Specification.Iso19111)]
    abstract ICoordinateReferenceSystem? ICoordinateOperation.TargetCrs { get; }

    /// <summary>
    /// This attribute is inherited from <see cref="ICoordinateOperation"/> but is not applicable in a conversion.
    /// It should be <see langword="null"/>.
    /// </summary>
    [Uml("operationVersion", Obligation.Forbidden, Specification.Iso19111)]
    string? ICoordinateOperation.OperationVersion => null;
}
