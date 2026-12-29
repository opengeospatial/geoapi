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
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Datum;
using OpenGis.Referencing.Operation;
using OpenGis.Util;

namespace OpenGis.Referencing.Crs;

/// <summary>
/// Builds up complex coordinate reference systems from simpler objects or values.
/// </summary>
/// <remarks>
/// <para>
/// This factory allows applications to make <see cref="ICoordinateReferenceSystem">coordinate reference systems</see>
/// (CRS) that cannot be created by an <see cref="ICrsAuthorityFactory"/>. This factory is very flexible, whereas the
/// authority factory is easier to use. So <see cref="ICrsAuthorityFactory"/> can be used to make "standard" coordinate
/// reference systems, and <see cref="ICrsFactory"/> can be used to make "special" coordinate reference systems.
/// </para>
/// <para>
/// For example, the EPSG authority has codes for USA state plane coordinate systems using the NAD83 datum, but these
/// coordinate systems always use meters. EPSG does not have codes for NAD83 state plane coordinate systems that use
/// feet units. This factory lets an application create such a hybrid coordinate system.
/// </para>
/// <para>
/// <b>Metadata.</b> Most factory methods expect metadata as key-value pairs in a dictionary argument, followed by
/// one or more arguments of specific types. The standard keys are listed in <see cref="IObjectFactory"/>.
/// </para>
/// <para>
/// <b>Default methods.</b> All <c>Create(…)</c> methods in this interface are optional. Unless otherwise specified in the
/// documentation, the default is to throw an <see cref="UnimplementedServiceException"/>.
/// </para>
/// </remarks>
[Uml("CS_CoordinateSystemFactory", Specification.Ogc01009)]
public interface ICrsFactory : IObjectFactory
{
    /// <summary>
    /// Creates a geographic CRS from a geodetic reference frame. This is a shortcut for the more generic method without datum ensemble.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The geodetic reference frame to use in the created CRS.</param>
    /// <param name="cs">The ellipsoidal coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createGeographicCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    IGeographicCrs CreateGeographicCrs(
        IReadOnlyDictionary<string, object> properties,
        IGeodeticDatum datum,
        IEllipsoidalCs cs) =>
        CreateGeographicCrs(properties, datum, null, cs);

    /// <summary>
    /// Creates a geographic CRS from a geodetic reference frame or datum ensemble.
    /// </summary>
    /// <remarks>
    /// At least one of the <paramref name="datum"/> and <paramref name="ensemble"/> arguments shall be non-null.
    /// If both are non-null, then the datum <em>shall</em> be a member of the datum ensemble.
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The geodetic reference frame, or <see langword="null"/> if the CRS is associated only to a datum ensemble.</param>
    /// <param name="ensemble">Collection of datums which for low accuracy requirements may be considered to be
    /// insignificantly different from each other, or <see langword="null"/> if there is no such ensemble.</param>
    /// <param name="cs">The ellipsoidal coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IGeographicCrs CreateGeographicCrs(
        IReadOnlyDictionary<string, object> properties,
        IGeodeticDatum? datum,
        IDatumEnsemble<IGeodeticDatum>? ensemble,
        IEllipsoidalCs cs) =>
        throw new UnimplementedServiceException(this, typeof(IGeographicCrs));

    /// <summary>
    /// Creates a geocentric CRS with a spherical coordinate system from a geodetic reference frame or datum ensemble.
    /// </summary>
    /// <remarks>
    /// At least one of the <paramref name="datum"/> and <paramref name="ensemble"/> arguments shall be non-null.
    /// If both are non-null, then the datum <em>shall</em> be a member of the datum ensemble.
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The geodetic reference frame, or <see langword="null"/> if the CRS is associated only to a datum ensemble.</param>
    /// <param name="ensemble">Collection of datums which for low accuracy requirements may be considered to be
    /// insignificantly different from each other, or <see langword="null"/> if there is no such ensemble.</param>
    /// <param name="cs">The spherical coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IGeodeticCrs CreateGeodeticCrs(
        IReadOnlyDictionary<string, object> properties,
        IGeodeticDatum? datum,
        IDatumEnsemble<IGeodeticDatum>? ensemble,
        ISphericalCs cs) =>
        throw new UnimplementedServiceException(this, typeof(IGeodeticCrs), "spherical");

    /// <summary>
    /// Creates a geocentric CRS with a Cartesian coordinate system from a geodetic reference frame or datum ensemble.
    /// </summary>
    /// <remarks>
    /// At least one of the <paramref name="datum"/> and <paramref name="ensemble"/> arguments shall be non-null.
    /// If both are non-null, then the datum <em>shall</em> be a member of the datum ensemble.
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The geodetic reference frame, or <see langword="null"/> if the CRS is associated only to a datum ensemble.</param>
    /// <param name="ensemble">Collection of datums which for low accuracy requirements may be considered to be
    /// insignificantly different from each other, or <see langword="null"/> if there is no such ensemble.</param>
    /// <param name="cs">The Cartesian coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IGeodeticCrs CreateGeodeticCrs(
        IReadOnlyDictionary<string, object> properties,
        IGeodeticDatum? datum,
        IDatumEnsemble<IGeodeticDatum>? ensemble,
        ICartesianCs cs) =>
        throw new UnimplementedServiceException(this, typeof(IGeodeticCrs), "Cartesian");

    /// <summary>
    /// Creates a vertical CRS from a vertical datum. This is a shortcut for the more generic method without datum ensemble.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The vertical datum to use in the created CRS.</param>
    /// <param name="cs">The vertical coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createVerticalCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    IVerticalCrs CreateVerticalCrs(
        IReadOnlyDictionary<string, object> properties,
        IVerticalDatum datum,
        IVerticalCs cs) =>
        CreateVerticalCrs(properties, datum, null, cs);

    /// <summary>
    /// Creates a vertical CRS from a vertical datum or datum ensemble.
    /// </summary>
    /// <remarks>
    /// At least one of the <paramref name="datum"/> and <paramref name="ensemble"/> arguments shall be non-null.
    /// If both are non-null, then the datum <em>shall</em> be a member of the datum ensemble.
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The vertical datum, or <see langword="null"/> if the CRS is associated only to a datum ensemble.</param>
    /// <param name="ensemble">Collection of datums which for low accuracy requirements may be considered to be
    /// insignificantly different from each other, or <see langword="null"/> if there is no such ensemble.</param>
    /// <param name="cs">The vertical coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IVerticalCrs CreateVerticalCrs(
        IReadOnlyDictionary<string, object> properties,
        IVerticalDatum? datum,
        IDatumEnsemble<IVerticalDatum>? ensemble,
        IVerticalCs cs) =>
        throw new UnimplementedServiceException(this, typeof(IVerticalCrs));

    /// <summary>
    /// Creates a temporal CRS from a temporal datum. This is a shortcut for the more generic method without datum ensemble.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The temporal datum to use in the created CRS.</param>
    /// <param name="cs">The temporal coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ITemporalCrs CreateTemporalCrs(
        IReadOnlyDictionary<string, object> properties,
        ITemporalDatum datum,
        ITemporalCs cs) =>
        CreateTemporalCrs(properties, datum, null, cs);

    /// <summary>
    /// Creates a temporal CRS from a temporal datum or datum ensemble.
    /// </summary>
    /// <remarks>
    /// At least one of the <paramref name="datum"/> and <paramref name="ensemble"/> arguments shall be non-null.
    /// If both are non-null, then the datum <em>shall</em> be a member of the datum ensemble.
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The temporal datum, or <see langword="null"/> if the CRS is associated only to a datum ensemble.</param>
    /// <param name="ensemble">Collection of datums which for low accuracy requirements may be considered to be
    /// insignificantly different from each other, or <see langword="null"/> if there is no such ensemble.</param>
    /// <param name="cs">The temporal coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    ITemporalCrs CreateTemporalCrs(
        IReadOnlyDictionary<string, object> properties,
        ITemporalDatum? datum,
        IDatumEnsemble<ITemporalDatum>? ensemble,
        ITemporalCs cs) =>
        throw new UnimplementedServiceException(this, typeof(ITemporalCrs));

    /// <summary>
    /// Creates a parametric CRS from a parametric datum. This is a shortcut for the more generic method without datum ensemble.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The parametric datum to use in the created CRS.</param>
    /// <param name="cs">The parametric coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IParametricCrs CreateParametricCrs(
        IReadOnlyDictionary<string, object> properties,
        IParametricDatum datum,
        IParametricCs cs) =>
        CreateParametricCrs(properties, datum, null, cs);

    /// <summary>
    /// Creates a parametric CRS from a parametric datum or datum ensemble.
    /// </summary>
    /// <remarks>
    /// At least one of the <paramref name="datum"/> and <paramref name="ensemble"/> arguments shall be non-null.
    /// If both are non-null, then the datum <em>shall</em> be a member of the datum ensemble.
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The parametric datum, or <see langword="null"/> if the CRS is associated only to a datum ensemble.</param>
    /// <param name="ensemble">Collection of datums which for low accuracy requirements may be considered to be
    /// insignificantly different from each other, or <see langword="null"/> if there is no such ensemble.</param>
    /// <param name="cs">The parametric coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    IParametricCrs CreateParametricCrs(
        IReadOnlyDictionary<string, object> properties,
        IParametricDatum? datum,
        IDatumEnsemble<IParametricDatum>? ensemble,
        IParametricCs cs) =>
        throw new UnimplementedServiceException(this, typeof(IParametricCrs));

    /// <summary>
    /// Creates an engineering CRS from an engineering datum. This is a shortcut for the more generic method without datum ensemble.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The engineering datum to use in the created CRS.</param>
    /// <param name="cs">The coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createLocalCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    IEngineeringCrs CreateEngineeringCrs(
        IReadOnlyDictionary<string, object> properties,
        IEngineeringDatum datum,
        ICoordinateSystem cs) =>
        CreateEngineeringCrs(properties, datum, null, cs);

    /// <summary>
    /// Creates an engineering CRS from an engineering datum or datum ensemble.
    /// </summary>
    /// <remarks>
    /// At least one of the <paramref name="datum"/> and <paramref name="ensemble"/> arguments shall be non-null.
    /// If both are non-null, then the datum <em>shall</em> be a member of the datum ensemble.
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="datum">The engineering datum, or <see langword="null"/> if the CRS is associated only to a datum ensemble.</param>
    /// <param name="ensemble">Collection of datums which for low accuracy requirements may be considered to be
    /// insignificantly different from each other, or <see langword="null"/> if there is no such ensemble.</param>
    /// <param name="cs">The coordinate system for the created CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createLocalCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    IEngineeringCrs CreateEngineeringCrs(
        IReadOnlyDictionary<string, object> properties,
        IEngineeringDatum? datum,
        IDatumEnsemble<IEngineeringDatum>? ensemble,
        ICoordinateSystem cs) =>
        throw new UnimplementedServiceException(this, typeof(IEngineeringCrs));

    /// <summary>
    /// Creates a compound CRS from an ordered sequence of components.
    /// </summary>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="components">The sequence of coordinate reference systems making the compound CRS.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createCompoundCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    ICompoundCrs CreateCompoundCrs(
        IReadOnlyDictionary<string, object> properties,
        params IReadOnlyList<ICoordinateReferenceSystem> components) =>
        throw new UnimplementedServiceException(this, typeof(ICompoundCrs));

    /// <summary>
    /// Creates a derived CRS.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The conversion shall contain the <see cref="ISingleOperation.ParameterValues">parameter values</see> required
    /// for the conversion. It may or may not contain the corresponding “base to derived”
    /// <see cref="ICoordinateOperation.MathTransform">transform</see>, at user's choice. If a math transform is provided,
    /// this method may or may not use it at implementation choice.
    /// Otherwise this method shall create a math transform from the parameters.
    /// </para>
    /// <para>
    /// It is the user's responsibility to ensure that the conversion performs all required steps, including unit
    /// conversions and change of axis order, if needed. Note that this behavior is different than
    /// <see cref="CreateProjectedCrs"/> because transforms other than cartographic projections are not standardized.
    /// If the transform is an affine map performing a rotation, then any mixed axes must have identical units.
    /// </para>
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="baseCrs">The coordinate reference system to derive from.
    /// The number of axes must match the number of source dimensions of the conversion from base.</param>
    /// <param name="fromBase">The <see cref="ICoordinateOperationFactory.CreateDefiningConversion">defining
    /// conversion</see>.</param>
    /// <param name="derivedCs">The coordinate system for the derived CRS.
    /// The number of axes must match the number of target dimensions of the conversion from base.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createFittedCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    IDerivedCrs CreateDerivedCrs(
        IReadOnlyDictionary<string, object> properties,
        ISingleCrs baseCrs,
        IConversion fromBase,
        ICoordinateSystem derivedCs) =>
        throw new UnimplementedServiceException(this, typeof(IDerivedCrs));

    /// <summary>
    /// Creates a projected CRS.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The conversion shall contain the <see cref="ISingleOperation.ParameterValues">parameter values</see> required
    /// for the projection. It may or may not contain the corresponding “base to derived”
    /// <see cref="ICoordinateOperation.MathTransform">transform</see>, at user's choice. If a math transform is provided,
    /// this method may or may not use it at implementation choice.
    /// Otherwise this method shall create a math transform from the parameters.
    /// </para>
    /// <para>
    /// The supplied conversion should <em>not</em> include the operation steps for performing
    /// <see cref="ICoordinateSystemAxis.Unit">axis unit</see> conversions and change of axis order.
    /// Those operations shall be inferred by this method.
    /// </para>
    /// </remarks>
    /// <param name="properties">The name and other properties to give to the new object.
    /// The available properties are listed in <see cref="IObjectFactory"/>.</param>
    /// <param name="baseCrs">The geodetic (usually geographic) coordinate reference system to base the projection on.
    /// The number of axes must match the number of source dimensions of the conversion from base.</param>
    /// <param name="fromBase">The <see cref="ICoordinateOperationFactory.CreateDefiningConversion">defining
    /// conversion</see>.</param>
    /// <param name="derivedCs">The coordinate system for the projected CRS.
    /// The number of axes must match the number of target dimensions of the conversion from base.</param>
    /// <returns>The coordinate reference system for the given properties.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createProjectedCoordinateSystem", Obligation.Mandatory, Specification.Ogc01009)]
    IProjectedCrs CreateProjectedCrs(
        IReadOnlyDictionary<string, object> properties,
        IGeodeticCrs baseCrs,
        IConversion fromBase,
        ICartesianCs derivedCs) =>
        throw new UnimplementedServiceException(this, typeof(IProjectedCrs));

    /// <summary>
    /// Creates a CRS object from a GML string.
    /// </summary>
    /// <param name="xml">The coordinate reference system encoded in GML format.</param>
    /// <returns>The coordinate reference system for the given text.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createFromXML", Obligation.Mandatory, Specification.Ogc01009)]
    ICoordinateReferenceSystem CreateFromXml(string xml) =>
        throw new UnimplementedServiceException(Errors.CannotParse(this, "XML"));

    /// <summary>
    /// Creates a CRS object from a <i>Well-Known Text</i> (WKT).
    /// </summary>
    /// <remarks>
    /// The current standard, WKT 2, is defined by <see cref="Specification.Iso19162">ISO 19162</see>.
    /// The legacy format, WKT 1, was defined by <see cref="Specification.Ogc01009">OGC 01-009</see>.
    /// Implementations are encouraged, but not required, to recognize both versions.
    /// </remarks>
    /// <param name="wkt">The coordinate reference system encoded in Well-Known Text format.</param>
    /// <returns>The coordinate reference system for the given text.</returns>
    /// <exception cref="FactoryException">The object creation failed.</exception>
    [Uml("createFromWKT", Obligation.Mandatory, Specification.Ogc01009)]
    ICoordinateReferenceSystem CreateFromWkt(string wkt) =>
        throw new UnimplementedServiceException(Errors.CannotParse(this, "WKT"));
}
