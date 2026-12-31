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
using OpenGis.Parameter;
using OpenGis.Util.Measure;

namespace OpenGis.Conformance;

/// <summary>
/// Validates parameter descriptors, parameter values and groups of parameters.
/// </summary>
public class ParameterValidator : ReferencingValidator
{
    /// <summary>
    /// Relative tolerance for the comparison of a value with a bound after a unit conversion.
    /// </summary>
    private const double ConversionTolerance = 1E-9;

    /// <summary>
    /// Creates a new validator.
    /// </summary>
    /// <param name="container">The validators to use for validating other kinds of objects.</param>
    public ParameterValidator(ValidatorContainer container)
        : base(container)
    {
    }

    /// <summary>
    /// Validates a descriptor with the method for its type.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Dispatch(IGeneralParameterDescriptor? value)
    {
        Validate(value as IParameterDescriptor);
        Validate(value as IParameterDescriptorGroup);
        if (value is not (null or IParameterDescriptor or IParameterDescriptorGroup))
        {
            ValidateDescriptor(value);
        }
    }

    /// <summary>
    /// Validates a parameter value or a group of values with the method for its type.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Dispatch(IGeneralParameterValue? value)
    {
        Validate(value as IParameterValue);
        Validate(value as IParameterValueGroup);
        if (value is not (null or IParameterValue or IParameterValueGroup))
        {
            Mandatory(value.Descriptor, "GeneralParameterValue: shall have a descriptor.");
            Dispatch(value.Descriptor);
        }
    }

    /// <summary>
    /// Validates the descriptor of a single parameter. The minimum, maximum, default and valid values
    /// must be instances of the value class, and the default value must be inside the range.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IParameterDescriptor? value)
    {
        if (value is null)
        {
            return;
        }
        ValidateDescriptor(value);
        Type valueClass = value.ValueClass;
        Mandatory(value.ValueType, "ParameterDescriptor: shall have a value type.");
        Container.Naming.Dispatch(value.ValueType);
        Mandatory(valueClass, "ParameterDescriptor: shall have a value class.");

        if (value.ValidValues is { } validValues)
        {
            ValidateEquality("ParameterDescriptor.ValidValues", validValues);
            foreach (object? element in validValues)
            {
                RequireInstance(valueClass, element, "ParameterDescriptor: unexpected type of valid value.");
            }
        }
        IComparable? minimum = value.MinimumValue;
        IComparable? maximum = value.MaximumValue;
        RequireInstance(valueClass, minimum, "ParameterDescriptor: unexpected type of minimum value.");
        RequireInstance(valueClass, maximum, "ParameterDescriptor: unexpected type of maximum value.");
        Require(minimum is null || maximum is null || Compare(minimum, maximum) <= 0,
            $"ParameterDescriptor: the minimum value ({minimum}) shall not be greater than the maximum value ({maximum}).");

        object? defaultValue = value.DefaultValue;
        RequireInstance(valueClass, defaultValue, "ParameterDescriptor: unexpected type of default value.");
        RequireInRange(minimum, maximum, defaultValue, "ParameterDescriptor: the default value is outside the range.");

        RequireBetween(0, 1, value.MinimumOccurs, "ParameterDescriptor: illegal minimum occurrences.");
        RequireBetween(1, 1, value.MaximumOccurs, "ParameterDescriptor: illegal maximum occurrences.");
    }

    /// <summary>
    /// Validates the descriptor of a group, then the descriptors that it contains.
    /// Each descriptor must be found by its name. The group can be empty.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IParameterDescriptorGroup? value)
    {
        if (value is null)
        {
            return;
        }
        ValidateDescriptor(value);
        ValidateCollection("ParameterDescriptorGroup.Descriptors", value.Descriptors, descriptor =>
        {
            Dispatch(descriptor);
            if (descriptor.Name?.Code is { } name)
            {
                Require(descriptor.Equals(Find(value.GetDescriptor, name, "ParameterDescriptorGroup")),
                    $"ParameterDescriptorGroup: GetDescriptor(\"{name}\") is not consistent with the list of descriptors.");
            }
        });
        Require(value.MinimumOccurs >= 0, "ParameterDescriptorGroup: the minimum occurrences shall not be negative.");
        Require(value.MaximumOccurs >= value.MinimumOccurs,
            "ParameterDescriptorGroup: the maximum occurrences shall not be less than the minimum occurrences.");
    }

    /// <summary>
    /// Validates a parameter value and its descriptor. If the value and the descriptor have different units,
    /// then the value is converted before the comparison with the minimum and maximum values.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IParameterValue? value)
    {
        if (value is null)
        {
            return;
        }
        IParameterDescriptor descriptor = value.Descriptor;
        Mandatory(descriptor, "ParameterValue: shall have a descriptor.");
        Validate(descriptor);
        if (descriptor is null || value.Value is not { } content)
        {
            return;
        }
        RequireInstance(descriptor.ValueClass, content, "ParameterValue: unexpected type of value.");
        const string message = "ParameterValue: the value is outside the range.";
        if (value.Unit is { } actual && descriptor.Unit is { } expected && !actual.Equals(expected))
        {
            if (content is double)
            {
                double converted = ConvertTo(value, expected);
                RequireBetween(Bound(descriptor.MinimumValue, -1), Bound(descriptor.MaximumValue, 1), converted, message);
            }
        }
        else
        {
            RequireInRange(descriptor.MinimumValue, descriptor.MaximumValue, content, message);
            Require(descriptor.ValidValues?.Contains(content) ?? true, $"ParameterValue: {content} is not one of the valid values.");
        }
    }

    /// <summary>
    /// Validates a group of values and its descriptor, then the values that it contains.
    /// Each value must be found by its name, and must be described by the descriptor of the group.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IParameterValueGroup? value)
    {
        if (value is null)
        {
            return;
        }
        IParameterDescriptorGroup group = value.Descriptor;
        Mandatory(group, "ParameterValueGroup: shall have a descriptor.");
        Validate(group);
        ValidateCollection("ParameterValueGroup.Values", value.Values, element =>
        {
            Dispatch(element);
            if (element.Descriptor?.Name?.Code is not { } name)
            {
                return;     // Already reported by the validation of the element.
            }
            Require(group is null || element.Descriptor.Equals(Find(group.GetDescriptor, name, "ParameterDescriptorGroup")),
                $"ParameterValueGroup: the descriptor of \"{name}\" is not consistent with the descriptor of the group.");
            Require(element is not IParameterValue || element.Equals(Find(value.GetParameter, name, "ParameterValueGroup")),
                $"ParameterValueGroup: GetParameter(\"{name}\") is not consistent with the list of values.");
        });
    }

    /// <summary>
    /// Validates the properties common to all descriptors.
    /// </summary>
    private void ValidateDescriptor(IGeneralParameterDescriptor value)
    {
        ValidateIdentifiedObject(value);
        Container.Naming.Validate(value.Description);
    }

    /// <summary>
    /// Searches for an element by its name, and reports a missing element as a conformance error.
    /// </summary>
    private static T Find<T>(Func<string, T> search, string name, string type)
    {
        try
        {
            return search(name);
        }
        catch (ParameterNotFoundException e)
        {
            throw new ConformanceException($"{type}: \"{name}\" is in the group but is not found by its name.", e);
        }
    }

    /// <summary>
    /// Verifies the type of a value. Null values are ignored.
    /// </summary>
    private static void RequireInstance(Type? type, object? value, string message) =>
        Require(type is null || value is null || type.IsInstanceOfType(value),
            $"{message} Expected {type} but got {value?.GetType()}.");

    /// <summary>
    /// Verifies that a value is between the given bounds. Null bounds and null values are ignored.
    /// </summary>
    private static void RequireInRange(IComparable? minimum, IComparable? maximum, object? value, string message)
    {
        if (value is not null)
        {
            Require(minimum is null || Compare(minimum, value) <= 0, $"{message} {value} is less than {minimum}.");
            Require(maximum is null || Compare(maximum, value) >= 0, $"{message} {value} is greater than {maximum}.");
        }
    }

    /// <summary>
    /// Compares two values, and reports values that are not comparable as a conformance error.
    /// </summary>
    private static int Compare(IComparable first, object second)
    {
        try
        {
            return first.CompareTo(second);
        }
        catch (ArgumentException e)
        {
            throw new ConformanceException($"The {first} and {second} parameter values are not comparable.", e);
        }
    }

    /// <summary>
    /// Returns a parameter value in the unit of the descriptor.
    /// </summary>
    private static double ConvertTo(IParameterValue value, IUnitOfMeasure unit)
    {
        try
        {
            return value.DoubleValue(unit);
        }
        catch (Exception e) when (e is InvalidOperationException or ArgumentException)
        {
            throw new ConformanceException("ParameterValue: the unit is not compatible with the unit of the descriptor.", e);
        }
    }

    /// <summary>
    /// Returns a bound with a small tolerance for unit conversions, or infinity if there is no bound.
    /// </summary>
    private static double Bound(IComparable? bound, int sign) =>
        bound is double value ? value + (sign * ConversionTolerance * Math.Abs(value)) : sign * double.PositiveInfinity;
}
