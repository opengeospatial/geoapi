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
namespace OpenGis.Referencing.Operation;

/// <summary>
/// Transforms one-dimensional coordinate points.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="ICoordinateOperation.MathTransform"/> may be an instance of this interface when source and target
/// coordinate systems are both one-dimensional. This interface adds a simple method transforming a value
/// without the overhead of creating positions or arrays.
/// </para>
/// <para>
/// <b>Departure from OGC 01-009 (extension):</b> this interface is not part of the OGC specification. It has been added
/// because the 1D case provides opportunities for optimization.
/// </para>
/// </remarks>
public interface IMathTransform1D : IMathTransform
{
    /// <summary>
    /// Gets the number of dimensions of input points, which is always 1.
    /// </summary>
    int IMathTransform.SourceDimensions => 1;

    /// <summary>
    /// Gets the number of dimensions of output points, which is always 1.
    /// </summary>
    int IMathTransform.TargetDimensions => 1;

    /// <summary>
    /// Transforms the specified value.
    /// </summary>
    /// <param name="value">The value to transform.</param>
    /// <returns>The transformed value.</returns>
    /// <exception cref="TransformException">The value cannot be transformed.</exception>
    double Transform(double value);

    /// <summary>
    /// Returns the derivative of this function at a value. The derivative is the 1×1 matrix
    /// of the non-translating portion of the approximate affine map at the value.
    /// </summary>
    /// <param name="value">The value where to evaluate the derivative.</param>
    /// <returns>The derivative at the specified value.</returns>
    /// <exception cref="TransformException">The derivative cannot be evaluated at the specified value.</exception>
    double Derivative(double value);

    /// <summary>
    /// Returns the inverse transform of this object. The default implementation returns this instance
    /// if this transform is identity, or throws <see cref="NoninvertibleTransformException"/> otherwise.
    /// </summary>
    /// <returns>The inverse transform.</returns>
    /// <exception cref="NoninvertibleTransformException">The transform cannot be inverted.</exception>
    new IMathTransform1D Inverse() => IsIdentity ? this : throw new NoninvertibleTransformException();

    /// <inheritdoc/>
    IMathTransform IMathTransform.Inverse() => Inverse();
}
