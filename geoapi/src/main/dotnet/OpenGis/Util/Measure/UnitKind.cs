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
/// The kind of quantity measured by a <see cref="IUnitOfMeasure">unit of measurement</see>.
/// </summary>
/// <remarks>
/// <para>
/// ISO 19103:2015 §C.4 defines a parallel set of <c>UnitOfMeasure</c> subtypes such as <c>UomLength</c> and
/// <c>UomAngle</c>. The .NET binding does not materialize those subtypes as separate interfaces.
/// The kind of quantity is given by <see cref="IUnitOfMeasure.Kind"/> instead, and each member of this enumeration
/// is mapped to the ISO 19103:2015 subtype it stands for. ISO 19103:2024 defines only the base types.
/// </para>
/// <para>
/// GeoAPI departure (.NET profile): this enumeration is not defined by ISO. <c>UomCurrency</c> has no member,
/// because currency is not considered a unit of measurement in GeoAPI.
/// <c>UomVelocity</c> has no member either, because GeoAPI currently uses units only with scalar values
/// (speed is the scalar case); it may be added if vector values come into scope.
/// </para>
/// <para>
/// No member has the value 0, so <c>default(UnitKind)</c> is not a valid kind:
/// a kind that was forgotten is detected by <see cref="System.Enum.IsDefined{TEnum}(TEnum)"/>
/// instead of being silently taken as <see cref="Other"/>.
/// </para>
/// </remarks>
public enum UnitKind
{
    /// <summary>
    /// Length or distance, for example metre or foot.
    /// </summary>
    [Uml("UomLength", Specification.Iso19103)]
    Length = 1,

    /// <summary>
    /// Plane angle, for example radian or degree.
    /// </summary>
    [Uml("UomAngle", Specification.Iso19103)]
    Angle = 2,

    /// <summary>
    /// Dimensionless scale factor or ratio, for example unity or parts per million.
    /// </summary>
    [Uml("UomScale", Specification.Iso19103)]
    Scale = 3,

    /// <summary>
    /// Time duration, for example second or day.
    /// </summary>
    [Uml("UomTime", Specification.Iso19103)]
    Time = 4,

    /// <summary>
    /// Area, for example square metre.
    /// </summary>
    [Uml("UomArea", Specification.Iso19103)]
    Area = 5,

    /// <summary>
    /// Volume, for example cubic metre.
    /// </summary>
    [Uml("UomVolume", Specification.Iso19103)]
    Volume = 6,

    /// <summary>
    /// Speed (magnitude only), for example metre per second.
    /// </summary>
    [Uml("UomSpeed", Specification.Iso19103)]
    Speed = 7,

    /// <summary>
    /// Linear acceleration, for example metre per second squared.
    /// </summary>
    [Uml("UomAcceleration", Specification.Iso19103)]
    Acceleration = 8,

    /// <summary>
    /// Angular speed or angular velocity, for example radian per second.
    /// </summary>
    [Uml("UomAngularSpeed", Specification.Iso19103)]
    AngularSpeed = 9,

    /// <summary>
    /// Angular acceleration, for example radian per second squared.
    /// </summary>
    [Uml("UomAngularAcceleration", Specification.Iso19103)]
    AngularAcceleration = 10,

    /// <summary>
    /// Weight, for example newton or kilogram-force.
    /// </summary>
    [Uml("UomWeight", Specification.Iso19103)]
    Weight = 11,

    /// <summary>
    /// A kind of quantity not listed in this enumeration.
    /// </summary>
    Other = 12,
}
