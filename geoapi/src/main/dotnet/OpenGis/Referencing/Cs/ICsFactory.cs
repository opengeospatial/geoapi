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
using OpenGis.Util;
using OpenGis.Util.Measure;

namespace OpenGis.Referencing.Cs;

/// <summary>
/// Builds up complex coordinate systems from simpler objects or values.
/// </summary>
/// <remarks>
/// <para>
/// This factory allows applications to make coordinate systems that cannot be created by an
/// <see cref="ICsAuthorityFactory"/>. This factory is very flexible, whereas the authority factory is easier to use.
/// So <see cref="ICsAuthorityFactory"/> can be used to make "standard" coordinate systems,
/// and <see cref="ICsFactory"/> can be used to make "special" coordinate systems.
/// </para>
/// <para>
/// <b>Metadata.</b> All factory methods expect metadata as key-value pairs in a dictionary argument, followed by
/// one or more arguments of specific types. The standard keys are listed in <see cref="IObjectFactory"/>.
/// </para>
/// <para>
/// <b>Default methods.</b> All <c>Create(…)</c> methods in this interface are optional.
/// If a method is not implemented, the default is to throw an <see cref="UnimplementedServiceException"/>
/// with a message saying that the type or service is not supported.
/// </para>
/// </remarks>
public interface ICsFactory : IObjectFactory
{
    /// <summary>
    /// Creates a coordinate system axis from an abbreviation and a unit.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="abbreviation">The coordinate axis abbreviation.</param>
    /// <param name="direction">The axis direction.</param>
    /// <param name="unit">The coordinate axis unit. May be <see langword="null"/> only in the cases
    /// documented in <see cref="ICoordinateSystemAxis.Unit"/>.</param>
    /// <returns>The axis for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ICoordinateSystemAxis CreateCoordinateSystemAxis(
        IReadOnlyDictionary<string, object> properties,
        string abbreviation,
        AxisDirection direction,
        IUnitOfMeasure? unit) =>
        throw new UnimplementedServiceException(this, typeof(ICoordinateSystemAxis));

    /// <summary>
    /// Creates a two-dimensional Cartesian coordinate system from the given pair of axes.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ICartesianCs CreateCartesianCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1) =>
        throw new UnimplementedServiceException(this, typeof(ICartesianCs), "2D");

    /// <summary>
    /// Creates a three-dimensional Cartesian coordinate system from the given set of axes.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <param name="axis2">The third axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ICartesianCs CreateCartesianCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1,
        ICoordinateSystemAxis axis2) =>
        throw new UnimplementedServiceException(this, typeof(ICartesianCs), "3D");

    /// <summary>
    /// Creates a two-dimensional affine coordinate system from the given pair of axes.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IAffineCs CreateAffineCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1) =>
        throw new UnimplementedServiceException(this, typeof(IAffineCs), "2D");

    /// <summary>
    /// Creates a three-dimensional affine coordinate system from the given set of axes.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <param name="axis2">The third axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IAffineCs CreateAffineCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1,
        ICoordinateSystemAxis axis2) =>
        throw new UnimplementedServiceException(this, typeof(IAffineCs), "3D");

    /// <summary>
    /// Creates a polar coordinate system from the given pair of axes.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IPolarCs CreatePolarCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1) =>
        throw new UnimplementedServiceException(this, typeof(IPolarCs));

    /// <summary>
    /// Creates a cylindrical coordinate system from the given set of axes.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <param name="axis2">The third axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ICylindricalCs CreateCylindricalCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1,
        ICoordinateSystemAxis axis2) =>
        throw new UnimplementedServiceException(this, typeof(ICylindricalCs));

    /// <summary>
    /// Creates a spherical coordinate system without radius.
    /// The two axes shall use angular units.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ISphericalCs CreateSphericalCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1) =>
        throw new UnimplementedServiceException(this, typeof(ISphericalCs), "2D");

    /// <summary>
    /// Creates a spherical coordinate system from the given set of axes.
    /// Two axes shall use angular units and one axis shall use linear units.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <param name="axis2">The third axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ISphericalCs CreateSphericalCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1,
        ICoordinateSystemAxis axis2) =>
        throw new UnimplementedServiceException(this, typeof(ISphericalCs), "3D");

    /// <summary>
    /// Creates an ellipsoidal coordinate system without ellipsoidal height.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IEllipsoidalCs CreateEllipsoidalCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1) =>
        throw new UnimplementedServiceException(this, typeof(IEllipsoidalCs), "2D");

    /// <summary>
    /// Creates an ellipsoidal coordinate system with ellipsoidal height.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis0">The first axis.</param>
    /// <param name="axis1">The second axis.</param>
    /// <param name="axis2">The third axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IEllipsoidalCs CreateEllipsoidalCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis0,
        ICoordinateSystemAxis axis1,
        ICoordinateSystemAxis axis2) =>
        throw new UnimplementedServiceException(this, typeof(IEllipsoidalCs), "3D");

    /// <summary>
    /// Creates a vertical coordinate system.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis">The axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IVerticalCs CreateVerticalCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis) =>
        throw new UnimplementedServiceException(this, typeof(IVerticalCs));

    /// <summary>
    /// Creates a temporal coordinate system.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis">The axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ITemporalCs CreateTemporalCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis) =>
        throw new UnimplementedServiceException(this, typeof(ITemporalCs));

    /// <summary>
    /// Creates a parametric coordinate system.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis">The axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IParametricCs CreateParametricCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis) =>
        throw new UnimplementedServiceException(this, typeof(IParametricCs));

    /// <summary>
    /// Creates a linear coordinate system.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="axis">The axis.</param>
    /// <returns>The coordinate system for the given properties and axes.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ILinearCs CreateLinearCs(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateSystemAxis axis) =>
        throw new UnimplementedServiceException(this, typeof(ILinearCs));
}
