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
using OpenGis.Metadata;

namespace OpenGis.Parameter;

/// <summary>
/// The definition of a group of related parameters used by an operation method.
/// </summary>
/// <remarks>
/// <b>Departure from ISO 19111 (rename):</b> GeoAPI uses a name which contains the "Descriptor" word
/// to emphasize that this type only describes the parameters, without providing values.
/// </remarks>
/// <seealso cref="IParameterValueGroup"/>
/// <seealso cref="IParameterDescriptor"/>
[Uml("OperationParameterGroup", Specification.Iso19111)]
public interface IParameterDescriptorGroup : IGeneralParameterDescriptor
{
    /// <summary>
    /// Gets the parameter descriptors in this group.
    /// </summary>
    [Uml("parameter", Obligation.Mandatory, Specification.Iso19111)]
    IReadOnlyList<IGeneralParameterDescriptor> Descriptors { get; }

    /// <summary>
    /// Returns the parameter descriptor in this group for the specified identifier code.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (ease of use):</b> this method is not part of the ISO specification.
    /// It has been added in an attempt to make this interface easier to use.
    /// </remarks>
    /// <param name="name">The case insensitive <see cref="IIdentifier.Code">identifier code</see>
    /// of the parameter to search for.</param>
    /// <returns>The parameter for the given identifier code.</returns>
    /// <exception cref="ParameterNotFoundException">There is no parameter for the given identifier code.</exception>
    IGeneralParameterDescriptor GetDescriptor(string name);

    /// <summary>
    /// Creates a new parameter value group initialized with the default values.
    /// While not a requirement, the <see cref="IParameterValueGroup.Descriptor"/> of the created group
    /// will typically be this instance.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The number of parameter values included must be between the
    /// <see cref="IGeneralParameterDescriptor.MinimumOccurs">minimum</see> and
    /// <see cref="IGeneralParameterDescriptor.MaximumOccurs">maximum occurrences</see> required. For example:
    /// </para>
    /// <list type="bullet">
    ///   <item>For a parameter with multiplicity 1:*, a value will be included with the default value
    ///     (even if this default value is null).</item>
    ///   <item>For a parameter with multiplicity 0:*, no entry is required.
    ///     Parameter values may be created only as needed.</item>
    /// </list>
    /// <para>
    /// <b>Departure from ISO 19111 (extension):</b> this method is not part of the ISO specification.
    /// It is provided in GeoAPI as a kind of factory method.
    /// </para>
    /// </remarks>
    /// <returns>A new parameter group initialized to the default values.</returns>
    new IParameterValueGroup CreateValue();

    /// <inheritdoc/>
    IGeneralParameterValue IGeneralParameterDescriptor.CreateValue() => CreateValue();
}
