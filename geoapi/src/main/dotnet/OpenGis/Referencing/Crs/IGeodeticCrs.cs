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
/// A 2- or 3-dimensional CRS used over the whole planet or substantial parts of it.
/// If the geodetic reference frame is dynamic then the geodetic CRS is dynamic, else it is static.
/// </summary>
/// <remarks>
/// This type of CRS can be used with coordinate systems of type <see cref="ICartesianCs"/>,
/// <see cref="ISphericalCs"/> or <see cref="IEllipsoidalCs"/>.
/// In the latter case, the <see cref="IGeographicCrs"/> specialization should be used.
/// </remarks>
[Uml("GeodeticCRS", Specification.Iso19111)]
public interface IGeodeticCrs : ISingleCrs
{
    /// <summary>
    /// Gets the geodetic reference frame associated to this CRS,
    /// or <see langword="null"/> if this CRS is related to an object identified only by a
    /// <see cref="DatumEnsemble">datum ensemble</see>.
    /// Mandatory if the datum ensemble is not provided.
    /// </summary>
    [Uml("datum", Obligation.Conditional, Specification.Iso19111)]
    new IGeodeticDatum? Datum { get; }

    /// <inheritdoc/>
    IDatum? ISingleCrs.Datum => Datum;

    /// <summary>
    /// Gets a collection of datums which, for low accuracy requirements, may be considered to be insignificantly
    /// different from each other, or <see langword="null"/> if this CRS is related to an object identified only
    /// by a single <see cref="Datum">datum</see>.
    /// Mandatory if the datum is not provided.
    /// </summary>
    [Uml("datumEnsemble", Obligation.Conditional, Specification.Iso19111)]
    new IDatumEnsemble<IGeodeticDatum>? DatumEnsemble => null;

    /// <inheritdoc/>
    IDatumEnsemble<IDatum>? ISingleCrs.DatumEnsemble => DatumEnsemble;
}
