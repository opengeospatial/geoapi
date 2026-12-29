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
using OpenGis.Annotation;

namespace OpenGis.Parameter;

/// <summary>
/// The definition of a parameter with a type of values known at compile time.
/// </summary>
/// <remarks>
/// The default value, the minimum, the maximum and the valid values are available only in the
/// <see cref="IParameterDescriptor"/> parent interface, because their absence could not be expressed
/// if <typeparamref name="T"/> is a value type such as <see cref="double"/>.
/// </remarks>
/// <typeparam name="T">The type of parameter values.</typeparam>
/// <seealso cref="IParameterValue{T}"/>
public interface IParameterDescriptor<out T> : IParameterDescriptor
{
    /// <summary>
    /// Gets the .NET type of parameter values. This is <typeparamref name="T"/> by default.
    /// </summary>
    [Uml("GC_ParameterInfo.type", Obligation.Mandatory, Specification.Ogc01004)]
    Type IParameterDescriptor.ValueClass => typeof(T);

    /// <summary>
    /// Creates a new parameter value initialized with the <see cref="IParameterDescriptor.DefaultValue">default
    /// value</see>. While not a requirement, the <see cref="IParameterValue{T}.Descriptor"/> of the created
    /// parameter value will typically be this instance.
    /// </summary>
    /// <returns>A new parameter value initialized to the default value.</returns>
    new IParameterValue<T> CreateValue();

    /// <inheritdoc/>
    IParameterValue IParameterDescriptor.CreateValue() => CreateValue();
}
