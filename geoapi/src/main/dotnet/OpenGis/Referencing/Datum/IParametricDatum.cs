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
using OpenGis.Parameter;

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Identification of a particular reference surface used as the origin of a parametric coordinate system.
/// The identification includes the frame position with respect to the Earth or other planet.
/// It may be a textual description and/or a set of parameters.
/// </summary>
/// <seealso cref="IDatumAuthorityFactory.CreateParametricDatum"/>
/// <seealso cref="IDatumFactory.CreateParametricDatum"/>
[Uml("ParametricDatum", Specification.Iso19111)]
public interface IParametricDatum : IDatum
{
    /// <summary>
    /// Gets the parameters used to define the parametric datum, or <see langword="null"/> if none.
    /// Each parameter can be a parameter value, an ordered sequence of values,
    /// or a reference to a file of parameter values that define a parametric datum.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (harmonization):</b> ISO 19111 defines a <c>DefiningParameter</c> class.
    /// GeoAPI retrofits it in the unified parameter framework.
    /// </remarks>
    [Uml("datumDefiningParameter", Obligation.Optional, Specification.Iso19111)]
    IParameterValueGroup? DatumDefiningParameter => null;
}
