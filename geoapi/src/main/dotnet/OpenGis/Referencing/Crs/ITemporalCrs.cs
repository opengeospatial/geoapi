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
/// A 1-dimensional CRS used for the recording of time.
/// </summary>
/// <remarks>
/// <para>
/// Any CRS can be associated with a temporal CRS to form a spatio-temporal <see cref="ICompoundCrs"/>.
/// More than one temporal CRS may be included if these axes represent different time quantities.
/// </para>
/// <para>This type of CRS can be used with coordinate systems of type <see cref="ITemporalCs"/> only.</para>
/// </remarks>
/// <seealso cref="ICrsAuthorityFactory.CreateTemporalCrs"/>
[Uml("TemporalCRS", Specification.Iso19111)]
public interface ITemporalCrs : ISingleCrs
{
    /// <summary>
    /// Gets the coordinate system, which shall be temporal.
    /// </summary>
    [Uml("coordinateSystem", Obligation.Mandatory, Specification.Iso19111)]
    new ITemporalCs CoordinateSystem { get; }

    /// <inheritdoc/>
    ICoordinateSystem ISingleCrs.CoordinateSystem => CoordinateSystem;

    /// <summary>
    /// Gets the definition of the relationship of a temporal CRS to a time,
    /// or <see langword="null"/> if this CRS is related to an object identified only by a
    /// <see cref="DatumEnsemble">datum ensemble</see>.
    /// Mandatory if the datum ensemble is not provided.
    /// </summary>
    [Uml("datum", Obligation.Conditional, Specification.Iso19111)]
    new ITemporalDatum? Datum { get; }

    /// <inheritdoc/>
    IDatum? ISingleCrs.Datum => Datum;

    /// <summary>
    /// Gets a collection of datums which, for low accuracy requirements, may be considered to be insignificantly
    /// different from each other, or <see langword="null"/> if this CRS is related to an object identified only
    /// by a single <see cref="Datum">datum</see>.
    /// Mandatory if the datum is not provided.
    /// </summary>
    [Uml("datumEnsemble", Obligation.Conditional, Specification.Iso19111)]
    new IDatumEnsemble<ITemporalDatum>? DatumEnsemble => null;

    /// <inheritdoc/>
    IDatumEnsemble<IDatum>? ISingleCrs.DatumEnsemble => DatumEnsemble;
}
