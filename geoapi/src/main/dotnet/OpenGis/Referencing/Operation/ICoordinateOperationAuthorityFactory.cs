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
using System.Collections.Frozen;
using System.Collections.Generic;
using OpenGis.Annotation;
using OpenGis.Util;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// Creates <see cref="ICoordinateOperation">coordinate operation</see> objects using authority codes.
/// </summary>
/// <remarks>
/// <para>
/// External authorities are used to manage definitions of objects used in this interface.
/// The definitions of these objects are referenced using code strings.
/// A commonly used authority is the <a href="https://epsg.org">EPSG geodetic registry</a>.
/// </para>
/// <para>
/// <b>Default methods.</b> All <c>Create(…)</c> methods in this interface are optional.
/// If a method is not implemented, the default is to return an empty set when possible,
/// or otherwise to throw an <see cref="UnimplementedServiceException"/>.
/// </para>
/// </remarks>
[Uml("CT_CoordinateTransformationAuthorityFactory", Specification.Ogc01009)]
public interface ICoordinateOperationAuthorityFactory : IAuthorityFactory
{
    /// <summary>
    /// Returns an operation method from a code.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This method returns details based on the content of the registry. The operation method may or may not be supported
    /// by the implementation for performing the actual coordinate operations.
    /// For operations supported by the implementation, see <see cref="IMathTransformFactory"/>.
    /// </para>
    /// <para>
    /// <b>Departure from OGC 01-009 (extension):</b> this method has been added because OGC 01-009
    /// does not define a factory method for creating operation methods.
    /// </para>
    /// </remarks>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The operation method for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    IOperationMethod CreateOperationMethod(string code) =>
        throw new UnimplementedServiceException(this, typeof(IOperationMethod));

    /// <summary>
    /// Returns a coordinate operation from a code.
    /// </summary>
    /// <remarks>
    /// This method is for advanced applications.
    /// The preferred interface for extracting a coordinate operation is <see cref="IRegisterOperations"/>.
    /// </remarks>
    /// <param name="code">The value allocated by the authority.</param>
    /// <returns>The operation for the given code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createFromTransformationCode", Obligation.Mandatory, Specification.Ogc01009)]
    ICoordinateOperation CreateCoordinateOperation(string code) =>
        throw new UnimplementedServiceException(this, typeof(ICoordinateOperation));

    /// <summary>
    /// Returns the registered operations between two coordinate reference system (CRS) codes.
    /// </summary>
    /// <remarks>
    /// This method returns only the operations declared by the authority, with preferred operations first.
    /// This method does not need to compute operations from source to target CRS if no such operations were explicitly
    /// defined in the authority database. Computation of arbitrary operations can be performed by
    /// <see cref="IRegisterOperations.FindCoordinateOperations"/> instead.
    /// The default implementation returns an empty set.
    /// </remarks>
    /// <param name="sourceCrs">The coded value of the source coordinate reference system.</param>
    /// <param name="targetCrs">The coded value of the target coordinate reference system.</param>
    /// <returns>The operations from <paramref name="sourceCrs"/> to <paramref name="targetCrs"/>.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">A specified code was not found.</exception>
    /// <exception cref="FactoryException">The object creation failed for some other reason.</exception>
    [Uml("createFromCoordinateSystemCodes", Obligation.Mandatory, Specification.Ogc01009)]
    IReadOnlySet<ICoordinateOperation> CreateFromCoordinateReferenceSystemCodes(string sourceCrs, string targetCrs) =>
        FrozenSet<ICoordinateOperation>.Empty;
}
