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
using OpenGis.Coordinate;
using OpenGis.Geometry;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// Transforms multi-dimensional coordinate points. A math transform is an object that actually does the work of
/// applying a <see cref="IFormula">formula</see> to coordinate values.
/// </summary>
/// <remarks>
/// <para>
/// The math transform does not know or care how the coordinates relate to positions in the real world.
/// For example, if an affine transform scales <c>z</c> values by a factor of 1000, then it could be converting
/// metres into millimetres, or it could be converting kilometres into metres.
/// </para>
/// <para>
/// Because they have low semantic value (but high mathematical value), math transforms can be used in applications
/// that have nothing to do with GIS coordinates. For example, a math transform could be used to map color coordinates
/// between different color spaces.
/// </para>
/// <para>
/// When used for coordinate operations, this interface transforms coordinate values for a point given in the
/// <see cref="ICoordinateOperation.SourceCrs">source coordinate reference system</see> to coordinate values for the same
/// point in the <see cref="ICoordinateOperation.TargetCrs">target coordinate reference system</see>.
/// In a <see cref="IConversion">conversion</see>, the transformation is accurate to within the limitations of the
/// computer making the calculations. In a <see cref="ITransformation">transformation</see>, where some of the
/// operational parameters are derived from observations, the transformation is accurate to within the limitations of
/// those observations. If a client application wishes to query the source and target coordinate reference systems of an
/// operation, then it should keep hold of the <see cref="ICoordinateOperation"/> instance, and use the contained math
/// transform whenever it wishes to perform a transform.
/// </para>
/// </remarks>
/// <seealso cref="IMathTransformFactory"/>
/// <seealso cref="ICoordinateOperation.MathTransform"/>
[Uml("CT_MathTransform", Specification.Ogc01009)]
public interface IMathTransform
{
    /// <summary>
    /// Gets the number of dimensions of input points.
    /// </summary>
    [Uml("getDimSource", Obligation.Mandatory, Specification.Ogc01009)]
    int SourceDimensions { get; }

    /// <summary>
    /// Gets the number of dimensions of output points.
    /// </summary>
    [Uml("getDimTarget", Obligation.Mandatory, Specification.Ogc01009)]
    int TargetDimensions { get; }

    /// <summary>
    /// Transforms the specified position and stores the result in <paramref name="target"/>.
    /// If <paramref name="target"/> is <see langword="null"/>, a new position is created for storing the result.
    /// In either case, the position which contains the transformed point is returned for convenience.
    /// If <paramref name="source"/> and <paramref name="target"/> are the same object,
    /// the input position is correctly overwritten with the transformed point.
    /// </summary>
    /// <param name="source">The position to be transformed.</param>
    /// <param name="target">The position that stores the result, or <see langword="null"/>.</param>
    /// <returns><paramref name="target"/>, or a newly created position if <paramref name="target"/> was null.</returns>
    /// <exception cref="MismatchedDimensionException">A position does not have the expected dimension.</exception>
    /// <exception cref="TransformException">The point cannot be transformed.</exception>
    [Uml("transform", Obligation.Mandatory, Specification.Ogc01009)]
    IDirectPosition Transform(IDirectPosition source, IDirectPosition? target);

    /// <summary>
    /// Transforms a sequence of coordinate tuples.
    /// This method is provided for efficiently transforming many points.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The spans contain packed coordinate tuples. For example, if the source dimension is 3, then the coordinates
    /// will be packed in this order: (x₀, y₀, z₀, x₁, y₁, z₁, …).
    /// The number of tuples to transform is the length of <paramref name="source"/> divided by
    /// <see cref="SourceDimensions"/>. The two spans may be the same memory or may overlap: the result
    /// shall be as if the source was copied before the transformation.
    /// </para>
    /// <para>
    /// If a point cannot be transformed, some implementations may stop at the first failure, while some other
    /// implementations may fill the untransformable points with <see cref="double.NaN"/> values, continue and throw the
    /// exception only at the end. Implementations that fall in the latter case should set
    /// <see cref="TransformException.LastCompletedTransform"/> to this instance.
    /// </para>
    /// </remarks>
    /// <param name="source">The source coordinate tuples.</param>
    /// <param name="target">Where to store the transformed coordinate tuples. May be longer than necessary.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="source"/> is not a multiple of the number of
    /// source dimensions, or <paramref name="target"/> is too short.</exception>
    /// <exception cref="TransformException">A point cannot be transformed.</exception>
    [Uml("transformList", Obligation.Mandatory, Specification.Ogc01009)]
    void Transform(ReadOnlySpan<double> source, Span<double> target);

    /// <summary>
    /// Returns the derivative of this transform at a point.
    /// The derivative is the matrix of the non-translating portion of the approximate affine map at the point.
    /// </summary>
    /// <remarks>
    /// The matrix has <see cref="TargetDimensions"/> rows and <see cref="SourceDimensions"/> columns.
    /// The elements in column <em>m</em> form a vector in the output space which is parallel to the displacement
    /// caused by a small change in the <em>m</em>'th coordinate in the input space. In other words, the product
    /// of this matrix with a small displacement in the input space is the displacement in the output space.
    /// </remarks>
    /// <param name="point">The position where to evaluate the derivative. A null value is accepted only if the derivative
    /// is the same everywhere. For example, affine transforms accept null values since they produce identical
    /// derivatives no matter the coordinate values. But most map projections will require a non-null value.</param>
    /// <returns>The derivative at the specified point. This method never returns an internal object:
    /// changing the matrix will not change the state of this math transform.</returns>
    /// <exception cref="ArgumentNullException">The derivative depends on coordinates
    /// and <paramref name="point"/> is null.</exception>
    /// <exception cref="MismatchedDimensionException">The position does not have the expected dimension.</exception>
    /// <exception cref="TransformException">The derivative cannot be evaluated at the specified point.</exception>
    [Uml("derivative", Obligation.Mandatory, Specification.Ogc01009)]
    IMatrix Derivative(IDirectPosition? point);

    /// <summary>
    /// Returns the inverse transform of this object.
    /// </summary>
    /// <remarks>
    /// The target of the inverse transform is the source of the original, and conversely. Using the original transform
    /// followed by the inverse transform will result in an identity map on the source coordinate space, when allowances
    /// for error are made. This method may fail if the transform is not one to one. However, all cartographic projections
    /// should succeed. The default implementation returns this instance if this transform is identity,
    /// or throws <see cref="NoninvertibleTransformException"/> otherwise.
    /// </remarks>
    /// <returns>The inverse transform.</returns>
    /// <exception cref="NoninvertibleTransformException">The transform cannot be inverted.</exception>
    [Uml("inverse", Obligation.Mandatory, Specification.Ogc01009)]
    IMathTransform Inverse() => IsIdentity ? this : throw new NoninvertibleTransformException();

    /// <summary>
    /// Gets whether this transform does not move any points.
    /// </summary>
    [Uml("isIdentity", Obligation.Mandatory, Specification.Ogc01009)]
    bool IsIdentity { get; }

    /// <summary>
    /// Returns a <i>Well-Known Text</i> (WKT) for this object.
    /// The WKT of math transforms is defined in <see cref="Specification.Ogc01009">OGC 01-009</see>.
    /// </summary>
    /// <remarks>
    /// This operation may fail if unsupported or if this instance contains elements that do not have
    /// a WKT representation. The default implementation always throws <see cref="NotSupportedException"/>.
    /// </remarks>
    /// <returns>The Well-Known Text (WKT) for this object.</returns>
    /// <exception cref="NotSupportedException">This object cannot be formatted as WKT.</exception>
    /// <seealso cref="IMathTransformFactory.CreateFromWkt"/>
    [Uml("getWKT", Obligation.Mandatory, Specification.Ogc01009)]
    string ToWkt() => throw new NotSupportedException();
}
