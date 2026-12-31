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
/// Abstract parameter value or group of parameter values.
/// </summary>
/// <seealso cref="IGeneralParameterDescriptor"/>
[Classifier(Stereotype.Abstract)]
[Uml("GeneralParameterValue", Specification.Iso19111)]
public interface IGeneralParameterValue
{
    /// <summary>
    /// Gets the abstract definition of this parameter or group of parameters.
    /// </summary>
    [Uml("parameter", Obligation.Mandatory, Specification.Iso19111)]
    IGeneralParameterDescriptor Descriptor { get; }

    /// <summary>
    /// Returns a copy of this parameter value or group.
    /// </summary>
    /// <returns>A copy of this parameter value or group.</returns>
    IGeneralParameterValue Clone();
}
