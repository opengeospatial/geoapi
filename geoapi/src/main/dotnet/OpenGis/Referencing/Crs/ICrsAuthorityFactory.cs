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

namespace OpenGis.Referencing.Crs;

/// <summary>
/// Creates <see cref="ICoordinateReferenceSystem">coordinate reference systems</see> using authority codes.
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
///   <item>For methods creating a sub-type of <see cref="ICoordinateReferenceSystem"/>, delegate to
///     <see cref="CreateCoordinateReferenceSystem"/> then check the returned object type.</item>
///   <item>For all other methods, throw an <see cref="UnimplementedServiceException"/> with a message
///     saying that the type or service is not supported.</item>
/// </list>
/// </remarks>
[Uml("CS_CoordinateSystemAuthorityFactory", Specification.Ogc01009)]
public interface ICrsAuthorityFactory : IAuthorityFactory
{
    /// <summary>
    /// Returns an arbitrary coordinate reference system from a code.
    /// </summary>
    /// <remarks>
    /// This method is for advanced applications.
    /// The preferred interface for extracting a CRS is <see cref="IRegisterOperations"/>.
    /// If the coordinate reference system type is known at compile time, then it is recommended to invoke the most
    /// precise method instead of this one, for example <see cref="CreateGeographicCrs"/>.
    /// </remarks>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createHorizontalCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    ICoordinateReferenceSystem CreateCoordinateReferenceSystem(string code) =>
        throw new UnimplementedServiceException(this, typeof(ICoordinateReferenceSystem));

    /// <summary>
    /// Returns a geographic coordinate reference system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createGeographicCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    IGeographicCrs CreateGeographicCrs(string code) =>
        Errors.CheckType<IGeographicCrs>(this, code, CreateCoordinateReferenceSystem(code));

    /// <summary>
    /// Returns a geodetic (geographic or geocentric) coordinate reference system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IGeodeticCrs CreateGeodeticCrs(string code) =>
        Errors.CheckType<IGeodeticCrs>(this, code, CreateCoordinateReferenceSystem(code));

    /// <summary>
    /// Returns a vertical coordinate reference system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createVerticalCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    IVerticalCrs CreateVerticalCrs(string code) =>
        Errors.CheckType<IVerticalCrs>(this, code, CreateCoordinateReferenceSystem(code));

    /// <summary>
    /// Returns a temporal coordinate reference system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    ITemporalCrs CreateTemporalCrs(string code) =>
        Errors.CheckType<ITemporalCrs>(this, code, CreateCoordinateReferenceSystem(code));

    /// <summary>
    /// Returns a parametric coordinate reference system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IParametricCrs CreateParametricCrs(string code) =>
        Errors.CheckType<IParametricCrs>(this, code, CreateCoordinateReferenceSystem(code));

    /// <summary>
    /// Returns a compound coordinate reference system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createCompoundCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    ICompoundCrs CreateCompoundCrs(string code) =>
        Errors.CheckType<ICompoundCrs>(this, code, CreateCoordinateReferenceSystem(code));

    /// <summary>
    /// Returns an engineering coordinate reference system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IEngineeringCrs CreateEngineeringCrs(string code) =>
        Errors.CheckType<IEngineeringCrs>(this, code, CreateCoordinateReferenceSystem(code));

    /// <summary>
    /// Returns a derived coordinate reference system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IDerivedCrs CreateDerivedCrs(string code) =>
        Errors.CheckType<IDerivedCrs>(this, code, CreateCoordinateReferenceSystem(code));

    /// <summary>
    /// Returns a projected coordinate reference system from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The coordinate reference system for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createProjectedCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    IProjectedCrs CreateProjectedCrs(string code) =>
        Errors.CheckType<IProjectedCrs>(this, code, CreateCoordinateReferenceSystem(code));
}
