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
using OpenGis.Util;
using OpenGis.Util.Measure;

namespace OpenGis.Referencing.Datum;

/// <summary>
/// Builds up complex datum objects from simpler objects or values.
/// </summary>
/// <remarks>
/// <para>
/// This factory allows applications to make <see cref="IDatum">datums</see> that cannot be created by an
/// <see cref="IDatumAuthorityFactory"/>. This factory is very flexible, whereas the authority factory is easier to use.
/// So <see cref="IDatumAuthorityFactory"/> can be used to make "standard" datums,
/// and <see cref="IDatumFactory"/> can be used to make "special" datums.
/// </para>
/// <para>
/// <b>Metadata.</b> All factory methods expect metadata as key-value pairs in a dictionary argument, sometimes followed
/// by one or more arguments of specific types. As a general rule, the dictionary contains metadata having no incidence
/// on the numerical results of coordinate operations. The datum name and identifiers are exceptions to this rule,
/// as they are often the only way to distinguish datum definitions or reference frames.
/// The standard keys are listed in <see cref="IObjectFactory"/>.
/// The following table lists the additional properties for datum definitions:
/// </para>
/// <list type="table">
///   <listheader><term>Standard key</term><description>Value type</description></listheader>
///   <item><term><see cref="IDatum.AnchorDefinitionKey">"anchorDefinition"</see></term>
///     <description><see cref="IInternationalString"/> or <see cref="string"/>,
///     for <see cref="IDatum.AnchorDefinition"/>.</description></item>
///   <item><term><see cref="IDatum.AnchorEpochKey">"anchorEpoch"</see></term>
///     <description>Temporal type, not yet defined.</description></item>
///   <item><term><see cref="IDatum.PublicationDateKey">"publicationDate"</see></term>
///     <description>Temporal type, not yet defined.</description></item>
///   <item><term><see cref="IDatum.ConventionalRSKey">"conventionalRS"</see></term>
///     <description><see cref="IIdentifiedObject"/>, for <see cref="IDatum.ConventionalRS"/>.</description></item>
/// </list>
/// <para>
/// <b>Default methods.</b> All <c>Create(…)</c> methods in this interface are optional.
/// If a method is not implemented, the default is to throw an <see cref="UnimplementedServiceException"/>
/// with a message saying that the type or service is not supported.
/// </para>
/// </remarks>
// TODO(SWG): Q2 — CreateTemporalDatum(properties, origin) and the overloads of CreateGeodeticDatum and
// CreateVerticalDatum taking the epoch of a dynamic reference frame wait for the .NET temporal types.
[Uml("CS_CoordinateSystemFactory", Specification.Ogc01009)]
public interface IDatumFactory : IObjectFactory
{
    /// <summary>
    /// Creates an ellipsoid from radius values.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="semiMajorAxis">The equatorial radius in supplied linear units.</param>
    /// <param name="semiMinorAxis">The polar radius in supplied linear units.</param>
    /// <param name="unit">The linear units of ellipsoid axes.</param>
    /// <returns>The ellipsoid for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createEllipsoid", Obligation.Mandatory, Specification.Ogc01009)]
    IEllipsoid CreateEllipsoid(
        IReadOnlyDictionary<string, object> properties,
        double semiMajorAxis,
        double semiMinorAxis,
        IUnitOfMeasure unit) =>
        throw new UnimplementedServiceException(this, typeof(IEllipsoid));

    /// <summary>
    /// Creates an ellipsoid from a major radius and inverse flattening.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="semiMajorAxis">The equatorial radius in supplied linear units.</param>
    /// <param name="inverseFlattening">The inverse flattening of the ellipsoid.</param>
    /// <param name="unit">The linear units of the major axis.</param>
    /// <returns>The ellipsoid for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createFlattenedSphere", Obligation.Mandatory, Specification.Ogc01009)]
    IEllipsoid CreateFlattenedSphere(
        IReadOnlyDictionary<string, object> properties,
        double semiMajorAxis,
        double inverseFlattening,
        IUnitOfMeasure unit) =>
        throw new UnimplementedServiceException(this, typeof(IEllipsoid), "flattened");

    /// <summary>
    /// Creates a prime meridian, relative to Greenwich.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="longitude">The longitude of the prime meridian in supplied angular units East of Greenwich.</param>
    /// <param name="unit">The angular units of longitude.</param>
    /// <returns>The prime meridian for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createPrimeMeridian", Obligation.Mandatory, Specification.Ogc01009)]
    IPrimeMeridian CreatePrimeMeridian(
        IReadOnlyDictionary<string, object> properties,
        double longitude,
        IUnitOfMeasure unit) =>
        throw new UnimplementedServiceException(this, typeof(IPrimeMeridian));

    /// <summary>
    /// Creates a static geodetic reference frame from an ellipsoid and a prime meridian.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="ellipsoid">The ellipsoid to use in the new geodetic reference frame.</param>
    /// <param name="primeMeridian">The prime meridian to use in the new geodetic reference frame.</param>
    /// <returns>The datum for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createHorizontalDatum", Obligation.Mandatory, Specification.Ogc01009)]
    IGeodeticDatum CreateGeodeticDatum(
        IReadOnlyDictionary<string, object> properties,
        IEllipsoid ellipsoid,
        IPrimeMeridian primeMeridian) =>
        throw new UnimplementedServiceException(this, typeof(IGeodeticDatum));

    /// <summary>
    /// Creates a static vertical datum from a realization method.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="method">The realization method of the vertical datum, or <see langword="null"/> if unspecified.</param>
    /// <returns>The datum for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createVerticalDatum", Obligation.Mandatory, Specification.Ogc01009)]
    IVerticalDatum CreateVerticalDatum(
        IReadOnlyDictionary<string, object> properties,
        RealizationMethod? method) =>
        throw new UnimplementedServiceException(this, typeof(IVerticalDatum));

    /// <summary>
    /// Creates a parametric datum.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <returns>The datum for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IParametricDatum CreateParametricDatum(IReadOnlyDictionary<string, object> properties) =>
        throw new UnimplementedServiceException(this, typeof(IParametricDatum));

    /// <summary>
    /// Creates an engineering datum.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <returns>The datum for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createLocalDatum", Obligation.Mandatory, Specification.Ogc01009)]
    IEngineeringDatum CreateEngineeringDatum(IReadOnlyDictionary<string, object> properties) =>
        throw new UnimplementedServiceException(this, typeof(IEngineeringDatum));

    /// <summary>
    /// Creates a datum ensemble from a collection of members and an ensemble accuracy.
    /// </summary>
    /// <typeparam name="TDatum">The type of datum contained in the ensemble.</typeparam>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="members">The datums or reference frames which are members of the datum ensemble.</param>
    /// <param name="accuracy">The inaccuracy introduced through use of the given collection of datums.</param>
    /// <returns>The datum ensemble for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IDatumEnsemble<TDatum> CreateDatumEnsemble<TDatum>(
        IReadOnlyDictionary<string, object> properties,
        IReadOnlyCollection<TDatum> members,
        IPositionalAccuracy accuracy)
        where TDatum : IDatum =>
        throw new UnimplementedServiceException(this, typeof(IDatumEnsemble<TDatum>));
}
