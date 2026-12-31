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
/// Base type of CRS related to an object by a datum or datum ensemble.
/// The object will generally, but not necessarily, be the Earth.
/// </summary>
/// <remarks>
/// <para>
/// The object can be identified either by a <see cref="Datum">datum</see> or a
/// <see cref="DatumEnsemble">datum ensemble</see>. At least one of those two properties shall be present.
/// </para>
/// <para>
/// The valid coordinate system type and the datum type are constrained by the CRS type.
/// For example, <see cref="IGeographicCrs"/> can be associated only to <see cref="IGeodeticDatum"/>
/// and <see cref="IEllipsoidalCs"/>. The constraints are documented in sub-interfaces.
/// </para>
/// </remarks>
[Classifier(Stereotype.Abstract)]
[Uml("SingleCRS", Specification.Iso19111)]
public interface ISingleCrs : ICoordinateReferenceSystem
{
    /// <summary>
    /// Gets the coordinate system associated to this CRS.
    /// The coordinate system (CS) is composed of a set of coordinate axes with specified units of measure.
    /// The CS subtype implies the mathematical rules that define how coordinate values are calculated
    /// from distances, angles and other geometric elements and vice versa.
    /// </summary>
    [Uml("coordinateSystem", Obligation.Mandatory, Specification.Iso19111)]
    new ICoordinateSystem CoordinateSystem { get; }

    /// <inheritdoc/>
    ICoordinateSystem ICoordinateReferenceSystem.CoordinateSystem => CoordinateSystem;

    /// <summary>
    /// Gets the datum associated directly or indirectly to this CRS, or <see langword="null"/> if this CRS
    /// is related to an object identified only by a <see cref="DatumEnsemble">datum ensemble</see>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A datum specifies the relationship of a coordinate system to the object, thus ensuring that the abstract
    /// mathematical concept “coordinate system” can be applied to the practical problem of describing positions of
    /// features on or near the planet's surface by means of coordinates. The object will generally, but not necessarily,
    /// be the Earth. For certain CRS, the object may be a moving platform.
    /// </para>
    /// <para>Mandatory if the datum ensemble is not provided.</para>
    /// <para>
    /// <b>Departure from ISO 19111 (ease of use):</b> the ISO specification declares the datum as absent when
    /// the association is indirect. GeoAPI recommends to follow the link to the
    /// <see cref="IDerivedCrs.BaseCrs">base CRS</see> for users convenience.
    /// </para>
    /// </remarks>
    [Uml("datum", Obligation.Conditional, Specification.Iso19111)]
    IDatum? Datum { get; }

    /// <summary>
    /// Gets the datum ensemble associated directly or indirectly to this CRS, or <see langword="null"/> if this CRS
    /// is related to an object identified only by a single <see cref="Datum">datum</see>.
    /// </summary>
    /// <remarks>
    /// For a derived CRS, this is the datum ensemble of the <see cref="IDerivedCrs.BaseCrs">base CRS</see>.
    /// Mandatory if the datum is not provided.
    /// </remarks>
    [Uml("datumEnsemble", Obligation.Conditional, Specification.Iso19111)]
    IDatumEnsemble<IDatum>? DatumEnsemble => null;
}
