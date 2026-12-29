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
using OpenGis.Util;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// Low level factory for creating <see cref="IMathTransform"/> instances.
/// </summary>
/// <remarks>
/// <para>
/// Many high level GIS applications will never need to use this factory directly;
/// they can use an <see cref="ICoordinateOperationFactory"/> instead.
/// However, this factory can be used directly by applications that wish to transform other types of coordinates
/// (e.g. color coordinates, or image pixel coordinates).
/// </para>
/// <para>
/// The math transform does not know or care how the coordinates relate to positions in the real world.
/// This lack of semantics makes implementing this factory significantly easier than it would be otherwise.
/// Since a math transform does not know what its source and target coordinate systems mean, it is not necessary
/// or desirable for a math transform object to keep information on its source and target coordinate systems.
/// </para>
/// </remarks>
[Uml("CT_MathTransformFactory", Specification.Ogc01009)]
public interface IMathTransformFactory : IFactory
{
    /// <summary>
    /// Returns the available methods for coordinate operations of the given type.
    /// For each element in this set, the operation method name should be a valid argument
    /// for <see cref="CreateBuilder"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The <paramref name="type"/> argument can be used for filtering the kind of operations described by the returned
    /// methods. The argument is usually (but not restricted to) one of the following types:
    /// </para>
    /// <list type="bullet">
    ///   <item><see cref="IConversion"/> for coordinate operations described by definitions
    ///     (including map projections).</item>
    ///   <item><see cref="ITransformation"/> for coordinate operations described by empirically
    ///     derived parameters.</item>
    ///   <item><see cref="IPointMotionOperation"/> for changes due to the motion of the point
    ///     between two coordinate epochs.</item>
    ///   <item><see cref="ISingleOperation"/> for all coordinate operations, regardless of their type.</item>
    /// </list>
    /// <para>
    /// The returned set may conservatively contain more methods than requested
    /// if this factory does not support filtering by the given type.
    /// </para>
    /// <para>
    /// <b>Departure from OGC 01-009 (extension):</b> this method has been added for providing a way
    /// to declare the capabilities of a math transform factory.
    /// </para>
    /// </remarks>
    /// <param name="type">The base type of the desired coordinate operations, or <see langword="null"/>
    /// for no filtering. Shall be <see cref="ISingleOperation"/> or a subtype.</param>
    /// <returns>The methods available in this factory for coordinate operations of the given type.</returns>
    /// <exception cref="ArgumentException"><paramref name="type"/> is not assignable
    /// to <see cref="ISingleOperation"/>.</exception>
    IReadOnlySet<IOperationMethod> GetAvailableMethods(Type? type);

    /// <summary>
    /// Creates a builder for a parameterized math transform using the specified operation method.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The <paramref name="method"/> argument should be the name or authority code of a method returned by
    /// <see cref="GetAvailableMethods"/>. A typical example is "Transverse Mercator" (EPSG:9807,
    /// <c>Transverse_Mercator</c> in OGC 01-009). While the use of authority codes is recommended, implementations
    /// should also accept method names when they are unambiguous (i.e., have exactly one match).
    /// This flexibility is for allowing the parsing of map projections in formats such as WKT version 1.
    /// </para>
    /// <para>
    /// <b>Departure from OGC 01-009 (extension):</b> this method has been added for facilitating the resolution of
    /// ambiguities in some situations such as west- or south-orientated map projections, and for thread-safety.
    /// </para>
    /// </remarks>
    /// <param name="method">The case insensitive name or identifier of the desired coordinate operation method.</param>
    /// <returns>A builder for a math transform implementing the formulas identified by the given method.</returns>
    /// <exception cref="NoSuchIdentifierException">There is no supported method
    /// for the given name or identifier.</exception>
    IMathTransformBuilder CreateBuilder(string method);

    /// <summary>
    /// Creates an affine transform from a matrix.
    /// </summary>
    /// <remarks>
    /// If the transform's input dimension is <em>M</em>, and output dimension is <em>N</em>, then the matrix has
    /// <em>N</em>+1 rows and <em>M</em>+1 columns. The +1 in the matrix dimensions allows the matrix to do a shift,
    /// as well as a rotation. The last column contains the coordinates of the moved origin.
    /// The last row contains 0 values, except the last column which is 1.
    /// </remarks>
    /// <param name="matrix">The matrix used to define the affine transform.</param>
    /// <returns>The affine transform.</returns>
    /// <exception cref="FactoryException">The transform creation failed.</exception>
    [Uml("createAffineTransform", Obligation.Mandatory, Specification.Ogc01009)]
    IMathTransform CreateAffineTransform(IMatrix matrix);

    /// <summary>
    /// Creates a matrix of the given size. Elements on the diagonal are set to 1 and all others to 0.
    /// </summary>
    /// <param name="rowCount">The number of rows.</param>
    /// <param name="columnCount">The number of columns.</param>
    /// <returns>A new matrix of the given size.</returns>
    /// <exception cref="FactoryException">The matrix creation failed.</exception>
    IMatrix CreateMatrix(int rowCount, int columnCount);

    /// <summary>
    /// Creates a transform by concatenating two existing transforms.
    /// A concatenated transform acts in the same way as applying two transforms, one after the other.
    /// </summary>
    /// <remarks>
    /// The dimension of the output space of the first transform must match the dimension of the input space
    /// in the second transform. For concatenating more than two transforms, this method can be called repeatedly.
    /// </remarks>
    /// <param name="transform1">The first transform to apply to points.</param>
    /// <param name="transform2">The second transform to apply to points.</param>
    /// <returns>The concatenated transform.</returns>
    /// <exception cref="FactoryException">The transform creation failed.</exception>
    [Uml("createConcatenatedTransform", Obligation.Mandatory, Specification.Ogc01009)]
    IMathTransform CreateConcatenatedTransform(IMathTransform transform1, IMathTransform transform2);

    /// <summary>
    /// Creates a transform which passes through a subset of coordinates to another transform.
    /// This allows transforms to operate on a subset of coordinates.
    /// </summary>
    /// <remarks>
    /// <para>
    /// For example, giving (latitude, longitude, height) coordinates, a pass through transform can convert
    /// the height values from meters to feet without affecting the (latitude, longitude) values.
    /// The returned transform will have the following number of dimensions:
    /// </para>
    /// <list type="bullet">
    ///   <item>Source: <paramref name="firstAffectedCoordinate"/> + source dimensions of the sub-transform
    ///     + <paramref name="numTrailingCoordinates"/>.</item>
    ///   <item>Target: <paramref name="firstAffectedCoordinate"/> + target dimensions of the sub-transform
    ///     + <paramref name="numTrailingCoordinates"/>.</item>
    /// </list>
    /// </remarks>
    /// <param name="firstAffectedCoordinate">The lowest index of the affected coordinates.</param>
    /// <param name="subTransform">The transform to use for affected coordinates.</param>
    /// <param name="numTrailingCoordinates">The number of trailing coordinates to pass through.</param>
    /// <returns>A pass through transform with the dimensions documented above.</returns>
    /// <exception cref="FactoryException">The transform creation failed.</exception>
    [Uml("createPassThroughTransform", Obligation.Mandatory, Specification.Ogc01009)]
    IMathTransform CreatePassThroughTransform(
        int firstAffectedCoordinate, IMathTransform subTransform, int numTrailingCoordinates);

    /// <summary>
    /// Creates a math transform object from a <i>Well-Known Text</i> (WKT).
    /// The WKT of math transforms is defined in <see cref="Specification.Ogc01009">OGC 01-009</see>.
    /// </summary>
    /// <param name="wkt">The math transform encoded in Well-Known Text format.</param>
    /// <returns>The math transform.</returns>
    /// <exception cref="FactoryException">The Well-Known Text cannot be parsed,
    /// or the math transform creation failed for some other reason.</exception>
    /// <seealso cref="IMathTransform.ToWkt"/>
    [Uml("createFromWKT", Obligation.Mandatory, Specification.Ogc01009)]
    IMathTransform CreateFromWkt(string wkt);
}
