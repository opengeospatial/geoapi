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
using OpenGis.Referencing.Datum;
using OpenGis.Referencing.Operation;

namespace OpenGis.Referencing.Crs;

/// <summary>
/// A CRS that is defined by applying a coordinate conversion to another preexisting CRS.
/// The derived CRS inherits its datum (reference frame) or datum ensemble from its base CRS.
/// </summary>
/// <remarks>
/// <para>
/// A derived CRS instance may also implement one of the interfaces listed below,
/// provided that the following conditions are met:
/// </para>
/// <list type="table">
///   <listheader><term>Type</term><description>Conditions</description></listheader>
///   <item><term><see cref="IProjectedCrs"/></term>
///     <description>Base CRS is an <see cref="IGeographicCrs"/> and conversion is a map projection.</description></item>
///   <item><term><see cref="IGeodeticCrs"/></term>
///     <description>Base CRS is also a geodetic CRS.</description></item>
///   <item><term><see cref="IVerticalCrs"/></term>
///     <description>Base CRS is also a vertical CRS.</description></item>
///   <item><term><see cref="ITemporalCrs"/></term>
///     <description>Base CRS is also a temporal CRS.</description></item>
///   <item><term><see cref="IEngineeringCrs"/></term>
///     <description>Base CRS is a geodetic, projected or engineering CRS.</description></item>
/// </list>
/// <para>
/// When combining interfaces as above (except <see cref="IProjectedCrs"/>), the class inherits two default
/// implementations of <see cref="ISingleCrs.Datum"/> and <see cref="ISingleCrs.DatumEnsemble"/>.
/// The C# compiler requires the class to choose, by implementing those two members explicitly.
/// </para>
/// <para>
/// In the special case where the CRS is derived from a base <see cref="IGeographicCrs"/> by applying a map projection
/// to latitude and longitude ellipsoidal coordinate values, the <see cref="IProjectedCrs"/> subtype should be used.
/// In the special case where the CRS is derived from a base <see cref="IProjectedCrs"/>, the coordinate system of the
/// derived CRS is not necessarily Cartesian. But the derived CRS still inherits the distortion characteristics
/// of the base projected CRS.
/// </para>
/// </remarks>
/// <seealso cref="ICrsAuthorityFactory.CreateDerivedCrs"/>
/// <seealso cref="ICrsFactory.CreateDerivedCrs"/>
[Uml("DerivedCRS", Specification.Iso19111)]
public interface IDerivedCrs : ISingleCrs
{
    /// <summary>
    /// Gets the CRS that is the base for this derived CRS.
    /// This is the <see cref="ICoordinateOperation.SourceCrs">source CRS</see>
    /// of the <see cref="ConversionFromBase">deriving conversion</see>.
    /// </summary>
    [Uml("baseCRS", Obligation.Mandatory, Specification.Iso19111)]
    ISingleCrs BaseCrs { get; }

    /// <summary>
    /// Gets the conversion from the base CRS to this derived CRS.
    /// The source CRS of the conversion, if non-null, shall be the <see cref="BaseCrs">base CRS</see>.
    /// The target CRS of the conversion, if non-null, shall be this CRS.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (rename):</b> was <c>toBase</c> in OGC 01-009, <c>conversion</c> in ISO 19111:2007
    /// and <c>derivingConversion</c> in ISO 19111:2019. By analogy with OGC 01-009, GeoAPI uses a name which contains
    /// the "FromBase" words for making clear which CRS is the source and which one is the target.
    /// </remarks>
    [Uml("derivingConversion", Obligation.Mandatory, Specification.Iso19111)]
    IConversion ConversionFromBase { get; }

    /// <summary>
    /// Gets the same datum as the base CRS, or <see langword="null"/> if the base CRS
    /// is related to an object identified only by a datum ensemble.
    /// </summary>
    IDatum? ISingleCrs.Datum => BaseCrs.Datum;

    /// <summary>
    /// Gets the same datum ensemble as the base CRS, or <see langword="null"/> if the base CRS
    /// is related to an object identified only by a single datum.
    /// </summary>
    IDatumEnsemble<IDatum>? ISingleCrs.DatumEnsemble => BaseCrs.DatumEnsemble;
}
