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
using OpenGis.Util;
using OpenGis.Util.Measure;

namespace OpenGis.Referencing.Cs;

/// <summary>
/// Creates <see cref="ICoordinateSystem">coordinate systems</see> using authority codes.
/// </summary>
/// <remarks>
/// <para>
/// External authorities are used to manage definitions of objects used in this interface.
/// The definitions of these objects are referenced using code strings.
/// A commonly used authority is the <a href="https://epsg.org">EPSG geodetic registry</a>.
/// </para>
/// <para>
/// <b>Default methods.</b> All <c>Create(…)</c> methods in this interface are optional.
/// If a method is not implemented, the default is:
/// </para>
/// <list type="bullet">
///   <item>For methods creating a sub-type of <see cref="ICoordinateSystem"/>, delegate to
///     <see cref="CreateCoordinateSystem"/> then check the returned object type.</item>
///   <item>For all other methods, throw an <see cref="UnimplementedServiceException"/> with a message
///     saying that the type or service is not supported.</item>
/// </list>
/// </remarks>
public interface ICsAuthorityFactory : IAuthorityFactory
{
    /// <summary>
    /// Returns a unit of measurement from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The unit for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("CS_CoordinateSystemAuthorityFactory.createLinearUnit, createAngularUnit", Obligation.Mandatory, Specification.Ogc01009)]
    IUnitOfMeasure CreateUnit(string code) =>
        throw new UnimplementedServiceException(this, typeof(IUnitOfMeasure));

    /// <summary>
    /// Returns a coordinate system axis from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The axis for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    ICoordinateSystemAxis CreateCoordinateSystemAxis(string code) =>
        throw new UnimplementedServiceException(this, typeof(ICoordinateSystemAxis));

    /// <summary>
    /// Returns an arbitrary coordinate system from a code.
    /// </summary>
    /// <remarks>
    /// If the coordinate system type is known at compile time, then it is recommended to invoke the most precise
    /// method instead of this one. For example, it is usually better to invoke <see cref="CreateCartesianCs"/>
    /// if the requested object is known to be an <see cref="ICartesianCs"/> instance.
    /// </remarks>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    ICoordinateSystem CreateCoordinateSystem(string code) =>
        throw new UnimplementedServiceException(this, typeof(ICoordinateSystem));

    /// <summary>
    /// Returns a Cartesian coordinate system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    ICartesianCs CreateCartesianCs(string code) =>
        Errors.CheckType<ICartesianCs>(this, code, CreateCoordinateSystem(code));

    /// <summary>
    /// Returns a polar coordinate system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IPolarCs CreatePolarCs(string code) =>
        Errors.CheckType<IPolarCs>(this, code, CreateCoordinateSystem(code));

    /// <summary>
    /// Returns a cylindrical coordinate system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    ICylindricalCs CreateCylindricalCs(string code) =>
        Errors.CheckType<ICylindricalCs>(this, code, CreateCoordinateSystem(code));

    /// <summary>
    /// Returns a spherical coordinate system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    ISphericalCs CreateSphericalCs(string code) =>
        Errors.CheckType<ISphericalCs>(this, code, CreateCoordinateSystem(code));

    /// <summary>
    /// Returns an ellipsoidal coordinate system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IEllipsoidalCs CreateEllipsoidalCs(string code) =>
        Errors.CheckType<IEllipsoidalCs>(this, code, CreateCoordinateSystem(code));

    /// <summary>
    /// Returns a vertical coordinate system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IVerticalCs CreateVerticalCs(string code) =>
        Errors.CheckType<IVerticalCs>(this, code, CreateCoordinateSystem(code));

    /// <summary>
    /// Returns a temporal coordinate system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    ITemporalCs CreateTemporalCs(string code) =>
        Errors.CheckType<ITemporalCs>(this, code, CreateCoordinateSystem(code));

    /// <summary>
    /// Returns a parametric coordinate system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IParametricCs CreateParametricCs(string code) =>
        Errors.CheckType<IParametricCs>(this, code, CreateCoordinateSystem(code));
}
