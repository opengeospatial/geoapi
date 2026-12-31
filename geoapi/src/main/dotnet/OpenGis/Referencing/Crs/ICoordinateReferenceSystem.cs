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
/// Base type of all coordinate reference systems (CRS).
/// </summary>
/// <remarks>
/// <para>This is the base interface for two cases:</para>
/// <list type="bullet">
///   <item><see cref="ISingleCrs"/>, defined by a <see cref="ICoordinateSystem">coordinate system</see> and a
///     <see cref="IDatum">datum</see> or datum ensemble.</item>
///   <item><see cref="ICompoundCrs"/>, defined as a sequence of <see cref="ISingleCrs"/>.</item>
/// </list>
/// <para>
/// A coordinate reference system captures the choice of values for the parameters that constitute the degrees of
/// freedom of the coordinate space. The fact that such a choice has to be made, either arbitrarily or by adopting values
/// from survey measurements, leads to the large number of coordinate reference systems in use around the world.
/// It is also the cause of the little understood fact that the latitude and longitude of a point are not unique.
/// Without the full specification of the coordinate reference system,
/// coordinates are ambiguous at best and meaningless at worst.
/// </para>
/// <para>
/// The concept of coordinates may be expanded from a strictly spatial context to include time.
/// Time is then added as another coordinate to the coordinate tuple. It is even possible to add two time-coordinates,
/// provided the two coordinates describe different independent quantities.
/// </para>
/// </remarks>
/// <seealso cref="IRegisterOperations.FindCoordinateReferenceSystem"/>
/// <seealso cref="ICrsFactory.CreateFromWkt"/>
/// <seealso cref="ICrsFactory.CreateFromXml"/>
[Classifier(Stereotype.Abstract)]
[Uml("CRS", Specification.Iso19111)]
public interface ICoordinateReferenceSystem : IReferenceSystem
{
    /// <summary>
    /// Gets the coordinate axes with specified units of measure.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The type of the coordinate system <em>should</em> be one of the sub-interfaces of <see cref="ICoordinateSystem"/>.
    /// The subtype implies the mathematical rules that define how coordinate values are calculated from distances,
    /// angles and other geometric elements and vice versa. An exception is when this CRS is an instance of
    /// <see cref="ICompoundCrs"/>. In that case, the coordinate system type may be hidden and the implied mathematical
    /// rules are unspecified. However the coordinate system object is still useful as a list of axes.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (generalization):</b> ISO 19111 defines this property for <see cref="ISingleCrs"/>
    /// only. GeoAPI declares it in this parent interface for user convenience, because CRS dimension and axes are
    /// commonly requested information and are always available, directly or indirectly, even for compound CRS.
    /// </para>
    /// </remarks>
    ICoordinateSystem CoordinateSystem { get; }
}
