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
using OpenGis.Referencing.Cs;

namespace OpenGis.Conformance;

/// <summary>
/// Validates coordinate systems and their axes.
/// </summary>
public class CoordinateSystemValidator : ReferencingValidator
{
    /// <summary>
    /// The geographic directions in clockwise order, starting from North.
    /// The angle between two consecutive directions is 22.5°.
    /// </summary>
    private static readonly AxisDirection[] Compass =
    [
        AxisDirection.North, AxisDirection.NorthNorthEast, AxisDirection.NorthEast, AxisDirection.EastNorthEast,
        AxisDirection.East, AxisDirection.EastSouthEast, AxisDirection.SouthEast, AxisDirection.SouthSouthEast,
        AxisDirection.South, AxisDirection.SouthSouthWest, AxisDirection.SouthWest, AxisDirection.WestSouthWest,
        AxisDirection.West, AxisDirection.WestNorthWest, AxisDirection.NorthWest, AxisDirection.NorthNorthWest,
    ];

    /// <summary>
    /// Creates a new validator.
    /// </summary>
    /// <param name="container">The validators to use for validating other kinds of objects.</param>
    public CoordinateSystemValidator(ValidatorContainer container)
        : base(container)
    {
    }

    /// <summary>
    /// Validates a coordinate system with the methods for its types.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Dispatch(ICoordinateSystem? value)
    {
        if (value is null)
        {
            return;
        }
        if (value is ICartesianCs cartesian)
        {
            Validate(cartesian);
        }
        else if (value is IAffineCs affine)
        {
            Validate(affine);
        }
        Validate(value as IEllipsoidalCs);
        Validate(value as ISphericalCs);
        Validate(value as ICylindricalCs);
        Validate(value as IPolarCs);
        Validate(value as ILinearCs);
        Validate(value as IVerticalCs);
        Validate(value as ITemporalCs);
        Validate(value as IParametricCs);
        if (value is not (IAffineCs or IEllipsoidalCs or ISphericalCs or ICylindricalCs or IPolarCs
            or ILinearCs or IVerticalCs or ITemporalCs or IParametricCs))
        {
            // May be an ordinal coordinate system, which has no unit and no GeoAPI interface.
            ValidateIdentifiedObject(value);
            ValidateAxes(value, isUnitRequired: false);
        }
    }

    /// <summary>
    /// Validates an axis. A missing unit is accepted here, because it is allowed in some coordinate systems.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(ICoordinateSystemAxis? value)
    {
        if (value is null)
        {
            return;
        }
        ValidateIdentifiedObject(value);
        Mandatory(value.Abbreviation, "CoordinateSystemAxis: shall have an abbreviation.");
        Mandatory(value.Direction, "CoordinateSystemAxis: shall have a direction.");
        Require(value.MinimumValue <= value.MaximumValue,
            "CoordinateSystemAxis: the minimum value shall not be greater than the maximum value, or NaN.");
    }

    /// <summary>
    /// Validates an affine coordinate system, which has 2 or 3 dimensions.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IAffineCs? value) => ValidateCoordinateSystem(value, "AffineCS", 2, 3);

    /// <summary>
    /// Validates a Cartesian coordinate system, which has 2 or 3 perpendicular axes.
    /// Directions that cannot be compared, for example <see cref="AxisDirection.North"/>
    /// with <see cref="AxisDirection.Future"/>, are ignored.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(ICartesianCs? value)
    {
        if (value is null)
        {
            return;
        }
        ValidateCoordinateSystem(value, "CartesianCS", 2, 3);
        for (int i = 1; i < value.Dimension; i++)
        {
            for (int j = 0; j < i; j++)
            {
                RequirePerpendicular(value.GetAxis(j)?.Direction, value.GetAxis(i)?.Direction);
            }
        }
    }

    /// <summary>
    /// Validates an ellipsoidal coordinate system, which has 2 or 3 dimensions.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IEllipsoidalCs? value) => ValidateCoordinateSystem(value, "EllipsoidalCS", 2, 3);

    /// <summary>
    /// Validates a spherical coordinate system, which has 2 or 3 dimensions.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(ISphericalCs? value) => ValidateCoordinateSystem(value, "SphericalCS", 2, 3);

    /// <summary>
    /// Validates a cylindrical coordinate system, which has 3 dimensions.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(ICylindricalCs? value) => ValidateCoordinateSystem(value, "CylindricalCS", 3, 3);

    /// <summary>
    /// Validates a polar coordinate system, which has 2 dimensions.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IPolarCs? value) => ValidateCoordinateSystem(value, "PolarCS", 2, 2);

    /// <summary>
    /// Validates a linear coordinate system, which has 1 dimension.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(ILinearCs? value) => ValidateCoordinateSystem(value, "LinearCS", 1, 1);

    /// <summary>
    /// Validates a vertical coordinate system, which has 1 dimension.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IVerticalCs? value) => ValidateCoordinateSystem(value, "VerticalCS", 1, 1);

    /// <summary>
    /// Validates a temporal coordinate system, which has 1 dimension.
    /// The unit is required only if the coordinates are measures.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(ITemporalCs? value)
    {
        if (value is null)
        {
            return;
        }
        Mandatory(value.CoordinateType, "TemporalCS: shall have a coordinate type.");
        ValidateCoordinateSystem(value, "TemporalCS", 1, 1, value.CoordinateType == CoordinateDataType.Measure);
    }

    /// <summary>
    /// Validates a parametric coordinate system, which has 1 dimension.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IParametricCs? value) => ValidateCoordinateSystem(value, "ParametricCS", 1, 1);

    /// <summary>
    /// Validates the properties common to all coordinate systems, then the number of dimensions.
    /// </summary>
    private void ValidateCoordinateSystem(
        ICoordinateSystem? value, string type, int minimum, int maximum, bool isUnitRequired = true)
    {
        if (value is not null)
        {
            ValidateIdentifiedObject(value);
            RequireBetween(minimum, maximum, value.Dimension, $"{type}: wrong number of dimensions.");
            ValidateAxes(value, isUnitRequired);
        }
    }

    /// <summary>
    /// Validates each axis of a coordinate system.
    /// </summary>
    private void ValidateAxes(ICoordinateSystem value, bool isUnitRequired)
    {
        Require(value.Dimension > 0, "CoordinateSystem: the number of dimensions shall be greater than zero.");
        for (int i = 0; i < value.Dimension; i++)
        {
            ICoordinateSystemAxis axis = value.GetAxis(i);
            Mandatory(axis, "CoordinateSystem: axes shall not be null.");
            Validate(axis);
            if (isUnitRequired && axis is not null)
            {
                Mandatory(axis.Unit, "CoordinateSystemAxis: shall have a unit.");
            }
        }
    }

    /// <summary>
    /// Verifies that two directions are perpendicular, if they can be compared.
    /// </summary>
    private static void RequirePerpendicular(AxisDirection? first, AxisDirection? second)
    {
        if (first is null || second is null || first == AxisDirection.Unspecified || second == AxisDirection.Unspecified)
        {
            return;
        }
        Require(first != second, $"CartesianCS: two axes have the {first} direction.");
        Require(first.Opposite != second, $"CartesianCS: the {first} and {second} axes are not perpendicular.");
        int i = Array.IndexOf(Compass, first);
        int j = Array.IndexOf(Compass, second);
        // Opposite directions are already excluded, so a multiple of 4 × 22.5° is a right angle.
        Require(i < 0 || j < 0 || (i - j) % 4 == 0, $"CartesianCS: the {first} and {second} axes are not perpendicular.");
    }
}
