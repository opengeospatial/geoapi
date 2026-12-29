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
/// A single parameter value with a type known at compile time.
/// </summary>
/// <remarks>
/// If <typeparamref name="T"/> is a value type such as <see cref="double"/>, then <see cref="Value"/> cannot express
/// the absence of value. In that case, implementations should also implement <see cref="IParameterValue.Value"/>
/// explicitly and give <see langword="null"/> when no value has been set and there is no default value.
/// </remarks>
/// <typeparam name="T">The type of parameter values.</typeparam>
/// <seealso cref="IParameterDescriptor{T}"/>
public interface IParameterValue<out T> : IParameterValue
{
    /// <summary>
    /// Gets the abstract definition of this parameter value.
    /// </summary>
    [Uml("parameter", Obligation.Mandatory, Specification.Iso19111)]
    new IParameterDescriptor<T> Descriptor { get; }

    /// <inheritdoc/>
    IParameterDescriptor IParameterValue.Descriptor => Descriptor;

    /// <summary>
    /// Gets the parameter value. If no value has been set, then this property gives the
    /// <see cref="IParameterDescriptor.DefaultValue">default value</see>,
    /// or the default of <typeparamref name="T"/> if there is none.
    /// </summary>
    new T? Value { get; }

    /// <inheritdoc/>
    object? IParameterValue.Value => Value;

    /// <summary>
    /// Returns a copy of this parameter value.
    /// </summary>
    /// <returns>A copy of this parameter value.</returns>
    new IParameterValue<T> Clone();

    /// <inheritdoc/>
    IParameterValue IParameterValue.Clone() => Clone();
}
