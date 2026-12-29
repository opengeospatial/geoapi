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
using OpenGis.Annotation;
using OpenGis.Metadata.Quality;
using OpenGis.Parameter;
using OpenGis.Referencing.Crs;
using OpenGis.Util;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// Creates coordinate operations from parameter values.
/// </summary>
/// <remarks>
/// <para>
/// This factory allows applications to make <see cref="ICoordinateOperation">coordinate operations</see>
/// that cannot be created by an <see cref="ICoordinateOperationAuthorityFactory"/>.
/// This factory is very flexible, whereas the authority factory is easier to use.
/// </para>
/// <para>
/// <b>Metadata.</b> All factory methods expect metadata as key-value pairs in a dictionary argument, followed by
/// one or more arguments of specific types. The standard keys are listed in <see cref="IObjectFactory"/>.
/// The following table lists the additional properties for coordinate operation definitions:
/// </para>
/// <list type="table">
///   <listheader><term>Standard key</term><description>Value type</description></listheader>
///   <item><term><see cref="ICoordinateOperation.OperationVersionKey">"operationVersion"</see></term>
///     <description><see cref="string"/>, for <see cref="ICoordinateOperation.OperationVersion"/>.</description></item>
///   <item><term><see cref="ICoordinateOperation.CoordinateOperationAccuracyKey">"coordinateOperationAccuracy"</see></term>
///     <description><see cref="IPositionalAccuracy"/>,
///     for <see cref="ICoordinateOperation.CoordinateOperationAccuracy"/>.</description></item>
/// </list>
/// <para>
/// <b>Default methods.</b> All <c>Create(…)</c> methods in this interface are optional.
/// If a method is not implemented, the default is to throw an <see cref="UnimplementedServiceException"/>
/// with a message saying that the type or service is not supported.
/// </para>
/// </remarks>
[Uml("CT_CoordinateTransformationFactory", Specification.Ogc01009)]
public interface ICoordinateOperationFactory : IObjectFactory
{
    /// <summary>
    /// Creates a defining conversion from a set of properties.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Defining conversions have no source and target CRS, and do not need to have a math transform.
    /// Their sole purpose is to be given as an argument to <see cref="ICrsFactory.CreateDerivedCrs"/>
    /// and <see cref="ICrsFactory.CreateProjectedCrs"/>.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (extension):</b> the <i>defining conversion</i> concept appears in the ISO 19111
    /// specification without formalization in UML diagrams. A method for this concept is added in GeoAPI
    /// for allowing the creation of projected CRS instances.
    /// </para>
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="method">The operation method.</param>
    /// <param name="parameters">The parameter values. A default set of parameters can be obtained by
    /// <c>method.Parameters.CreateValue()</c> and modified before being given to this method.</param>
    /// <returns>The defining conversion for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IConversion CreateDefiningConversion(
        IReadOnlyDictionary<string, object> properties,
        IOperationMethod method,
        IParameterValueGroup parameters) =>
        throw new UnimplementedServiceException(this, typeof(IConversion));

    /// <summary>
    /// Creates an operation method from a set of properties and a descriptor group.
    /// </summary>
    /// <remarks>
    /// <para>
    /// In addition to the standard keys, the <see cref="IOperationMethod.FormulaKey">"formula"</see> property
    /// with a value of type <see cref="IFormula"/> should be accepted.
    /// Note that implementations may have a built-in list of predefined operation methods.
    /// For obtaining a built-in instance, see <see cref="IMathTransformFactory"/> instead.
    /// </para>
    /// <para>
    /// <b>Departure from OGC 01-009 (extension):</b> this method has been added because OGC 01-009
    /// does not define a factory method for creating operation methods.
    /// </para>
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="parameters">A description of the parameters for the operation method.</param>
    /// <returns>The operation method for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IOperationMethod CreateOperationMethod(
        IReadOnlyDictionary<string, object> properties,
        IParameterDescriptorGroup parameters) =>
        throw new UnimplementedServiceException(this, typeof(IOperationMethod));

    /// <summary>
    /// Creates an ordered sequence of two or more single coordinate operations.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The sequence of operations is constrained by the requirement that the source CRS of step (n+1)
    /// must be the same as the target CRS of step (n).
    /// </para>
    /// <para>
    /// As an exception to the above-cited constraint, a step can swap its source and target CRS. In such case, the
    /// effectively executed operation will be the inverse of that step. The <paramref name="sourceCrs"/> and
    /// <paramref name="targetCrs"/> arguments are needed for detecting whether such swapping occurred in the first step
    /// or in the last step. They can be <see langword="null"/> if the caller did not swap any CRS.
    /// </para>
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="sourceCrs">The source CRS, or <see langword="null"/> for the source of the first step.</param>
    /// <param name="targetCrs">The target CRS, or <see langword="null"/> for the target of the last effective step.</param>
    /// <param name="operations">The sequence of operations. Should contain at least two operations.</param>
    /// <returns>The concatenated operation for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ICoordinateOperation CreateConcatenatedOperation(
        IReadOnlyDictionary<string, object> properties,
        ICoordinateReferenceSystem? sourceCrs,
        ICoordinateReferenceSystem? targetCrs,
        params IReadOnlyList<ICoordinateOperation> operations) =>
        throw new UnimplementedServiceException(this, typeof(IConcatenatedOperation));
}
