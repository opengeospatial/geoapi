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
using OpenGis.Util.Measure;

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Definition of the origin from which longitude values are determined.
/// Most geodetic reference frames use Greenwich as their prime meridian.
/// </summary>
/// <seealso cref="IDatumAuthorityFactory.CreatePrimeMeridian"/>
/// <seealso cref="IDatumFactory.CreatePrimeMeridian"/>
[Uml("PrimeMeridian", Specification.Iso19111)]
public interface IPrimeMeridian : IIdentifiedObject
{
    /// <summary>
    /// Gets the longitude of the prime meridian measured from the internationally-recognized reference meridian,
    /// positive eastward, in <see cref="AngularUnit">angular unit</see>.
    /// If the meridian name is "Greenwich", then this value shall be zero.
    /// </summary>
    [Uml("greenwichLongitude", Obligation.Mandatory, Specification.Iso19111)]
    double GreenwichLongitude { get; }

    /// <summary>
    /// Gets the angular unit of the Greenwich longitude.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (historic):</b> this attribute is inherited from an older OGC specification.
    /// In ISO 19111, <c>greenwichLongitude</c> is a property of type <c>Angle</c> rather than a number,
    /// and the unit of measure is part of the angle value.
    /// </remarks>
    [Uml("getAngularUnit", Obligation.Mandatory, Specification.Ogc01009)]
    IUnitOfMeasure AngularUnit { get; }
}
