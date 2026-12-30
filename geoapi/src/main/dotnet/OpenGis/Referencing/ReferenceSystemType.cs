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
using System.Linq;
using OpenGis.Annotation;
using OpenGis.Referencing.Crs;
using OpenGis.Referencing.Cs;
using OpenGis.Util;

namespace OpenGis.Referencing;

/// <summary>
/// Defines the type of reference system used.
/// </summary>
/// <seealso cref="IReferenceSystem.ReferenceSystemType"/>
[Uml("MD_ReferenceSystemTypeCode", Specification.Iso19115)]
public sealed class ReferenceSystemType : CodeList<ReferenceSystemType>
{
    // Conditions shared by many values. Must be declared before the predefined values.
    private static readonly Condition IsProjected = new SingleCondition(typeof(IProjectedCrs));
    private static readonly Condition IsEngineering = new SingleCondition(typeof(IEngineeringCrs));
    private static readonly Condition IsParametric = new SingleCondition(typeof(IParametricCrs));
    private static readonly Condition IsVertical = new SingleCondition(typeof(IVerticalCrs));
    private static readonly Condition IsTemporal = new SingleCondition(typeof(ITemporalCrs));
    private static readonly Condition IsGeographic2D = new SingleWithCsCondition(typeof(IGeodeticCrs), typeof(IEllipsoidalCs), 2);
    private static readonly Condition IsGeographic3D = new SingleWithCsCondition(typeof(IGeodeticCrs), typeof(IEllipsoidalCs), 3);
    private static readonly Condition IsProjected2D = new SingleWithCsCondition(typeof(IProjectedCrs), typeof(ICartesianCs), 2);

    /// <summary>
    /// Compound spatio-parametric coordinate reference system containing an
    /// engineering coordinate reference system and a parametric reference system.
    /// </summary>
    /// <remarks>Example: x, y, pressure.</remarks>
    [Uml("compoundEngineeringParametric", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundEngineeringParametric =
        new(nameof(CompoundEngineeringParametric), "compoundEngineeringParametric", new CompoundCondition(IsEngineering, IsParametric));

    /// <summary>
    /// Compound spatio-parametric-temporal coordinate reference system containing an
    /// engineering, a parametric and a temporal coordinate reference system.
    /// </summary>
    /// <remarks>Example: x, y, pressure, time.</remarks>
    [Uml("compoundEngineeringParametricTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundEngineeringParametricTemporal =
        new(nameof(CompoundEngineeringParametricTemporal), "compoundEngineeringParametricTemporal", new CompoundCondition(IsEngineering, IsParametric, IsTemporal));

    /// <summary>
    /// Compound spatio-temporal coordinate reference system containing an
    /// engineering coordinate reference system and a temporal reference system.
    /// </summary>
    /// <remarks>Example: x, y, time.</remarks>
    [Uml("compoundEngineeringTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundEngineeringTemporal =
        new(nameof(CompoundEngineeringTemporal), "compoundEngineeringTemporal", new CompoundCondition(IsEngineering, IsTemporal));

    /// <summary>
    /// Compound spatial reference system containing a horizontal engineering
    /// coordinate reference system and a vertical coordinate reference system.
    /// </summary>
    /// <remarks>Example: x, y, height.</remarks>
    [Uml("compoundEngineeringVertical", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundEngineeringVertical =
        new(nameof(CompoundEngineeringVertical), "compoundEngineeringVertical", new CompoundCondition(IsEngineering, IsVertical));

    /// <summary>
    /// Compound spatio-temporal coordinate reference system containing an
    /// engineering, a vertical, and a temporal coordinate reference system.
    /// </summary>
    /// <remarks>Example: x, y, height, time.</remarks>
    [Uml("compoundEngineeringVerticalTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundEngineeringVerticalTemporal =
        new(nameof(CompoundEngineeringVerticalTemporal), "compoundEngineeringVerticalTemporal", new CompoundCondition(IsEngineering, IsVertical, IsTemporal));

    /// <summary>
    /// Compound spatio-parametric coordinate reference system containing a 2D
    /// geographic horizontal coordinate reference system and a parametric reference system.
    /// </summary>
    /// <remarks>Example: latitude, longitude, pressure.</remarks>
    [Uml("compoundGeographic2DParametric", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundGeographic2DParametric =
        new(nameof(CompoundGeographic2DParametric), "compoundGeographic2DParametric", new CompoundCondition(IsGeographic2D, IsParametric));

    /// <summary>
    /// Compound spatio-parametric-temporal coordinate reference system containing a 2D
    /// geographic horizontal, a parametric and a temporal coordinate reference system.
    /// </summary>
    /// <remarks>Example: latitude, longitude, pressure, time.</remarks>
    [Uml("compoundGeographic2DParametricTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundGeographic2DParametricTemporal =
        new(nameof(CompoundGeographic2DParametricTemporal), "compoundGeographic2DParametricTemporal", new CompoundCondition(IsGeographic2D, IsParametric, IsTemporal));

    /// <summary>
    /// Compound spatio-temporal coordinate reference system containing a 2D geographic horizontal
    /// coordinate reference system and a temporal reference system.
    /// </summary>
    /// <remarks>Example: latitude, longitude, time.</remarks>
    [Uml("compoundGeographic2DTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundGeographic2DTemporal =
        new(nameof(CompoundGeographic2DTemporal), "compoundGeographic2DTemporal", new CompoundCondition(IsGeographic2D, IsTemporal));

    /// <summary>
    /// Compound coordinate reference system in which one constituent coordinate
    /// reference system is a horizontal geodetic coordinate reference system
    /// and one is a vertical coordinate reference system.
    /// </summary>
    /// <remarks>Example: latitude, longitude, [gravity related] height or depth.</remarks>
    [Uml("compoundGeographic2DVertical", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundGeographic2DVertical =
        new(nameof(CompoundGeographic2DVertical), "compoundGeographic2DVertical", new CompoundCondition(IsGeographic2D, IsVertical));

    /// <summary>
    /// Compound spatio-temporal coordinate reference system containing a 2D
    /// geographic horizontal, a vertical, and a temporal coordinate reference system.
    /// </summary>
    /// <remarks>Example: latitude, longitude, height, time.</remarks>
    [Uml("compoundGeographic2DVerticalTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundGeographic2DVerticalTemporal =
        new(nameof(CompoundGeographic2DVerticalTemporal), "compoundGeographic2DVerticalTemporal", new CompoundCondition(IsGeographic2D, IsVertical, IsTemporal));

    /// <summary>
    /// Compound spatio-temporal coordinate reference system containing a 3D
    /// geographic and temporal coordinate reference system.
    /// </summary>
    /// <remarks>Example: latitude, longitude, ellipsoidal height, time.</remarks>
    [Uml("compoundGeographic3DTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundGeographic3DTemporal =
        new(nameof(CompoundGeographic3DTemporal), "compoundGeographic3DTemporal", new CompoundCondition(IsGeographic3D, IsTemporal));

    /// <summary>
    /// Compound spatio-parametric coordinate reference system containing a
    /// projected horizontal coordinate reference system and a parametric reference system.
    /// </summary>
    /// <remarks>Example: easting, northing, density.</remarks>
    [Uml("compoundProjected2DParametric", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundProjected2DParametric =
        new(nameof(CompoundProjected2DParametric), "compoundProjected2DParametric", new CompoundCondition(IsProjected2D, IsParametric));

    /// <summary>
    /// Compound spatio-parametric-temporal coordinate reference system containing
    /// a projected horizontal, a parametric, and a temporal coordinate reference system.
    /// </summary>
    /// <remarks>Example: easting, northing, density, time.</remarks>
    [Uml("compoundProjected2DParametricTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundProjected2DParametricTemporal =
        new(nameof(CompoundProjected2DParametricTemporal), "compoundProjected2DParametricTemporal", new CompoundCondition(IsProjected2D, IsParametric, IsTemporal));

    /// <summary>
    /// Compound spatio-temporal reference system containing a projected horizontal and a temporal coordinate
    /// reference system.
    /// </summary>
    /// <remarks>Example: easting, northing, time.</remarks>
    [Uml("compoundProjectedTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundProjectedTemporal =
        new(nameof(CompoundProjectedTemporal), "compoundProjectedTemporal", new CompoundCondition(IsProjected, IsTemporal));

    /// <summary>
    /// Compound spatial reference system containing a horizontal projected coordinate
    /// reference system and a vertical coordinate reference.
    /// </summary>
    /// <remarks>Example: easting, northing, height or depth.</remarks>
    [Uml("compoundProjectedVertical", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundProjectedVertical =
        new(nameof(CompoundProjectedVertical), "compoundProjectedVertical", new CompoundCondition(IsProjected2D, IsVertical));

    /// <summary>
    /// Compound spatio-temporal coordinate reference system containing a projected horizontal,
    /// a vertical, and a temporal coordinate reference system.
    /// </summary>
    /// <remarks>Example: easting, northing, height, time.</remarks>
    [Uml("compoundProjectedVerticalTemporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType CompoundProjectedVerticalTemporal =
        new(nameof(CompoundProjectedVerticalTemporal), "compoundProjectedVerticalTemporal", new CompoundCondition(IsProjected2D, IsVertical, IsTemporal));

    /// <summary>
    /// Coordinate reference system based on an engineering datum (datum describing
    /// the relationship of a coordinate system to a local reference).
    /// </summary>
    [Uml("engineering", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType Engineering =
        new(nameof(Engineering), "engineering", IsEngineering);

    /// <summary>
    /// Engineering coordinate reference system in which the base representation
    /// of a moving object is specified.
    /// </summary>
    [Uml("engineeringDesign", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType EngineeringDesign =
        new(nameof(EngineeringDesign), "engineeringDesign", null);

    /// <summary>
    /// Coordinate reference system based on an image datum (engineering datum which
    /// defines the relationship of a coordinate reference system to an image).
    /// </summary>
    /// <remarks>Example: row, column.</remarks>
    [Uml("engineeringImage", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType EngineeringImage =
        new(nameof(EngineeringImage), "engineeringImage", new ImageCondition());

    /// <summary>
    /// Geodetic CRS having a 3D Cartesian coordinate system.
    /// </summary>
    /// <remarks>Example: [geocentric] X, Y, Z.</remarks>
    [Uml("geodeticGeocentric", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType GeodeticGeocentric =
        new(nameof(GeodeticGeocentric), "geodeticGeocentric", new SingleWithCsCondition(typeof(IGeodeticCrs), typeof(ICartesianCs), 3));

    /// <summary>
    /// Geodetic CRS having an ellipsoidal 2D coordinate system.
    /// </summary>
    [Uml("geodeticGeographic2D", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType GeodeticGeographic2D =
        new(nameof(GeodeticGeographic2D), "geodeticGeographic2D", IsGeographic2D);

    /// <summary>
    /// Geodetic CRS having an ellipsoidal 3D coordinate system.
    /// </summary>
    [Uml("geodeticGeographic3D", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType GeodeticGeographic3D =
        new(nameof(GeodeticGeographic3D), "geodeticGeographic3D", IsGeographic3D);

    /// <summary>
    /// Spatial reference in the form of a label or code that identifies a location.
    /// </summary>
    /// <remarks>Example: post code.</remarks>
    // TODO: add the condition with the reference system using identifiers (ISO 19112), not yet ported.
    [Uml("geographicIdentifier", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType GeographicIdentifier =
        new(nameof(GeographicIdentifier), "geographicIdentifier", null);

    /// <summary>
    /// Set of Linear Referencing Methods and the policies, records and procedures
    /// for implementing them reference system that identifies a location by reference
    /// to a segment of a linear geographic feature and distance along that segment from a given point.
    /// </summary>
    /// <remarks>Example: x km along road.</remarks>
    [Uml("linear", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType Linear =
        new(nameof(Linear), "linear", new SingleWithCsCondition(typeof(IEngineeringCrs), typeof(ILinearCs), 0));

    /// <summary>
    /// Coordinate reference system based on a parametric datum (datum describing
    /// the relationship of parametric coordinate reference system to an object).
    /// </summary>
    /// <remarks>Example: pressure.</remarks>
    [Uml("parametric", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType Parametric =
        new(nameof(Parametric), "parametric", IsParametric);

    /// <summary>
    /// Coordinate reference system derived from a two dimensional geodetic coordinate
    /// reference system by applying a map projection.
    /// </summary>
    /// <remarks>Example: easting, northing.</remarks>
    [Uml("projected", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType Projected =
        new(nameof(Projected), "projected", IsProjected);

    /// <summary>
    /// Reference system against which time is measured.
    /// </summary>
    /// <remarks>Example: time.</remarks>
    [Uml("temporal", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType Temporal =
        new(nameof(Temporal), "temporal", IsTemporal);

    /// <summary>
    /// One-dimensional coordinate reference system based on a vertical datum.
    /// Vertical datums describe the relation of gravity-related heights or depths to the planet.
    /// </summary>
    /// <remarks>Example: height or depths.</remarks>
    [Uml("vertical", Obligation.Conditional, Specification.Iso19115)]
    public static readonly ReferenceSystemType Vertical =
        new(nameof(Vertical), "vertical", IsVertical);

    // Must be declared after all predefined values.
    private static ReferenceSystemType[] values = InitialValues(
        CompoundEngineeringParametric,
        CompoundEngineeringParametricTemporal,
        CompoundEngineeringTemporal,
        CompoundEngineeringVertical,
        CompoundEngineeringVerticalTemporal,
        CompoundGeographic2DParametric,
        CompoundGeographic2DParametricTemporal,
        CompoundGeographic2DTemporal,
        CompoundGeographic2DVertical,
        CompoundGeographic2DVerticalTemporal,
        CompoundGeographic3DTemporal,
        CompoundProjected2DParametric,
        CompoundProjected2DParametricTemporal,
        CompoundProjectedTemporal,
        CompoundProjectedVertical,
        CompoundProjectedVerticalTemporal,
        Linear,
        EngineeringImage,
        EngineeringDesign,
        Engineering,        // Must be after the other engineering types, because the first match is used.
        GeodeticGeocentric,
        GeodeticGeographic2D,
        GeodeticGeographic3D,
        GeographicIdentifier,
        Parametric,
        Projected,
        Temporal,
        Vertical);

    /// <summary>
    /// The condition for checking whether an object is an instance of this reference system type,
    /// or null if unknown.
    /// </summary>
    private readonly Condition? condition;

    private ReferenceSystemType(string name, string? identifier, Condition? condition)
        : base(name, identifier)
    {
        this.condition = condition;
    }

    /// <summary>
    /// Gets all <see cref="ReferenceSystemType"/> values: the predefined ones,
    /// followed by those added by the <c>ValueOf(…)</c> and <see cref="Compound"/> methods.
    /// </summary>
    public static IReadOnlyList<ReferenceSystemType> Values => GetValues(ref values);

    /// <inheritdoc/>
    public override IReadOnlyList<ReferenceSystemType> Family => Values;

    /// <summary>
    /// Returns the value that matches the given name, or creates a new value if there is no match.
    /// The comparison ignores case and characters other than letters and digits.
    /// If a new value is created, <see cref="IsInstance"/> always returns <see langword="false"/> for that value.
    /// </summary>
    /// <param name="name">The name of the value to get or create.</param>
    /// <returns>A value matching the given name.</returns>
    public static ReferenceSystemType ValueOf(string name) =>
        ValueOf(ref values, name, static n => new ReferenceSystemType(n, null, null));

    /// <summary>
    /// Returns the value that matches the given name and condition, or creates a new value if there is no match.
    /// The given predicate is executed by <see cref="IsInstance"/> for deciding if a given reference system
    /// is an instance of the returned type.
    /// </summary>
    /// <param name="name">The name of the value to get or create.</param>
    /// <param name="condition">The condition for checking whether an object is an instance of the type.</param>
    /// <returns>A value matching the given name and condition.</returns>
    /// <exception cref="ArgumentException">A value already exists for the given name
    /// but with a different condition.</exception>
    public static ReferenceSystemType ValueOf(string name, Predicate<IReferenceSystem> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return ValueOf(name, new CustomCondition(condition));
    }

    /// <summary>
    /// Returns the value that matches the given name and interface, or creates a new value if there is no match.
    /// The <see cref="IsInstance"/> method will return <see langword="true"/> for all reference systems
    /// that are instances of the given interface.
    /// </summary>
    /// <param name="name">The name of the value to get or create.</param>
    /// <param name="type">The interface that reference systems of the returned type shall implement.</param>
    /// <returns>A value matching the given name and interface.</returns>
    /// <exception cref="ArgumentException">A value already exists for the given name but with a different condition,
    /// or the given type is not assignable to <see cref="IReferenceSystem"/>.</exception>
    public static ReferenceSystemType ValueOf(string name, Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        if (!typeof(IReferenceSystem).IsAssignableFrom(type))
        {
            throw new ArgumentException($"{type.Name} is not a type of reference system.", nameof(type));
        }

        return ValueOf(name, new SingleCondition(type));
    }

    private static ReferenceSystemType ValueOf(string name, Condition condition)
    {
        ReferenceSystemType value = ValueOf(ref values, name, n => new ReferenceSystemType(n, null, condition));
        return condition.Equals(value.condition) ? value :
            throw new ArgumentException($"{value.Name} already exists with a different condition.", nameof(name));
    }

    /// <summary>
    /// Returns the value that matches the given name and components, or creates a new value if there is no match.
    /// The <see cref="IsInstance"/> method will return <see langword="true"/> for instances of
    /// <see cref="ICompoundCrs"/> with the components identified by this value followed by the components
    /// identified by <paramref name="more"/>.
    /// </summary>
    /// <param name="name">The name of the value to get or create.</param>
    /// <param name="more">The components to append after the components of this type.</param>
    /// <returns>A value matching the given name and components.</returns>
    /// <exception cref="InvalidOperationException">This value or <paramref name="more"/>
    /// does not have a condition.</exception>
    /// <exception cref="ArgumentException">A value already exists for the given name
    /// but with a different condition.</exception>
    public ReferenceSystemType Compound(string name, ReferenceSystemType more)
    {
        ArgumentNullException.ThrowIfNull(more);
        return ValueOf(name, new CompoundCondition([.. GetComponents(), .. more.GetComponents()]));
    }

    /// <summary>
    /// Returns the conditions of all components of this type.
    /// </summary>
    private Condition[] GetComponents() => condition switch
    {
        null => throw new InvalidOperationException($"{Name} has no condition."),
        CompoundCondition compound => compound.Components,
        _ => [condition],
    };

    /// <summary>
    /// Checks whether the given reference system is an instance of this type.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This method always checks the type of the given reference system and, in the case of <see cref="ICompoundCrs"/>,
    /// the type of each component. It may also check the type and the number of dimensions of the coordinate system.
    /// Examples:
    /// </para>
    /// <list type="bullet">
    ///   <item>For <see cref="Vertical"/>, the candidate shall be an <see cref="IVerticalCrs"/>.</item>
    ///   <item>For <see cref="GeodeticGeocentric"/>, the candidate shall be an <see cref="IGeodeticCrs"/>
    ///     and the coordinate system shall be a three-dimensional <see cref="ICartesianCs"/>.</item>
    ///   <item>For <see cref="GeodeticGeographic2D"/>, the candidate shall be an <see cref="IGeodeticCrs"/>
    ///     and the coordinate system shall be a two-dimensional <see cref="IEllipsoidalCs"/>.</item>
    ///   <item>For <see cref="CompoundGeographic2DVertical"/>, the candidate shall be an <see cref="ICompoundCrs"/>,
    ///     the first component shall match <see cref="GeodeticGeographic2D"/>
    ///     and the second component shall match <see cref="Vertical"/>.</item>
    /// </list>
    /// </remarks>
    /// <param name="candidate">The reference system to check, or <see langword="null"/>.</param>
    /// <returns>Whether the given reference system is non-null and an instance of the type
    /// described by this value.</returns>
    public bool IsInstance(IReferenceSystem? candidate) =>
        candidate is not null && condition is not null && condition.Test(candidate);

    /// <summary>
    /// A test of whether an object is a reference system of the expected type.
    /// Subclasses are records in order to be comparable by value.
    /// </summary>
    private abstract record Condition
    {
        internal abstract bool Test(IReferenceSystem candidate);
    }

    /// <summary>
    /// A user-specified test.
    /// </summary>
    private sealed record CustomCondition(Predicate<IReferenceSystem> Predicate) : Condition
    {
        internal override bool Test(IReferenceSystem candidate) => Predicate(candidate);
    }

    /// <summary>
    /// A test of whether an object is an instance of the given interface.
    /// </summary>
    private record SingleCondition(Type ReferenceSystem) : Condition
    {
        internal override bool Test(IReferenceSystem candidate) => ReferenceSystem.IsInstanceOfType(candidate);
    }

    /// <summary>
    /// A test of whether an object is a CRS associated to a coordinate system of the expected type and dimension.
    /// A dimension of 0 means any number of dimensions.
    /// </summary>
    private sealed record SingleWithCsCondition(Type ReferenceSystem, Type CoordinateSystem, int Dimension)
        : SingleCondition(ReferenceSystem)
    {
        internal override bool Test(IReferenceSystem candidate) =>
            base.Test(candidate) &&
            candidate is ICoordinateReferenceSystem { CoordinateSystem: var cs } &&
            (Dimension == 0 || cs.Dimension == Dimension) &&
            CoordinateSystem.IsInstanceOfType(cs);
    }

    /// <summary>
    /// A test of whether an object is an engineering CRS associated to image axes.
    /// </summary>
    private sealed record ImageCondition() : SingleCondition(typeof(IEngineeringCrs))
    {
        internal override bool Test(IReferenceSystem candidate) =>
            candidate is IEngineeringCrs { CoordinateSystem: IAffineCs { Dimension: 2 } cs } &&
            IsForImage(cs.GetAxis(0)) && IsForImage(cs.GetAxis(1));

        /// <summary>
        /// Tests whether the given axis has a column, row or display orientation.
        /// </summary>
        private static bool IsForImage(ICoordinateSystemAxis axis) =>
            axis.Direction.Ordinal >= AxisDirection.ColumnPositive.Ordinal &&
            axis.Direction.Ordinal <= AxisDirection.DisplayDown.Ordinal;
    }

    /// <summary>
    /// A test of whether an object is a compound CRS with the expected components, in order.
    /// </summary>
    private sealed record CompoundCondition(params Condition[] Components) : Condition
    {
        internal override bool Test(IReferenceSystem candidate)
        {
            if (candidate is not ICompoundCrs { SingleComponents: var singles } || singles.Count != Components.Length)
            {
                return false;
            }

            for (int i = 0; i < Components.Length; i++)
            {
                if (!Components[i].Test(singles[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public bool Equals(CompoundCondition? other) =>
            other is not null && Components.SequenceEqual(other.Components);

        public override int GetHashCode()
        {
            var hash = default(HashCode);
            foreach (Condition component in Components)
            {
                hash.Add(component);
            }

            return hash.ToHashCode();
        }
    }
}
