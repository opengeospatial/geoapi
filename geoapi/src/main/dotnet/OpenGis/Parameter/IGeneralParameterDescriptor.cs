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
using OpenGis.Metadata;
using OpenGis.Referencing;
using OpenGis.Util;

namespace OpenGis.Parameter;

/// <summary>
/// Abstract definition of a parameter or group of parameters used by an operation method.
/// </summary>
/// <remarks>
/// <para>
/// This interface combines information provided by Referencing by Coordinates (ISO 19111), Service Metadata
/// (ISO 19115), Data Quality (ISO 19157), filter encoding (ISO 19143) and Web Processing Services (WPS) standards.
/// The main properties and their mapping to other standards are:
/// </para>
/// <list type="table">
///   <listheader><term>Property</term><description>Equivalent in other standards</description></listheader>
///   <item><term><see cref="IIdentifiedObject.Name"/></term>
///     <description><c>name</c> in ISO 19111, 19115, 19157 and 19143; <c>Identifier</c> in WPS.</description></item>
///   <item><term><see cref="IIdentifiedObject.Aliases"/></term>
///     <description><c>alias</c> in ISO 19111.</description></item>
///   <item><term><see cref="IIdentifiedObject.Identifiers"/></term>
///     <description><c>identifier</c> in ISO 19111. Optional, contrarily to the name which is mandatory.</description></item>
///   <item><term><see cref="IIdentifier.Description"/> of the name</term>
///     <description><c>definition</c> in ISO 19157. Should be a short sentence.</description></item>
///   <item><term><see cref="Description"/></term>
///     <description><c>description</c> in ISO 19115 and 19157; <c>Abstract</c> in WPS.
///     Explanation more detailed than the definition.</description></item>
///   <item><term><see cref="IIdentifiedObject.Remarks"/></term>
///     <description><c>remarks</c> in ISO 19111.</description></item>
///   <item><term><see cref="IParameterDescriptor.ValueType"/></term>
///     <description><c>valueType</c> in ISO 19157; <c>type</c> in ISO 19143.</description></item>
///   <item><term><see cref="Direction"/></term>
///     <description><c>direction</c> in ISO 19115; <c>Input</c> or <c>Output</c> structure in WPS.</description></item>
///   <item><term><see cref="MinimumOccurs"/></term>
///     <description><c>minimumOccurs</c> in ISO 19111; <c>optionality</c> = (minimumOccurs &gt; 0) in ISO 19115;
///     <c>MinOccurs</c> in WPS.</description></item>
///   <item><term><see cref="MaximumOccurs"/></term>
///     <description><c>maximumOccurs</c> in ISO 19111; <c>repeatability</c> = (maximumOccurs &gt; 1) in ISO 19115;
///     <c>MaxOccurs</c> in WPS.</description></item>
/// </list>
/// <para>
/// ISO 19115 defines the <c>name</c> property as a member name instead of an identifier. The suggested mapping is
/// the scope of the member name to <see cref="IIdentifier.CodeSpace"/>, the member name itself to
/// <see cref="IIdentifier.Code"/>, and its attribute type to <see cref="IParameterDescriptor.ValueType"/>.
/// </para>
/// <para>
/// <b>Departure from ISO 19111 (rename):</b> GeoAPI uses a name which contains the "Descriptor" word
/// to emphasize that this type only describes the parameters, without providing values.
/// </para>
/// </remarks>
/// <seealso cref="IGeneralParameterValue"/>
[Classifier(Stereotype.Abstract)]
[Uml("GeneralOperationParameter", Specification.Iso19111)]
public interface IGeneralParameterDescriptor : IIdentifiedObject
{
    /// <summary>
    /// Gets whether the parameter is an input to the service, an output or both.
    /// This information applies mostly to service metadata.
    /// The default value is <see cref="ParameterDirection.In"/>.
    /// </summary>
    [Uml("SV_Parameter.direction", Obligation.Mandatory, Specification.Iso19115)]
    ParameterDirection Direction => ParameterDirection.In;

    /// <summary>
    /// Gets a narrative explanation of the role of this parameter, or <see langword="null"/> if none.
    /// </summary>
    [Uml("SV_Parameter.description", Obligation.Optional, Specification.Iso19115)]
    IInternationalString? Description => null;

    /// <summary>
    /// Gets the minimum number of times that values for this parameter or parameter group are required.
    /// The default value is 1. A value of 0 means an optional parameter.
    /// </summary>
    [Uml("OperationParameterGroup.minimumOccurs", Obligation.Optional, Specification.Iso19111)]
    int MinimumOccurs => 1;

    /// <summary>
    /// Gets the maximum number of times that values for this parameter or parameter group can be included,
    /// or <see cref="int.MaxValue"/> if there is no limit.
    /// The default value is 1. A value greater than 1 means a repeatable parameter.
    /// </summary>
    /// <remarks>
    /// <para>
    /// For an <see cref="IParameterDescriptor"/> describing a parameter of an operation method, the value shall be 1.
    /// For an <see cref="IParameterDescriptorGroup"/>, or for a parameter used in the context of service metadata,
    /// the value may vary.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (generalization):</b> moved up from the parameter group to this parent interface,
    /// for parallelism with <see cref="MinimumOccurs"/>.
    /// </para>
    /// </remarks>
    [Uml("OperationParameterGroup.maximumOccurs", Obligation.Optional, Specification.Iso19111)]
    int MaximumOccurs => 1;

    /// <summary>
    /// Creates a new parameter value or group initialized with the default value(s).
    /// The <see cref="IGeneralParameterValue.Descriptor"/> of the created parameter value(s) will be this object.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (extension):</b> this method is not part of the ISO specification.
    /// It is provided in GeoAPI as a kind of factory method.
    /// </remarks>
    /// <returns>A new parameter initialized to its default value.</returns>
    IGeneralParameterValue CreateValue();
}
