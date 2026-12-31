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
/// Type (measure, integer or date) of coordinate values.
/// Most axes implicitly use the <see cref="Measure"/> type.
/// </summary>
/// <seealso cref="ITemporalCs.CoordinateType"/>
[Uml("CoordinateDataType", Specification.Iso19111)]
public sealed class CoordinateDataType : CodeList<CoordinateDataType>
{
    /// <summary>
    /// Quantity expressed as a count used for a temporal or ordinal coordinate system axis.
    /// The fractional values between integer values may have no meaning.
    /// </summary>
    [Uml("integer", Obligation.Conditional, Specification.Iso19111)]
#pragma warning disable CA1720 // "Integer" is the ISO 19111 name.
    public static readonly CoordinateDataType Integer = new(nameof(Integer), "integer");
#pragma warning restore CA1720

    /// <summary>
    /// Quantity expressed as a measure used for a temporal coordinate system axis.
    /// This is the usual type for coordinate system axes.
    /// </summary>
    [Uml("measure", Obligation.Conditional, Specification.Iso19111)]
    public static readonly CoordinateDataType Measure = new(nameof(Measure), "measure");

    /// <summary>
    /// Numbers related to dates or times expressed in the proleptic Gregorian calendar.
    /// This is used for a temporal coordinate system axis.
    /// The time elapsed between two consecutive coordinate values may vary.
    /// </summary>
    /// <example>
    /// <para>
    /// Coordinate values may be years expressed as a decimal year in the Gregorian calendar.
    /// For example, 2017-03-25 in the Gregorian calendar is epoch 2017.23.
    /// The number of days between two integer values may vary because of leap years.
    /// </para>
    /// <para>
    /// Coordinate values may be a count of months since a given year. For example, 1 = January 2000,
    /// 2 = February 2000, 3 = March 2000, …, 13 = January 2001, 14 = February 2001, <i>etc</i>.
    /// The number of days between two integer values may vary because of different month lengths.
    /// </para>
    /// </example>
    [Uml("dateTime", Obligation.Conditional, Specification.Iso19111)]
    public static readonly CoordinateDataType DateTime = new(nameof(DateTime), "dateTime");

    // Must be declared after all predefined values.
    private static CoordinateDataType[] values = InitialValues(Integer, Measure, DateTime);

    private CoordinateDataType(string name, string? identifier = null)
        : base(name, identifier)
    {
    }

    /// <summary>
    /// Gets all <see cref="CoordinateDataType"/> values: the predefined ones, followed by those added by <see cref="ValueOf(string)"/>.
    /// </summary>
    public static IReadOnlyList<CoordinateDataType> Values => GetValues(ref values);

    /// <inheritdoc/>
    public override IReadOnlyList<CoordinateDataType> Family => Values;

    /// <summary>
    /// Returns the value that matches the given name, or creates a new value if there is no match.
    /// The comparison ignores case and characters other than letters and digits.
    /// </summary>
    /// <param name="name">The name of the value to get or create.</param>
    /// <returns>A value matching the given name.</returns>
    public static CoordinateDataType ValueOf(string name) => ValueOf(ref values, name, static n => new CoordinateDataType(n));
}
