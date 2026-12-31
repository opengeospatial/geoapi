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
using System;
using System.Collections.Generic;
using OpenGis.Annotation;
using OpenGis.Metadata;

namespace OpenGis.Parameter;

/// <summary>
/// A group of related parameter values.
/// </summary>
/// <remarks>
/// <para>
/// The same group can be repeated more than once in a coordinate operation or higher level group, if those instances
/// contain different values of one or more <see cref="IParameterValue"/> which suitably distinguish among those groups.
/// </para>
/// <para>
/// The members adapted from the ISO 19111 standard are <see cref="Descriptor"/> and <see cref="Values"/>.
/// Other members (except <see cref="Clone"/>) are convenience methods:
/// </para>
/// <list type="bullet">
///   <item><see cref="GetParameter"/> searches for a single parameter value of the given name.</item>
///   <item><see cref="GetGroups"/> searches for all groups of the given name.</item>
///   <item><see cref="AddGroup"/> creates a new subgroup and adds it to the list of subgroups.</item>
/// </list>
/// <para>
/// There is no method returning a list of parameter values for a given name, because the ISO 19111 standard fixes the
/// <see cref="IGeneralParameterDescriptor.MaximumOccurs">maximum occurrence</see> of single parameters to 1.
/// </para>
/// </remarks>
/// <seealso cref="IParameterDescriptorGroup"/>
/// <seealso cref="IParameterValue"/>
[Uml("ParameterValueGroup", Specification.Iso19111)]
public interface IParameterValueGroup : IGeneralParameterValue
{
    /// <summary>
    /// Gets the abstract definition of this group of parameters.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (rename):</b> the ISO name is <c>group</c>. GeoAPI uses "Descriptor" instead in order
    /// to specialize the property of the parent interface. In addition, that name makes more apparent
    /// that this property is an abstract definition of parameters, not their actual values.
    /// </remarks>
    [Uml("group", Obligation.Mandatory, Specification.Iso19111)]
    new IParameterDescriptorGroup Descriptor { get; }

    /// <inheritdoc/>
    IGeneralParameterDescriptor IGeneralParameterValue.Descriptor => Descriptor;

    /// <summary>
    /// Gets all values in this group. Values added to this group by <see cref="GetParameter"/>
    /// or <see cref="AddGroup"/> shall be reflected in this list.
    /// </summary>
    [Uml("parameterValue", Obligation.Mandatory, Specification.Iso19111)]
    IReadOnlyList<IGeneralParameterValue> Values { get; }

    /// <summary>
    /// Returns the value in this group for the specified <see cref="IIdentifier.Code">identifier code</see>.
    /// </summary>
    /// <remarks>
    /// <para>This method performs the following choice:</para>
    /// <list type="bullet">
    ///   <item>If this group contains a parameter value of the given name, then that parameter is returned.</item>
    ///   <item>Otherwise if a <see cref="IParameterDescriptorGroup.GetDescriptor">descriptor</see> of the given name
    ///     exists, then a new parameter value is <see cref="IParameterDescriptor.CreateValue">created</see>,
    ///     added to this group and returned.</item>
    ///   <item>Otherwise a <see cref="ParameterNotFoundException"/> is thrown.</item>
    /// </list>
    /// <para>
    /// This method does not search recursively in subgroups, because more than one subgroup may exist for the same
    /// descriptor. Users have to <see cref="GetGroups">query all subgroups</see> and select explicitly
    /// the appropriate one to use.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (ease of use):</b> this method is not part of the ISO specification.
    /// It has been added in an attempt to make this interface easier to use.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// double northing = group.GetParameter("False northing").DoubleValue();
    /// group.GetParameter("False easting").SetValue(500000.0);
    /// </code>
    /// </example>
    /// <param name="name">The case insensitive identifier code of the parameter to search for.</param>
    /// <returns>The parameter value for the given identifier code.</returns>
    /// <exception cref="ParameterNotFoundException">There is no parameter value
    /// for the given identifier code.</exception>
    IParameterValue GetParameter(string name);

    /// <summary>
    /// Returns all subgroups with the specified name, in the order they were added
    /// by calls to <see cref="AddGroup"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This method does not create new groups: if the requested group is optional (i.e. if
    /// <see cref="IGeneralParameterDescriptor.MinimumOccurs"/> is 0) and no value was defined previously,
    /// then this method returns an empty list.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (ease of use):</b> this method is not part of the ISO specification.
    /// </para>
    /// </remarks>
    /// <param name="name">The case insensitive <see cref="IIdentifier.Code">identifier code</see>
    /// of the parameter group to search for.</param>
    /// <returns>All parameter groups for the given identifier code, in insertion order.</returns>
    /// <exception cref="ParameterNotFoundException">No descriptor was found for the given name.</exception>
    IReadOnlyList<IParameterValueGroup> GetGroups(string name);

    /// <summary>
    /// Creates a new subgroup of the specified name, and adds it to the list of subgroups.
    /// The specified name shall be the <see cref="IIdentifier.Code">identifier code</see> of a
    /// <see cref="IParameterDescriptorGroup">descriptor group</see> which is a child of this group.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (ease of use):</b> this method is not part of the ISO specification.
    /// </remarks>
    /// <param name="name">The case insensitive identifier code of the parameter group to create.</param>
    /// <returns>A newly created parameter group for the given identifier code.</returns>
    /// <exception cref="ParameterNotFoundException">No descriptor was found for the given name.</exception>
    /// <exception cref="InvalidParameterCardinalityException">This parameter group already contains the
    /// <see cref="IGeneralParameterDescriptor.MaximumOccurs">maximum number of occurrences</see>
    /// of subgroups of the given name.</exception>
    /// <exception cref="InvalidOperationException">The group cannot be added for another reason.</exception>
    IParameterValueGroup AddGroup(string name);

    /// <summary>
    /// Returns a copy of this group of parameter values.
    /// Included parameter values and subgroups are cloned recursively.
    /// </summary>
    /// <returns>A copy of this group of parameter values.</returns>
    new IParameterValueGroup Clone();

    /// <inheritdoc/>
    IGeneralParameterValue IGeneralParameterValue.Clone() => Clone();
}
