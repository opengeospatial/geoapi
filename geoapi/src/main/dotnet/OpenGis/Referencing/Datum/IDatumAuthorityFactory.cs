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

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Creates <see cref="IDatum">datum</see> objects using authority codes.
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
///   <item>For methods creating a sub-type of <see cref="IDatum"/>, delegate to
///     <see cref="CreateDatum"/> then check the returned object type.</item>
///   <item>For all other methods, throw an <see cref="UnimplementedServiceException"/> with a message
///     saying that the type or service is not supported.</item>
/// </list>
/// </remarks>
[Uml("CS_CoordinateSystemAuthorityFactory", Specification.Ogc01009)]
public interface IDatumAuthorityFactory : IAuthorityFactory
{
    /// <summary>
    /// Returns an ellipsoid from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The ellipsoid for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createEllipsoid", Obligation.Mandatory, Specification.Ogc01009)]
    IEllipsoid CreateEllipsoid(string code) =>
        throw new UnimplementedServiceException(this, typeof(IEllipsoid));

    /// <summary>
    /// Returns a prime meridian from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The prime meridian for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createPrimeMeridian", Obligation.Mandatory, Specification.Ogc01009)]
    IPrimeMeridian CreatePrimeMeridian(string code) =>
        throw new UnimplementedServiceException(this, typeof(IPrimeMeridian));

    /// <summary>
    /// Returns an arbitrary datum from a code.
    /// </summary>
    /// <remarks>
    /// If the datum type is known at compile time, then it is recommended to invoke the most precise method
    /// instead of this one. For example, it is usually better to invoke <see cref="CreateGeodeticDatum"/>
    /// if the requested object is known to be an <see cref="IGeodeticDatum"/> instance.
    /// </remarks>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The datum for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IDatum CreateDatum(string code) =>
        throw new UnimplementedServiceException(this, typeof(IDatum));

    /// <summary>
    /// Returns a geodetic reference frame from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The datum for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createHorizontalDatum", Obligation.Mandatory, Specification.Ogc01009)]
    IGeodeticDatum CreateGeodeticDatum(string code) =>
        Errors.CheckType<IGeodeticDatum>(this, code, CreateDatum(code));

    /// <summary>
    /// Returns a vertical datum from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The datum for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createVerticalDatum", Obligation.Mandatory, Specification.Ogc01009)]
    IVerticalDatum CreateVerticalDatum(string code) =>
        Errors.CheckType<IVerticalDatum>(this, code, CreateDatum(code));

    /// <summary>
    /// Returns a temporal datum from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The datum for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    ITemporalDatum CreateTemporalDatum(string code) =>
        Errors.CheckType<ITemporalDatum>(this, code, CreateDatum(code));

    /// <summary>
    /// Returns a parametric datum from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The datum for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IParametricDatum CreateParametricDatum(string code) =>
        Errors.CheckType<IParametricDatum>(this, code, CreateDatum(code));

    /// <summary>
    /// Returns an engineering datum from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The datum for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found,
    /// or is the code of another type of object.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IEngineeringDatum CreateEngineeringDatum(string code) =>
        Errors.CheckType<IEngineeringDatum>(this, code, CreateDatum(code));

    /// <summary>
    /// Returns a datum ensemble from a code.
    /// </summary>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The datum ensemble for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IDatumEnsemble<IDatum> CreateDatumEnsemble(string code) =>
        throw new UnimplementedServiceException(this, typeof(IDatumEnsemble<IDatum>));
}
