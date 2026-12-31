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
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Datum;
using OpenGis.Referencing.Operation;

namespace OpenGis.Referencing.Crs;

/// <summary>
/// A 2- or 3-dimensional CRS based on an approximation of the shape of the planet's surface by a plane.
/// </summary>
/// <remarks>
/// <para>
/// It is done in such a way that the distortion that is inherent to the approximation is carefully controlled and known.
/// Distortion correction is commonly applied to calculated bearings and distances to produce values
/// that are a close match to actual field values.
/// </para>
/// <para>This type of CRS can be used with coordinate systems of type <see cref="ICartesianCs"/> only.</para>
/// </remarks>
/// <seealso cref="ICrsAuthorityFactory.CreateProjectedCrs"/>
/// <seealso cref="ICrsFactory.CreateProjectedCrs"/>
[Uml("ProjectedCRS", Specification.Iso19111)]
public interface IProjectedCrs : IDerivedCrs
{
    /// <summary>
    /// Gets the CRS that is the base for this projected CRS.
    /// This is the <see cref="ICoordinateOperation.SourceCrs">source CRS</see>
    /// of the <see cref="IDerivedCrs.ConversionFromBase">deriving conversion</see>.
    /// This CRS is usually an <see cref="IGeographicCrs"/>, but not necessarily.
    /// </summary>
    [Uml("baseCRS", Obligation.Mandatory, Specification.Iso19111)]
    new IGeodeticCrs BaseCrs { get; }

    /// <inheritdoc/>
    ISingleCrs IDerivedCrs.BaseCrs => BaseCrs;

    /// <summary>
    /// Gets the coordinate system, which shall be Cartesian.
    /// </summary>
    /// <remarks>
    /// In the 3D case the ellipsoidal height from the base CRS is retained
    /// to form a three-dimensional Cartesian coordinate system.
    /// </remarks>
    [Uml("coordinateSystem", Obligation.Mandatory, Specification.Iso19111)]
    new ICartesianCs CoordinateSystem { get; }

    /// <inheritdoc/>
    ICoordinateSystem ISingleCrs.CoordinateSystem => CoordinateSystem;

    /// <summary>
    /// Gets the same datum as the base geodetic CRS, or <see langword="null"/> if the base CRS
    /// is related to an object identified only by a <see cref="DatumEnsemble">datum ensemble</see>.
    /// </summary>
    [Uml("datum", Obligation.Mandatory, Specification.Iso19111)]
    new IGeodeticDatum? Datum => BaseCrs.Datum;

    /// <inheritdoc/>
    IDatum? ISingleCrs.Datum => Datum;

    /// <summary>
    /// Gets the same datum ensemble as the base geodetic CRS, or <see langword="null"/> if the base CRS
    /// is related to an object identified only by a single <see cref="Datum">datum</see>.
    /// </summary>
    [Uml("datumEnsemble", Obligation.Mandatory, Specification.Iso19111)]
    new IDatumEnsemble<IGeodeticDatum>? DatumEnsemble => BaseCrs.DatumEnsemble;

    /// <inheritdoc/>
    IDatumEnsemble<IDatum>? ISingleCrs.DatumEnsemble => DatumEnsemble;
}
