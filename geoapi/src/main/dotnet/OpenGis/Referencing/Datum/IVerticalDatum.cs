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

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Identification of a particular reference level surface used as a zero-height surface.
/// The description includes its position with respect to the planet for any of the height
/// types recognized by the ISO 19111 standard.
/// </summary>
/// <remarks>
/// There are several types of vertical reference frames, and each may place constraints on the
/// <see cref="ICoordinateSystemAxis">coordinate axis</see> with which it is combined to create a vertical CRS.
/// </remarks>
/// <seealso cref="IDatumAuthorityFactory.CreateVerticalDatum"/>
/// <seealso cref="IDatumFactory.CreateVerticalDatum"/>
[Uml("VerticalReferenceFrame", Specification.Iso19111)]
public interface IVerticalDatum : IDatum
{
    /// <summary>
    /// Gets the method through which this vertical reference frame is realized,
    /// or <see langword="null"/> if unspecified.
    /// </summary>
    [Uml("realizationMethod", Obligation.Optional, Specification.Iso19111)]
    RealizationMethod? RealizationMethod => null;
}
