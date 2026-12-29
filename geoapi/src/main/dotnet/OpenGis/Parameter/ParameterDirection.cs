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

namespace OpenGis.Parameter;

/// <summary>
/// Whether a parameter is an input to the service, an output or both.
/// </summary>
[Uml("SV_ParameterDirection", Specification.Iso19115)]
public enum ParameterDirection
{
    /// <summary>
    /// The parameter is an input parameter to the service instance.
    /// </summary>
    [Uml("in", Obligation.Conditional, Specification.Iso19115)]
    In,

    /// <summary>
    /// The parameter is an output parameter to the service instance.
    /// </summary>
    [Uml("out", Obligation.Conditional, Specification.Iso19115)]
    Out,

    /// <summary>
    /// The parameter is both an input and output parameter to the service instance.
    /// </summary>
    [Uml("in/out", Obligation.Conditional, Specification.Iso19115)]
    InOut,
}
