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
using System;
using OpenGis.Annotation;
using OpenGis.Referencing.Crs;
using OpenGis.Referencing.Cs;

namespace OpenGis.Geometry;

/// <summary>
/// A minimum bounding box or rectangle. Regardless of dimension, an envelope can be represented
/// without ambiguity as two direct positions (coordinate points).
/// </summary>
/// <remarks>
/// <para>
/// <b>Crossing the anti-meridian of a geographic CRS.</b> The Web Coverage Service (WCS) 1.1 specification uses an
/// extended interpretation of the bounding box definition. In a WCS 1.1 data structure, the
/// <see cref="UpperCorner">upper corner</see> defines the edges region in the directions of <em>increasing</em>
/// coordinate values in the envelope CRS, while the <see cref="LowerCorner">lower corner</see> defines the edges region
/// in the direction of <em>decreasing</em> coordinate values. They are usually the algebraic maximum and minimum
/// coordinates respectively, but not always. For example, an envelope crossing the anti-meridian could have an upper
/// corner longitude less than the lower corner longitude. Whether an envelope supports the extended bounding box
/// interpretation or not is implementation-dependent. If supported, the extended interpretation is applicable only to
/// axes having a <see cref="RangeMeaning.Wraparound"/> range meaning, which is usually the longitude axis.
/// </para>
/// <para>
/// <b>Departure from ISO 19107 (ease of use):</b> the ISO specification defines this interface in the <c>coordinate</c>
/// sub-package. GeoAPI moved this interface into the root geometry namespace for convenience,
/// because it is extensively used.
/// </para>
/// </remarks>
[Classifier(Stereotype.DataType)]
[Uml("GM_Envelope", Specification.Iso19107, Version = 2003)]
public interface IEnvelope
{
    /// <summary>
    /// Gets the envelope coordinate reference system, or <see langword="null"/> if unknown.
    /// If non-null, it shall be the same as the CRS of the <see cref="LowerCorner">lower corner</see>
    /// and <see cref="UpperCorner">upper corner</see>.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19107 (ease of use):</b> ISO does not define this property. The CRS can be obtained only
    /// through one of the corners. GeoAPI adds this property as a more direct way of obtaining the information
    /// and to free the user from the need to choose an arbitrary corner.
    /// </remarks>
    ICoordinateReferenceSystem? CoordinateReferenceSystem { get; }

    /// <summary>
    /// Gets the length of the coordinate sequence (the number of entries) in this envelope.
    /// Mandatory even when the <see cref="CoordinateReferenceSystem">coordinate reference system</see> is unknown.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19107 (ease of use):</b> ISO does not define this property. The dimension can be obtained
    /// only through one of the corners. GeoAPI adds this property for the same reasons as
    /// <see cref="CoordinateReferenceSystem"/>.
    /// </remarks>
    int Dimension { get; }

    /// <summary>
    /// Gets the limits in the direction of decreasing coordinate values for each dimension.
    /// This is typically a coordinate position consisting of all the minimal coordinates
    /// for each dimension for all points within the envelope.
    /// </summary>
    /// <remarks>
    /// This is usually the algebraic minimal coordinates, but not always. For example, an envelope crossing
    /// the anti-meridian could have a lower corner longitude greater than the <see cref="UpperCorner"/> longitude,
    /// if this envelope supports the extended interpretation described in <see cref="IEnvelope"/>.
    /// </remarks>
    [Uml("lowerCorner", Obligation.Mandatory, Specification.Iso19107, Version = 2003)]
    IDirectPosition LowerCorner { get; }

    /// <summary>
    /// Gets the limits in the direction of increasing coordinate values for each dimension.
    /// This is typically a coordinate position consisting of all the maximal coordinates
    /// for each dimension for all points within the envelope.
    /// </summary>
    /// <remarks>
    /// This is usually the algebraic maximal coordinates, but not always. For example, an envelope crossing
    /// the anti-meridian could have an upper corner longitude less than the <see cref="LowerCorner"/> longitude,
    /// if this envelope supports the extended interpretation described in <see cref="IEnvelope"/>.
    /// </remarks>
    [Uml("upperCorner", Obligation.Mandatory, Specification.Iso19107, Version = 2003)]
    IDirectPosition UpperCorner { get; }

    /// <summary>
    /// Returns the minimal coordinate value for the specified dimension.
    /// In the typical case of envelopes not crossing the anti-meridian, this is the lower corner coordinate.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If the lower corner coordinate is greater than the upper corner coordinate (see <see cref="IEnvelope"/>), then
    /// implementations shall select some value such that minimum &lt; maximum (ignoring NaN). It may be the
    /// <see cref="ICoordinateSystemAxis.MinimumValue">axis minimum value</see>, negative infinity, NaN
    /// or other value, at implementer choice.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19107 (ease of use):</b> this method is not part of the ISO specification.
    /// GeoAPI adds this method for convenience and efficiency.
    /// </para>
    /// </remarks>
    /// <param name="dimension">The dimension for which to obtain the value.</param>
    /// <returns>The minimal coordinate at the given dimension.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The given index is negative or is equal or greater
    /// than the <see cref="Dimension">number of dimensions</see>.</exception>
    double GetMinimum(int dimension);

    /// <summary>
    /// Returns the maximal coordinate value for the specified dimension.
    /// In the typical case of envelopes not crossing the anti-meridian, this is the upper corner coordinate.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If the upper corner coordinate is less than the lower corner coordinate (see <see cref="IEnvelope"/>), then
    /// implementations shall select some value such that maximum &gt; minimum (ignoring NaN). It may be the
    /// <see cref="ICoordinateSystemAxis.MaximumValue">axis maximum value</see>, positive infinity, NaN
    /// or other value, at implementer choice.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19107 (ease of use):</b> this method is not part of the ISO specification.
    /// GeoAPI adds this method for convenience and efficiency.
    /// </para>
    /// </remarks>
    /// <param name="dimension">The dimension for which to obtain the value.</param>
    /// <returns>The maximal coordinate at the given dimension.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The given index is negative or is equal or greater
    /// than the <see cref="Dimension">number of dimensions</see>.</exception>
    double GetMaximum(int dimension);

    /// <summary>
    /// Returns the median coordinate along the specified dimension.
    /// In most cases, the result is equal (minus rounding error) to (minimum + maximum) / 2.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If the upper corner coordinate is less than the lower corner coordinate (see <see cref="IEnvelope"/>), then the
    /// corner coordinates may be used instead of the minimum and maximum values, with the periodicity (360° for
    /// longitudes) added to the upper value before performing the calculation.
    /// Implementations are free to use variants of this algorithm.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19107 (ease of use):</b> this method is not part of the ISO specification.
    /// GeoAPI adds this method for convenience and efficiency.
    /// </para>
    /// </remarks>
    /// <param name="dimension">The dimension for which to obtain the value.</param>
    /// <returns>The median coordinate at the given dimension.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The given index is negative or is equal or greater
    /// than the <see cref="Dimension">number of dimensions</see>.</exception>
    double GetMedian(int dimension);

    /// <summary>
    /// Returns the envelope span (typically width or height) along the specified dimension.
    /// In most cases, the result is equal (minus rounding error) to maximum - minimum.
    /// </summary>
    /// <remarks>
    /// <para>
    /// If the upper corner coordinate is less than the lower corner coordinate (see <see cref="IEnvelope"/>), then the
    /// corner coordinates may be used instead of the minimum and maximum values, with the periodicity (360° for
    /// longitudes) added to the upper value before performing the calculation.
    /// Implementations are free to use variants of this algorithm.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19107 (ease of use):</b> this method is not part of the ISO specification.
    /// GeoAPI adds this method for convenience and efficiency.
    /// </para>
    /// </remarks>
    /// <param name="dimension">The dimension for which to obtain the value.</param>
    /// <returns>The span at the given dimension.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The given index is negative or is equal or greater
    /// than the <see cref="Dimension">number of dimensions</see>.</exception>
    double GetSpan(int dimension);
}
