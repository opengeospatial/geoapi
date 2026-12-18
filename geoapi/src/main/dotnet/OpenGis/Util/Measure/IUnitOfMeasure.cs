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

namespace OpenGis.Util.Measure;

/// <summary>
/// A quantity adopted as a standard of measurement for other quantities of the same kind.
/// </summary>
/// <remarks>
/// <para>
/// Unlike Java, the .NET platform has no standard library for units of measurement.
/// The .NET profile of GeoAPI therefore defines this minimal interface. It provides no arithmetic,
/// no parsing and no dimensional analysis: implementations or other libraries may provide such services.
/// The ISO 19103:2015 subtypes such as <c>UomLength</c> are not materialized as separate interfaces;
/// the kind of quantity is given by the <see cref="Kind"/> property instead.
/// </para>
/// <para>
/// Equality of units is implementation-defined. Users should not assume that two instances
/// representing the same unit are the same object.
/// </para>
/// </remarks>
// TODO(SWG): verify the ISO 19103:2015 §C.4 attribute identifiers (e.g. uomName, uomSymbol, measureType,
// scaleToStandardUnit) and obligations before adding [Uml] on the members. No Java source exists to copy from.
[Uml("UnitOfMeasure", Specification.Iso19103)]
public interface IUnitOfMeasure
{
    /// <summary>
    /// Gets the symbol of this unit, for example <c>"m"</c> for metre or <c>"°"</c> for degree.
    /// </summary>
    string Symbol { get; }

    /// <summary>
    /// Gets the name of this unit, for example <c>"metre"</c> or <c>"degree"</c>.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the kind of quantity measured by this unit, for example length or angle.
    /// </summary>
    UnitKind Kind { get; }

    /// <summary>
    /// Gets the system unit of the same kind as this unit: the SI unit (or the unit derived from SI units)
    /// to which values in this unit can be converted with <see cref="ToSystemUnit(double)"/>.
    /// For example, the system unit of foot is metre and the system unit of degree is radian.
    /// If this unit is already a system unit, then this property returns this unit.
    /// </summary>
    IUnitOfMeasure SystemUnit { get; }

    /// <summary>
    /// Converts a value expressed in this unit to the equivalent value expressed in the <see cref="SystemUnit"/>.
    /// The conversion may include an offset, as for degree Celsius to kelvin.
    /// </summary>
    /// <example>
    /// For a unit of foot, <c>ToSystemUnit(1)</c> returns 0.3048 (metres).
    /// For a unit of degree, <c>ToSystemUnit(180)</c> returns π (radians).
    /// </example>
    /// <param name="value">The value expressed in this unit.</param>
    /// <returns>The value expressed in the system unit.</returns>
    double ToSystemUnit(double value);
}
