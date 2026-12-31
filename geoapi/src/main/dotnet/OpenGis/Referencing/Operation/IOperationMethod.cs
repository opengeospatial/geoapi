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
using OpenGis.Parameter;

namespace OpenGis.Referencing.Operation;

/// <summary>
/// Algorithm or procedure used to perform a coordinate operation.
/// Most operation methods use a number of operation <see cref="IParameterDescriptor">parameters</see>,
/// although some coordinate conversions use none.
/// </summary>
/// <remarks>
/// <para>
/// Each <see cref="ICoordinateOperation">coordinate operation</see> using the method assigns
/// <see cref="IParameterValue">values</see> to these parameters.
/// </para>
/// <para>
/// As this type comes close to the heart of any coordinate transformation software, it is recommended to make extensive
/// use of <see cref="IIdentifiedObject.Identifiers">identifiers</see>, referencing well-known datasets wherever possible.
/// The <see cref="IIdentifiedObject.Name">name</see> may be ambiguous because there is yet no standard way of spelling or
/// naming the various coordinate operation methods. Some recommended EPSG identifiers are reproduced below
/// (see <see cref="Specification.Iso19162">ISO 19162</see> or the <a href="https://epsg.org/">EPSG repository</a>
/// for a more complete list):
/// </para>
/// <list type="table">
///   <listheader><term>EPSG identifier</term><description>Name (alias)</description></listheader>
///   <item><term>9822</term><description>Albers Equal Area (Albers)</description></item>
///   <item><term>9812</term><description>Hotine Oblique Mercator (variant A) (Rectified skew orthomorphic)</description></item>
///   <item><term>9815</term><description>Hotine Oblique Mercator (variant B) (Rectified skew orthomorphic)</description></item>
///   <item><term>9820</term><description>Lambert Azimuthal Equal Area (Lambert Equal Area)</description></item>
///   <item><term>9801</term><description>Lambert Conic Conformal (1SP) (Lambert Conic Conformal)</description></item>
///   <item><term>9802</term><description>Lambert Conic Conformal (2SP) (Lambert Conic Conformal)</description></item>
///   <item><term>9804</term><description>Mercator (variant A) (Mercator)</description></item>
///   <item><term>9805</term><description>Mercator (variant B) (Mercator)</description></item>
///   <item><term>9809</term><description>Oblique stereographic (Double stereographic)</description></item>
///   <item><term>9807</term><description>Transverse Mercator (Gauss-Boaga / Gauss-Krüger)</description></item>
/// </list>
/// <para>
/// For example, the operation method named "Mercator (variant A)" (EPSG:9804) declares the "Latitude of natural origin"
/// and "Longitude of natural origin" parameters in degrees, "Scale factor at natural origin" as a dimensionless number,
/// and "False easting" and "False northing" in metres. Implementations can optionally assign
/// <see cref="IParameterDescriptor.DefaultValue">default values</see> to those parameters.
/// </para>
/// </remarks>
/// <seealso cref="ICoordinateOperation"/>
/// <seealso cref="IMathTransformFactory.GetAvailableMethods"/>
/// <seealso cref="ICoordinateOperationAuthorityFactory.CreateOperationMethod"/>
/// <seealso cref="ICoordinateOperationFactory.CreateOperationMethod"/>
[Uml("OperationMethod", Specification.Iso19111)]
public interface IOperationMethod : IIdentifiedObject
{
    /// <summary>
    /// Key for the <c>"formula"</c> property. It sets the value to be returned by <see cref="Formula"/>.
    /// </summary>
    const string FormulaKey = "formula";

    /// <summary>
    /// Gets the formula(s) or procedure used by this operation method. This may be a reference to a publication.
    /// Note that the operation method may not be analytic, in which case this attribute references or contains
    /// the procedure, not an analytic formula.
    /// </summary>
    [Uml("formulaReference", Obligation.Mandatory, Specification.Iso19111)]
    IFormula Formula { get; }

    /// <summary>
    /// Gets the set of parameters.
    /// If the operation has no parameter, then this property shall be an empty group (never <see langword="null"/>).
    /// </summary>
    /// <remarks>
    /// <b>Departure from ISO 19111 (ease of use):</b> the sequence of <see cref="IGeneralParameterDescriptor"/> is
    /// replaced by an <see cref="IParameterDescriptorGroup"/> because it provides methods for fetching parameters
    /// by their names.
    /// </remarks>
    /// <seealso cref="ISingleOperation.ParameterValues"/>
    [Uml("parameter", Obligation.Optional, Specification.Iso19111)]
    IParameterDescriptorGroup Parameters { get; }
}
