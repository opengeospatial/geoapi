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
using OpenGis.Metadata.Citation;
using OpenGis.Util;

namespace OpenGis.Referencing;

/// <summary>
/// Base interface for all authority factories.
/// An <em>authority</em> is an organization that maintains definitions of authority codes.
/// An <em>authority code</em> is a compact string defined by an authority to reference
/// a particular referencing object.
/// </summary>
/// <remarks>
/// For example, the <a href="https://epsg.org">EPSG geodetic registry</a> is a database of coordinate reference
/// systems, and other spatial referencing objects, where each object has a code number ID.
/// For example, the EPSG code for a "WGS84 Lat/Lon" CRS is "4326".
/// </remarks>
[Uml("CS_CoordinateSystemAuthorityFactory", Specification.Ogc01009)]
public interface IAuthorityFactory : IFactory
{
    /// <summary>
    /// Gets the organization or party responsible for definition and maintenance of the database.
    /// </summary>
    /// <exception cref="FactoryException">An error occurred while fetching the authority.</exception>
    [Uml("getAuthority", Obligation.Mandatory, Specification.Ogc01009)]
    ICitation Authority { get; }

    /// <summary>
    /// Returns the set of authority codes for objects of the given type.
    /// The <paramref name="type"/> argument specifies the base type of identified objects.
    /// </summary>
    /// <remarks>
    /// <para>
    /// For example, if this factory creates coordinate reference systems (CRS) and the given type is the base interface
    /// of all CRS, then this method should return the authority codes of geographic, projected, vertical, temporal
    /// and any other CRS. By contrast, if the given type is the projected CRS interface, then this method
    /// should return only the authority codes of projected CRS.
    /// </para>
    /// <para>
    /// <b>Departure (extension):</b> this method is not part of the OGC specification but has been added
    /// as a way to publish the capabilities of a factory.
    /// </para>
    /// </remarks>
    /// <param name="type">The type of referencing objects for which to get authority codes.
    /// Shall be <see cref="IIdentifiedObject"/> or a subtype.</param>
    /// <returns>The set of authority codes for referencing objects of the given type.</returns>
    /// <exception cref="ArgumentException"><paramref name="type"/> is not assignable
    /// to <see cref="IIdentifiedObject"/>.</exception>
    /// <exception cref="FactoryException">Access to the underlying database failed.</exception>
    IReadOnlySet<string> GetAuthorityCodes(Type type);

    /// <summary>
    /// Returns a textual description of the object corresponding to a code.
    /// The description may be used in graphical user interfaces.
    /// </summary>
    /// <remarks>
    /// The <paramref name="type"/> argument can be used for resolving ambiguities,
    /// for example if a CRS and a datum have the same code.
    /// If no object is found for the given type and code, then this method may return <see langword="null"/>
    /// or throw <see cref="NoSuchAuthorityCodeException"/>, at implementation choice.
    /// If an object is found but has no textual description, then this method shall return <see langword="null"/>.
    /// The default implementation always returns <see langword="null"/>.
    /// </remarks>
    /// <param name="type">The type of object for which to get a description.
    /// Shall be <see cref="IIdentifiedObject"/> or a subtype.</param>
    /// <param name="code">The value allocated by the authority for an object of the given type.</param>
    /// <returns>A description of the object, or <see langword="null"/> if the object has no description.</returns>
    /// <exception cref="NoSuchAuthorityCodeException">The specified code was not found.</exception>
    /// <exception cref="FactoryException">The query failed for some other reason.</exception>
    [Uml("descriptionText", Obligation.Optional, Specification.Ogc01009)]
    IInternationalString? GetDescriptionText(Type type, string code) => null;
}
