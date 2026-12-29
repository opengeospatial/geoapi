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
using OpenGis.Util;

namespace OpenGis.Referencing.Cs;

/// <summary>
/// Meaning of the axis value range specified through minimum value and maximum value.
/// </summary>
/// <seealso cref="ICoordinateSystemAxis.RangeMeaning"/>
[Uml("RangeMeaning", Specification.Iso19111)]
public sealed class RangeMeaning : CodeList<RangeMeaning>
{
    /// <summary>
    /// Any value between and including minimum and maximum value is valid.
    /// </summary>
    [Uml("exact", Obligation.Conditional, Specification.Iso19111)]
    public static readonly RangeMeaning Exact = new(nameof(Exact), "exact");

    /// <summary>
    /// The axis is continuous with values wrapping around at the minimum and maximum value.
    /// Values with the same meaning repeat modulo the difference between maximum value and minimum value.
    /// </summary>
    /// <example>
    /// In a geographic CRS, longitude values are often defined with a finite extent (e.g., from -180 degrees
    /// to +180 degrees). The minimum and maximum longitude limits define a single line (on the ellipsoid,
    /// sphere, or cylinder), known as the anti-meridian, across which longitude values are discontinuous:
    /// as this line is crossed, longitude changes abruptly
    /// (e.g., going West from a little more than -180° to a little less than +180°).
    /// </example>
    [Uml("wraparound", Obligation.Conditional, Specification.Iso19111)]
    public static readonly RangeMeaning Wraparound = new(nameof(Wraparound), "wraparound");

    // Must be declared after all predefined values.
    private static RangeMeaning[] values = InitialValues(Exact, Wraparound);

    private RangeMeaning(string name, string? identifier = null)
        : base(name, identifier)
    {
    }

    /// <summary>
    /// Gets all <see cref="RangeMeaning"/> values: the predefined ones, followed by those added by <see cref="ValueOf(string)"/>.
    /// </summary>
    public static IReadOnlyList<RangeMeaning> Values => GetValues(ref values);

    /// <inheritdoc/>
    public override IReadOnlyList<RangeMeaning> Family => Values;

    /// <summary>
    /// Returns the value that matches the given name, or creates a new value if there is no match.
    /// The comparison ignores case and characters other than letters and digits.
    /// </summary>
    /// <param name="name">The name of the value to get or create.</param>
    /// <returns>A value matching the given name.</returns>
    public static RangeMeaning ValueOf(string name) => ValueOf(ref values, name, static n => new RangeMeaning(n));
}
