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
using System.Collections.Frozen;
using System.Collections.Generic;
using OpenGis.Annotation;
using OpenGis.Metadata.Citation;
using OpenGis.Referencing.Crs;
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Datum;
using OpenGis.Referencing.Operation;
using OpenGis.Util;

namespace OpenGis.Referencing;

/// <summary>
/// Services supported by the referencing packages.
/// The services include finding a CRS from an authority code,
/// or finding a set of coordinate operations between two CRS.
/// Those operations generally require the use of a geodetic registry.
/// </summary>
/// <remarks>
/// <para>
/// This interface is often the only one needed by users for extracting CRS and coordinate operation instances from
/// authority codes. For extracting more specific types of CRS, or for extracting CRS components such as coordinate
/// systems or datum, various <see cref="IAuthorityFactory"/> services may be used. The latter services are often the
/// underlying implementation of this interface and can be made available by the <see cref="GetFactory"/> method.
/// More low-level services provided by <see cref="IObjectFactory"/> can also be available.
/// </para>
/// <para>
/// <b>Notes for implementers.</b> Implementations shall provide all abstract methods, and <em>should</em> implement
/// <see cref="GetFactory"/> with <see cref="ICrsAuthorityFactory"/> and/or
/// <see cref="ICoordinateOperationAuthorityFactory"/> support. Alternatively, those authority factories do not need to
/// be supported if, instead, at least the <see cref="FindCoordinateReferenceSystem"/> and/or
/// <see cref="FindCoordinateOperation"/> methods are implemented.
/// </para>
/// </remarks>
// TODO(SWG): Q3 — how applications discover an implementation of this interface (Java uses module-info and ServiceLoader).
[Uml("RegisterOperations", Specification.Iso19111)]
public interface IRegisterOperations : IAuthorityFactory
{
    /// <summary>
    /// Gets the vendor responsible for creating this implementation.
    /// </summary>
    /// <remarks>
    /// The default implementation <see cref="GetFactory">delegates</see> to <see cref="ICrsAuthorityFactory"/> if present,
    /// or to <see cref="ICoordinateOperationAuthorityFactory"/> otherwise. If none of these factories is present,
    /// then this property is <see langword="null"/> despite its non-nullable type.
    /// </remarks>
    /// <exception cref="FactoryException">An error occurred while fetching the vendor information.</exception>
    ICitation IFactory.Vendor => GetMainFactory()?.Vendor!;

    /// <summary>
    /// Gets the organization or party responsible for definition and maintenance of the register.
    /// </summary>
    /// <remarks>
    /// The default implementation <see cref="GetFactory">delegates</see> to <see cref="ICrsAuthorityFactory"/> if present,
    /// or to <see cref="ICoordinateOperationAuthorityFactory"/> otherwise. If none of these factories is present,
    /// then this property is <see langword="null"/> despite its non-nullable type.
    /// </remarks>
    /// <exception cref="FactoryException">An error occurred while fetching the authority information.</exception>
    ICitation IAuthorityFactory.Authority => GetMainFactory()?.Authority!;

    /// <summary>
    /// Returns the factory to use for the default implementation of vendor and authority, or null if none.
    /// </summary>
    private IAuthorityFactory? GetMainFactory() =>
        (IAuthorityFactory?)GetFactory<ICrsAuthorityFactory>() ?? GetFactory<ICoordinateOperationAuthorityFactory>();

    /// <summary>
    /// Returns the set of authority codes for objects of the given type.
    /// </summary>
    /// <remarks>
    /// The default implementation <see cref="GetFactory">delegates to the factory</see> for objects of the given type.
    /// For example, it delegates to <see cref="ICsAuthorityFactory"/> if the type is an <see cref="ICoordinateSystem"/>.
    /// If no factory is available for the given type, then an empty set is returned.
    /// </remarks>
    /// <param name="type">The type of referencing objects for which to get authority codes.</param>
    /// <returns>The set of authority codes for referencing objects of the given type.</returns>
    /// <exception cref="ArgumentException">The given type is unrecognized or ambiguous.</exception>
    /// <exception cref="FactoryException">Access to the underlying database failed.</exception>
    IReadOnlySet<string> IAuthorityFactory.GetAuthorityCodes(Type type) =>
        GetFactoryOf(type)?.GetAuthorityCodes(type) ?? FrozenSet<string>.Empty;

    /// <summary>
    /// Returns a textual description of the object corresponding to a code, or <see langword="null"/> if none.
    /// </summary>
    /// <remarks>
    /// The default implementation <see cref="GetFactory">delegates to the factory</see> for objects of the given type.
    /// If no factory is available for the given type, then <see langword="null"/> is returned.
    /// </remarks>
    /// <param name="type">The type of object for which to get a description.</param>
    /// <param name="code">The value allocated by the authority for an object of the given type.</param>
    /// <returns>A description of the object, or <see langword="null"/> if the object has no description.</returns>
    /// <exception cref="ArgumentException">The given type is unrecognized or ambiguous.</exception>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The query failed for some other reason.</exception>
    IInternationalString? IAuthorityFactory.GetDescriptionText(Type type, string code) =>
        GetFactoryOf(type)?.GetDescriptionText(type, code);

    /// <summary>
    /// Returns the authority factory that may be able to create objects of the given type, or null if unavailable.
    /// </summary>
    private IAuthorityFactory? GetFactoryOf(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        bool Is<T>() => typeof(T).IsAssignableFrom(type);
        bool crs = Is<ICoordinateReferenceSystem>();
        bool operation = Is<ICoordinateOperation>() || Is<IOperationMethod>();
        bool cs = Is<ICoordinateSystem>() || Is<ICoordinateSystemAxis>();
        bool datum = Is<IDatum>() || Is<IDatumEnsemble<IDatum>>() || Is<IEllipsoid>() || Is<IPrimeMeridian>();
        return (crs, operation, cs, datum) switch
        {
            (true, false, false, false) => GetFactory<ICrsAuthorityFactory>(),
            (false, true, false, false) => GetFactory<ICoordinateOperationAuthorityFactory>(),
            (false, false, true, false) => GetFactory<ICsAuthorityFactory>(),
            (false, false, false, true) => GetFactory<IDatumAuthorityFactory>(),
            (false, false, false, false) => throw new ArgumentException($"Unrecognized object type: {type}", nameof(type)),
            _ => throw new ArgumentException($"Ambiguous object type: {type}", nameof(type)),
        };
    }

    /// <summary>
    /// Extracts CRS details from the registry.
    /// </summary>
    /// <remarks>
    /// The default implementation <see cref="GetFactory">delegates</see> to <see cref="ICrsAuthorityFactory"/>,
    /// or throws <see cref="UnimplementedServiceException"/> if there is no such factory.
    /// </remarks>
    /// <param name="code">The CRS identifier allocated by the authority.</param>
    /// <returns>The CRS for the given authority code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The search failed for some other reason.</exception>
    [Uml("findCoordinateReferenceSystem", Obligation.Mandatory, Specification.Iso19111)]
    ICoordinateReferenceSystem FindCoordinateReferenceSystem(string code) =>
        (GetFactory<ICrsAuthorityFactory>()
            ?? throw new UnimplementedServiceException(this, typeof(ICoordinateReferenceSystem)))
            .CreateCoordinateReferenceSystem(code);

    /// <summary>
    /// Extracts coordinate operation details from the registry.
    /// </summary>
    /// <remarks>
    /// The default implementation <see cref="GetFactory">delegates</see> to
    /// <see cref="ICoordinateOperationAuthorityFactory"/>,
    /// or throws <see cref="UnimplementedServiceException"/> if there is no such factory.
    /// </remarks>
    /// <param name="code">The operation identifier allocated by the authority.</param>
    /// <returns>The operation for the given authority code.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The search failed for some other reason.</exception>
    [Uml("findCoordinateOperation", Obligation.Mandatory, Specification.Iso19111)]
    ICoordinateOperation FindCoordinateOperation(string code) =>
        (GetFactory<ICoordinateOperationAuthorityFactory>()
            ?? throw new UnimplementedServiceException(this, typeof(ICoordinateOperation)))
            .CreateCoordinateOperation(code);

    /// <summary>
    /// Finds or infers any coordinate operations for which the given CRS are the source and target, in that order.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Coordinate transformation services should be able to automatically derive coordinate operations that are not stored
    /// explicitly in any permanent data store, in other words determine their own concatenated or inverse operations.
    /// The reason is that it is practically impossible to store all possible pairs of coordinate reference systems
    /// in explicitly defined coordinate operations.
    /// </para>
    /// <para>
    /// Coordinate transformation services should also be able to derive or infer the inverse of any coordinate operation
    /// (from <em>B</em> to <em>A</em>) from its complementary forward operation (<em>A</em> to <em>B</em>).
    /// Geodetic datasets may record only one of the two operations that may exist between any two coordinate reference
    /// systems. The inverse operation is then inferred by the application software logic from the stored operation.
    /// </para>
    /// <para>
    /// The implementation should apply meaningful constraints and validations to this process. For example, it may be
    /// mathematically possible to derive a concatenated coordinate operation that will transform North American Datum 1983
    /// coordinates to Australian National Datum, but in a practical sense that operation would be meaningless. The
    /// operation can be determined as invalid with a comparison of the two areas of validity and the conclusion that
    /// there is no overlap between these.
    /// </para>
    /// </remarks>
    /// <param name="source">The source CRS.</param>
    /// <param name="target">The target CRS.</param>
    /// <returns>The coordinate operations found or inferred between the given pair of CRS.
    /// May be an empty set.</returns>
    /// <exception cref="FactoryException">An error occurred while searching for coordinate operations.</exception>
    [Uml("findCoordinateOperations", Obligation.Mandatory, Specification.Iso19111)]
    IReadOnlySet<ICoordinateOperation> FindCoordinateOperations(
        ICoordinateReferenceSystem source, ICoordinateReferenceSystem target);

    /// <summary>
    /// Determines whether two CRS are members of one ensemble.
    /// </summary>
    /// <remarks>
    /// If this method returns <see langword="true"/>, then for low accuracy purposes coordinate sets referenced to these
    /// CRS may be merged without coordinate transformation. The <see cref="IDatumEnsemble{TDatum}.EnsembleAccuracy"/>
    /// property gives some indication of the inaccuracy introduced through such merger.
    /// </remarks>
    /// <param name="source">The source CRS.</param>
    /// <param name="target">The target CRS.</param>
    /// <returns>Whether the two CRS are members of one ensemble.</returns>
    /// <exception cref="FactoryException">An error occurred while searching for ensemble information
    /// in the registry.</exception>
    [Uml("areMembersOfSameEnsemble", Obligation.Mandatory, Specification.Iso19111)]
    bool AreMembersOfSameEnsemble(ICoordinateReferenceSystem source, ICoordinateReferenceSystem target);

    /// <summary>
    /// Returns a factory used for building components of CRS or coordinate operations,
    /// or <see langword="null"/> if the factory is not available.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The factories returned by this method provide access to the low-level services used by this instance
    /// for implementing its high-level services. The type can be one of the following:
    /// </para>
    /// <list type="bullet">
    ///   <item><see cref="ICsAuthorityFactory"/>, <see cref="IDatumAuthorityFactory"/>, <see cref="ICrsAuthorityFactory"/>
    ///     or <see cref="ICoordinateOperationAuthorityFactory"/> for extracting low-level components from authority codes,
    ///     <em>usually</em> defined by the same authority as this instance.</item>
    ///   <item><see cref="ICsFactory"/>, <see cref="IDatumFactory"/>, <see cref="ICrsFactory"/>
    ///     or <see cref="ICoordinateOperationFactory"/> for creating the same components from user-specified values.</item>
    ///   <item><see cref="IMathTransformFactory"/> for math transforms.</item>
    ///   <item>Any other types documented as an extension by the implementation.</item>
    /// </list>
    /// <para>
    /// The default implementation returns <see langword="null"/> for the types listed above.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (integration):</b> added for making it possible to use this interface
    /// as the single entry point where to fetch all other services.
    /// </para>
    /// </remarks>
    /// <typeparam name="T">The desired type of factory.</typeparam>
    /// <returns>The factory of the specified type, or <see langword="null"/> if none.</returns>
    /// <exception cref="ArgumentException">The specified type is not one of the above-cited values.</exception>
    /// <exception cref="FactoryException">An error occurred while searching or preparing
    /// the requested factory.</exception>
    T? GetFactory<T>()
        where T : class, IFactory
    {
        Type type = typeof(T);
        if (type.IsInterface && type != typeof(IObjectFactory) &&
            (type.Namespace + ".").StartsWith("OpenGis.Referencing.", StringComparison.Ordinal) &&
            !type.IsAssignableFrom(typeof(IRegisterOperations)))
        {
            return null;
        }

        throw new ArgumentException($"Illegal factory type: {type}");
    }
}
