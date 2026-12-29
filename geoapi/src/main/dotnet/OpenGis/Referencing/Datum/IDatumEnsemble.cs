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

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Collection of datums which for low accuracy requirements may be considered to be insignificantly different
/// from each other.
/// </summary>
/// <remarks>
/// <para>
/// Every frame or datum within the datum ensemble must be a realization of the same reference system or datum.
/// A datum ensemble is a construct to facilitate the merging of realizations of that common datum.
/// For lower accuracy manipulation, datasets referenced to the various realizations may be merged
/// without change of coordinates.
/// </para>
/// <para>
/// If the datums specify a <see cref="IDatum.ConventionalRS">conventional reference system</see>,
/// then all datums in a datum ensemble shall have the same one.
/// </para>
/// </remarks>
/// <typeparam name="TDatum">The type of datum members contained in this ensemble.</typeparam>
[Uml("DatumEnsemble", Specification.Iso19111)]
public interface IDatumEnsemble<out TDatum> : IIdentifiedObject
    where TDatum : IDatum
{
    /// <summary>
    /// Gets the datums or reference frames which are members of this datum ensemble.
    /// This collection shall contain at least 2 elements.
    /// </summary>
    [Uml("datum", Obligation.Mandatory, Specification.Iso19111)]
    IReadOnlyCollection<TDatum> Members { get; }

    /// <summary>
    /// Gets the inaccuracy introduced through use of this collection of reference frames or datums.
    /// It is an indication of the differences in coordinate values at all points between
    /// the various realizations that have been grouped into this datum ensemble.
    /// </summary>
    [Uml("ensembleAccuracy", Obligation.Mandatory, Specification.Iso19111)]
    IPositionalAccuracy EnsembleAccuracy { get; }
}
