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

namespace OpenGis.Referencing.Crs;

/// <summary>
/// A 1-dimensional CRS used for recording heights or depths.
/// Vertical CRS make use of the direction of gravity to define the concept of height or depth,
/// but the relationship with gravity may not be straightforward.
/// </summary>
/// <remarks>
/// <para>
/// By implication, ellipsoidal heights (<c>h</c>) cannot be captured in a vertical CRS. Ellipsoidal heights cannot
/// exist independently, but only as inseparable part of a 3D coordinate tuple defined in a geographic
/// or projected 3D CRS.
/// </para>
/// <para>This type of CRS can be used with coordinate systems of type <see cref="IVerticalCs"/> only.</para>
/// </remarks>
/// <seealso cref="ICrsAuthorityFactory.CreateVerticalCrs"/>
[Uml("VerticalCRS", Specification.Iso19111)]
public interface IVerticalCrs : ISingleCrs
{
    /// <summary>
    /// Gets the coordinate system, which shall be vertical.
    /// </summary>
    [Uml("coordinateSystem", Obligation.Mandatory, Specification.Iso19111)]
    new IVerticalCs CoordinateSystem { get; }

    /// <inheritdoc/>
    ICoordinateSystem ISingleCrs.CoordinateSystem => CoordinateSystem;

    /// <summary>
    /// Gets an identification of a particular reference level surface used as a zero-height surface,
    /// or <see langword="null"/> if this CRS is related to an object identified only by a
    /// <see cref="DatumEnsemble">datum ensemble</see>.
    /// Mandatory if the datum ensemble is not provided.
    /// </summary>
    [Uml("datum", Obligation.Conditional, Specification.Iso19111)]
    new IVerticalDatum? Datum { get; }

    /// <inheritdoc/>
    IDatum? ISingleCrs.Datum => Datum;

    /// <summary>
    /// Gets a collection of datums which, for low accuracy requirements, may be considered to be insignificantly
    /// different from each other, or <see langword="null"/> if this CRS is related to an object identified only
    /// by a single <see cref="Datum">datum</see>.
    /// Mandatory if the datum is not provided.
    /// </summary>
    [Uml("datumEnsemble", Obligation.Conditional, Specification.Iso19111)]
    new IDatumEnsemble<IVerticalDatum>? DatumEnsemble => null;

    /// <inheritdoc/>
    IDatumEnsemble<IDatum>? ISingleCrs.DatumEnsemble => DatumEnsemble;
}
