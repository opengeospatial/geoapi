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
using OpenGis.Referencing;
using OpenGis.Util;
using OpenGis.Util.Measure;

namespace OpenGis.Parameter;

/// <summary>
/// The definition of a parameter used by an operation method.
/// Most parameter values are numeric, but other types of parameter values are possible.
/// </summary>
/// <remarks>
/// <para>A parameter descriptor contains the following properties:</para>
/// <list type="bullet">
///   <item>The parameter <see cref="IIdentifiedObject.Name">name</see>.</item>
///   <item>The <see cref="ValueClass">class of values</see>. This is usually <see cref="double"/>, an array of
///     <see cref="double"/>, <see cref="int"/>, an array of <see cref="int"/>, <see cref="bool"/>,
///     <see cref="string"/> or <see cref="System.Uri"/>.</item>
///   <item>Whether this parameter is optional or mandatory. This is specified by the
///     <see cref="IGeneralParameterDescriptor.MinimumOccurs">minimum occurrences</see> number,
///     which can be 0 or 1 respectively.</item>
///   <item>The <see cref="DefaultValue">default value</see> and its <see cref="Unit">unit of measurement</see>.</item>
///   <item>The domain of values, as a <see cref="MinimumValue">minimum value</see>,
///     <see cref="MaximumValue">maximum value</see> or a set of <see cref="ValidValues">valid values</see>.</item>
/// </list>
/// <para>
/// This interface gives values as <see cref="object"/>, for the common case where the type is unknown at compile time.
/// The <see cref="IParameterDescriptor{T}"/> sub-interface can be used when the type is known.
/// </para>
/// <para>
/// <b>Departure from ISO 19111 (rename):</b> GeoAPI uses a name which contains the "Descriptor" word
/// to emphasize that this type only describes the parameters, without providing values.
/// </para>
/// </remarks>
/// <seealso cref="IParameterValue"/>
/// <seealso cref="IParameterDescriptorGroup"/>
[Uml("OperationParameter", Specification.Iso19111)]
public interface IParameterDescriptor : IGeneralParameterDescriptor
{
    /// <summary>
    /// Gets the name that describes the type of parameter values.
    /// </summary>
    /// <remarks>
    /// This is closely related to <see cref="ValueClass"/>. If the value class is a collection (for example a list
    /// or array), then this property is the type of the <em>elements</em> in the collection. Otherwise it is
    /// the value class mapped as documented in <see cref="ITypeName"/> or in an implementation-dependent way.
    /// This property is used for encoding parameters in XML or JSON documents,
    /// while <see cref="ValueClass"/> is used for programmatic purposes.
    /// </remarks>
    [Uml("DQM_Parameter.valueType", Obligation.Mandatory, Specification.Iso19157)]
    ITypeName ValueType { get; }

    /// <summary>
    /// Gets the .NET type of parameter values.
    /// </summary>
    /// <remarks>
    /// This is usually (but not restricted to) <see cref="bool"/>, <see cref="int"/>, <see cref="double"/>,
    /// <see cref="string"/> or <see cref="System.Uri"/> when the parameter contains a single value.
    /// If the parameter can contain multiple values, then the type may be an array or a collection.
    /// </remarks>
    [Uml("GC_ParameterInfo.type", Obligation.Mandatory, Specification.Ogc01004)]
    Type ValueClass { get; }

    /// <summary>
    /// Gets the set of allowed values when these are restricted to some finite set,
    /// or <see langword="null"/> if there is no such restriction.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The set usually contains code list or enumeration elements. It is not necessary to provide this property
    /// when all values from the code list or enumeration are allowed. Contrarily to other collections in GeoAPI,
    /// this property is <see langword="null"/> rather than empty when it does not apply.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (extension):</b> this property is not part of the ISO specification.
    /// It is provided as a complement of information.
    /// </para>
    /// </remarks>
    IReadOnlySet<object>? ValidValues => null;

    /// <summary>
    /// Gets the minimum parameter value (often a <see cref="double"/>), or <see langword="null"/>
    /// if there is no minimum value or if it is inappropriate for the <see cref="ValueClass">value class</see>.
    /// </summary>
    [Uml("GC_ParameterInfo.minimumValue", Obligation.Optional, Specification.Ogc01004)]
    IComparable? MinimumValue => null;

    /// <summary>
    /// Gets the maximum parameter value (often a <see cref="double"/>), or <see langword="null"/>
    /// if there is no maximum value or if it is inappropriate for the <see cref="ValueClass">value class</see>.
    /// </summary>
    [Uml("GC_ParameterInfo.maximumValue", Obligation.Optional, Specification.Ogc01004)]
    IComparable? MaximumValue => null;

    /// <summary>
    /// Gets the default value for the parameter, or <see langword="null"/> if none.
    /// If non-null, it shall be an instance of the <see cref="ValueClass">value class</see>.
    /// </summary>
    [Uml("GC_ParameterInfo.defaultValue", Obligation.Optional, Specification.Ogc01004)]
    object? DefaultValue => null;

    /// <summary>
    /// Gets the unit of measurement of the minimum, maximum and default values,
    /// or <see langword="null"/> if not applicable or unknown.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (extension):</b> this property is not part of the ISO specification.
    /// It is provided as a complement of information.
    /// </remarks>
    IUnitOfMeasure? Unit => null;

    /// <summary>
    /// Creates a new parameter value initialized with the <see cref="DefaultValue">default value</see>.
    /// While not a requirement, the <see cref="IParameterValue.Descriptor"/> of the created parameter value
    /// will typically be this instance.
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (extension):</b> this method is not part of the ISO specification.
    /// It is provided in GeoAPI as a kind of factory method.
    /// </remarks>
    /// <returns>A new parameter value initialized to the default value.</returns>
    new IParameterValue CreateValue();

    /// <inheritdoc/>
    IGeneralParameterValue IGeneralParameterDescriptor.CreateValue() => CreateValue();
}
