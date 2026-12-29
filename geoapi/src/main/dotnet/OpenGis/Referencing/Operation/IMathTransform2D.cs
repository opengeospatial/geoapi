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
/// Transforms two-dimensional coordinate points.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="ICoordinateOperation.MathTransform"/> may be an instance of this interface when source and target
/// coordinate systems are both two-dimensional. This interface adds simple methods transforming a point
/// without the overhead of creating positions or arrays.
/// </para>
/// <para>
/// <b>Departure from OGC 01-009 (extension):</b> this interface is not part of the OGC specification.
/// In Java, it exists for integration with the Java2D library. The .NET base class library has no equivalent
/// in double precision, so points are represented by pairs of numbers and the transformation of shapes is omitted.
/// </para>
/// </remarks>
public interface IMathTransform2D : IMathTransform
{
    /// <summary>
    /// Gets the number of dimensions of input points, which is always 2.
    /// </summary>
    int IMathTransform.SourceDimensions => 2;

    /// <summary>
    /// Gets the number of dimensions of output points, which is always 2.
    /// </summary>
    int IMathTransform.TargetDimensions => 2;

    /// <summary>
    /// Transforms the specified point.
    /// </summary>
    /// <param name="x">The first coordinate of the point to transform.</param>
    /// <param name="y">The second coordinate of the point to transform.</param>
    /// <returns>The first and second coordinates of the transformed point.</returns>
    /// <exception cref="TransformException">The point cannot be transformed.</exception>
    (double X, double Y) Transform(double x, double y);

    /// <summary>
    /// Returns the derivative of this transform at a point. The derivative is the matrix
    /// of the non-translating portion of the approximate affine map at the point.
    /// </summary>
    /// <param name="x">The first coordinate of the point where to evaluate the derivative.</param>
    /// <param name="y">The second coordinate of the point where to evaluate the derivative.</param>
    /// <returns>The derivative at the specified point as a 2×2 matrix. This method never returns an internal object:
    /// changing the matrix will not change the state of this math transform.</returns>
    /// <exception cref="TransformException">The derivative cannot be evaluated at the specified point.</exception>
    IMatrix Derivative(double x, double y);

    /// <summary>
    /// Returns the inverse transform of this object. The default implementation returns this instance
    /// if this transform is identity, or throws <see cref="NoninvertibleTransformException"/> otherwise.
    /// </summary>
    /// <returns>The inverse transform.</returns>
    /// <exception cref="NoninvertibleTransformException">The transform cannot be inverted.</exception>
    new IMathTransform2D Inverse() => IsIdentity ? this : throw new NoninvertibleTransformException();

    /// <inheritdoc/>
    IMathTransform IMathTransform.Inverse() => Inverse();
}
