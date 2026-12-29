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

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Specification of the method by which the vertical reference frame is realized.
/// </summary>
/// <seealso cref="IVerticalDatum.RealizationMethod"/>
[Uml("RealizationMethod", Specification.Iso19111)]
public sealed class RealizationMethod : CodeList<RealizationMethod>
{
    /// <summary>
    /// Realization is by adjustment of a levelling network fixed to one or more tide gauges.
    /// </summary>
    [Uml("levelling", Obligation.Conditional, Specification.Iso19111)]
    public static readonly RealizationMethod Levelling = new(nameof(Levelling), "levelling");

    /// <summary>
    /// Realization is through a geoid height model or a height correction model.
    /// This is applied to a specified geodetic CRS.
    /// </summary>
    [Uml("geoid", Obligation.Conditional, Specification.Iso19111)]
    public static readonly RealizationMethod Geoid = new(nameof(Geoid), "geoid");

    /// <summary>
    /// Realization is through a tidal model or by tidal predictions.
    /// </summary>
    [Uml("tidal", Obligation.Conditional, Specification.Iso19111)]
    public static readonly RealizationMethod Tidal = new(nameof(Tidal), "tidal");

    // Must be declared after all predefined values.
    private static RealizationMethod[] values = InitialValues(Levelling, Geoid, Tidal);

    private RealizationMethod(string name, string? identifier = null)
        : base(name, identifier)
    {
    }

    /// <summary>
    /// Gets all <see cref="RealizationMethod"/> values: the predefined ones,
    /// followed by those added by <see cref="ValueOf(string)"/>.
    /// </summary>
    public static IReadOnlyList<RealizationMethod> Values => GetValues(ref values);

    /// <inheritdoc/>
    public override IReadOnlyList<RealizationMethod> Family => Values;

    /// <summary>
    /// Returns the value that matches the given name, or creates a new value if there is no match.
    /// The comparison ignores case and characters other than letters and digits.
    /// </summary>
    /// <param name="name">The name of the value to get or create.</param>
    /// <returns>A value matching the given name.</returns>
    public static RealizationMethod ValueOf(string name) => ValueOf(ref values, name, static n => new RealizationMethod(n));
}
