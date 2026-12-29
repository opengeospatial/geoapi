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
/// A 1-, 2- or 3-dimensional CRS used locally.
/// </summary>
/// <remarks>
/// <para>It can be divided into three broad categories:</para>
/// <list type="bullet">
///   <item>Planet-fixed systems applied to engineering activities on or near the surface of the planet.</item>
///   <item>CRS on moving platforms such as road vehicles, vessels, aircraft, or spacecraft.</item>
///   <item>CRS used to describe spatial location internally on an image.</item>
/// </list>
/// <para>
/// Planet-fixed engineering CRS are commonly based on a simple flat-earth approximation of the planet's surface,
/// and the effect of planet curvature on feature geometry is ignored: calculations on coordinates use simple plane
/// arithmetic without any corrections for planet curvature.
/// </para>
/// <para>
/// Engineering CRS used on moving platforms are subject to all the motions of the platform with which they are
/// associated. In this case the associated coordinates are meaningful only relative to the moving platform.
/// Transformation of coordinates from these moving engineering CRS to planet-referenced CRS involves
/// time-dependent coordinate operation parameters.
/// </para>
/// <para>
/// This type of CRS can be used with coordinate systems of type <see cref="IAffineCs"/>, <see cref="ICartesianCs"/>,
/// <see cref="ICylindricalCs"/>, <see cref="ILinearCs"/>, <see cref="IPolarCs"/> and <see cref="ISphericalCs"/>.
/// </para>
/// </remarks>
/// <seealso cref="ICrsAuthorityFactory.CreateEngineeringCrs"/>
[Uml("EngineeringCRS", Specification.Iso19111)]
public interface IEngineeringCrs : ISingleCrs
{
    /// <summary>
    /// Gets the identification of the origin of this engineering (or local) CRS,
    /// or <see langword="null"/> if this CRS is related to an object identified only by a
    /// <see cref="DatumEnsemble">datum ensemble</see>.
    /// Mandatory if the datum ensemble is not provided.
    /// </summary>
    [Uml("datum", Obligation.Conditional, Specification.Iso19111)]
    new IEngineeringDatum? Datum { get; }

    /// <inheritdoc/>
    IDatum? ISingleCrs.Datum => Datum;

    /// <summary>
    /// Gets a collection of datums which, for low accuracy requirements, may be considered to be insignificantly
    /// different from each other, or <see langword="null"/> if this CRS is related to an object identified only
    /// by a single <see cref="Datum">datum</see>.
    /// Mandatory if the datum is not provided.
    /// </summary>
    [Uml("datumEnsemble", Obligation.Conditional, Specification.Iso19111)]
    new IDatumEnsemble<IEngineeringDatum>? DatumEnsemble => null;

    /// <inheritdoc/>
    IDatumEnsemble<IDatum>? ISingleCrs.DatumEnsemble => DatumEnsemble;
}
