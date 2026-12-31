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

namespace OpenGis.Referencing.Cs;

/// <summary>
/// A 1-dimensional coordinate system containing a single time axis.
/// This coordinate system is used to describe the temporal position of a point
/// in the specified time units from a time origin implied by the temporal datum.
/// </summary>
/// <remarks>
/// <para>ISO 19111 defines three forms of temporal coordinate system:</para>
/// <list type="bullet">
///   <item>Measure of a temporal quantity as real numbers.</item>
///   <item>Count of a temporal quantity as integer numbers.</item>
///   <item>Numbers related to dates or times expressed in the proleptic Gregorian calendar.</item>
/// </list>
/// <para>
/// Those forms are specified by <see cref="CoordinateType"/>.
/// GeoAPI does not define specialized sub-interfaces for each form.
/// </para>
/// <para>
/// This type of CS can be used by coordinate reference systems of type temporal,
/// potentially in combination with derived CRS.
/// </para>
/// <para>
/// The Java binding names this interface <c>TimeCS</c>, which is the ISO 19111:2007 name.
/// </para>
/// </remarks>
[Uml("TemporalCS", Specification.Iso19111)]
public interface ITemporalCs : ICoordinateSystem
{
    /// <summary>
    /// Gets the number of dimensions, which is always 1 for this type of coordinate system.
    /// </summary>
    int ICoordinateSystem.Dimension => 1;

    /// <summary>
    /// Gets the type (measure, integer or date-time) of coordinate values.
    /// If the time interval between two integer values is constant and interpolations are allowed,
    /// then the value will typically be <see cref="CoordinateDataType.Measure"/>.
    /// If the time interval is not constant but can be related to some field of the Gregorian calendar
    /// (e.g., months or years), then the value can be <see cref="CoordinateDataType.DateTime"/>.
    /// </summary>
    [Uml("coordinateType", Obligation.Mandatory, Specification.Iso19111)]
    CoordinateDataType CoordinateType { get; }
}
