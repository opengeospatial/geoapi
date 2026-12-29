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
using OpenGis.Util.Measure;

namespace OpenGis.Parameter;

/// <summary>
/// Conversions shared by the default implementations of <see cref="IParameterValue"/> methods.
/// </summary>
internal static class ParameterConversions
{
    /// <summary>
    /// Relative tolerance when verifying that a unit conversion is invertible.
    /// </summary>
    private const double Tolerance = 1E-10;

    /// <summary>
    /// Returns the value of the given parameter as a double-precision number.
    /// </summary>
    internal static double ToDouble(IParameterValue parameter) => parameter.Value switch
    {
        double value => value,
        float value => value,
        decimal value => (double)value,
        long value => value,
        ulong value => value,
        int value => value,
        uint value => value,
        short value => value,
        ushort value => value,
        sbyte value => value,
        byte value => value,
        _ => throw InvalidType(parameter),
    };

    /// <summary>
    /// Returns the value of the given parameter as an integer. Fraction digits are lost.
    /// </summary>
    internal static int ToInt32(IParameterValue parameter)
    {
        try
        {
            return parameter.Value switch
            {
                int value => value,
                long value => checked((int)value),
                ulong value => checked((int)value),
                _ => checked((int)ToDouble(parameter)),     // Has enough precision for all 32-bit integers.
            };
        }
        catch (OverflowException e)
        {
            throw InvalidType(parameter, e);
        }
    }

    /// <summary>
    /// Returns the value of the given parameter as an instance of the given class, or null if there is no value.
    /// </summary>
    internal static T? Cast<T>(IParameterValue parameter)
        where T : class
    {
        object? value = parameter.Value;
        return value is null ? null : value as T ?? throw InvalidType(parameter);
    }

    /// <summary>
    /// Converts a value from the unit of the given parameter to the specified unit.
    /// </summary>
    /// <exception cref="ArgumentException">The value cannot be converted to the specified unit.</exception>
    internal static double Convert(IParameterValue parameter, double value, IUnitOfMeasure unit)
    {
        ArgumentNullException.ThrowIfNull(unit);
        IUnitOfMeasure? source = parameter.Unit;
        if (Equals(source, unit))
        {
            return value;
        }

        // The equality of units is implementation-defined, so compare the system units only if the kind is not enough.
        if (source is null || source.Kind != unit.Kind ||
            (unit.Kind == UnitKind.Other && !Equals(source.SystemUnit, unit.SystemUnit)))
        {
            throw CannotConvert(parameter, unit);
        }

        // Units provide only the conversion to the system unit. Assume that it is linear, then verify.
        double system = source.ToSystemUnit(value);
        double offset = unit.ToSystemUnit(0);
        double result = (system - offset) / (unit.ToSystemUnit(1) - offset);
        if (double.IsFinite(system))
        {
            double error = Math.Abs(unit.ToSystemUnit(result) - system);
            if (!(error <= Tolerance * Math.Max(Math.Abs(system), Math.Abs(offset))))
            {
                throw CannotConvert(parameter, unit);
            }
        }

        return result;
    }

    /// <summary>
    /// Converts values from the unit of the given parameter to the specified unit.
    /// </summary>
    /// <exception cref="ArgumentException">The values cannot be converted to the specified unit.</exception>
    internal static IReadOnlyList<double>? Convert(
        IParameterValue parameter, IReadOnlyList<double>? values, IUnitOfMeasure unit)
    {
        ArgumentNullException.ThrowIfNull(unit);
        if (values is null || Equals(parameter.Unit, unit))
        {
            return values;
        }

        double[] converted = new double[values.Count];
        for (int i = 0; i < converted.Length; i++)
        {
            converted[i] = Convert(parameter, values[i], unit);
        }

        return converted;
    }

    /// <summary>
    /// Creates an exception saying that the value of the given parameter is not of the requested type.
    /// </summary>
    internal static InvalidParameterTypeException InvalidType(IParameterValue parameter, Exception? cause = null)
    {
        string name = GetName(parameter);
        return new InvalidParameterTypeException($"Cannot get the “{name}” parameter value.", name, cause);
    }

    /// <summary>
    /// Creates an exception saying that the value of the given parameter cannot be converted to the given unit.
    /// </summary>
    private static ArgumentException CannotConvert(IParameterValue parameter, IUnitOfMeasure unit) =>
        new($"The “{GetName(parameter)}” parameter value cannot be converted to “{unit.Symbol}” units.", nameof(unit));

    /// <summary>
    /// Returns the name of the given parameter, for error messages only.
    /// Null checks are for implementations that do not respect the non-null contract.
    /// </summary>
    private static string GetName(IParameterValue parameter) => parameter.Descriptor?.Name?.Code ?? "unnamed";
}
