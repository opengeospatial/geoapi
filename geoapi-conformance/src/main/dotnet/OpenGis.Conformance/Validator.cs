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
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace OpenGis.Conformance;

/// <summary>
/// Base class of all GeoAPI validators. Validators verify that the values returned by an implementation
/// comply with the rules documented in the interfaces, and throw a <see cref="ConformanceException"/>
/// at the first violation.
/// </summary>
/// <remarks>
/// The usual entry point is <see cref="ValidatorContainer.Validate(object?)"/>. The subclasses are public
/// for implementers who need to override some validation methods.
/// </remarks>
public abstract class Validator
{
    /// <summary>
    /// The objects being validated in the current thread, for detecting cyclic references.
    /// </summary>
    [ThreadStatic]
    private static HashSet<object>? visiting;

    /// <summary>
    /// Creates a new validator.
    /// </summary>
    /// <param name="container">The validators to use for validating other kinds of objects.</param>
    protected Validator(ValidatorContainer container)
    {
        ArgumentNullException.ThrowIfNull(container);
        Container = container;
    }

    /// <summary>
    /// Gets the validators to use for the objects that are not handled by this class. The container also has the
    /// configuration, such as <see cref="ValidatorContainer.RequireMandatoryAttributes"/>.
    /// </summary>
    protected ValidatorContainer Container { get; }

    /// <summary>
    /// Verifies that a mandatory value is present. If the value is <see langword="null"/> or an empty collection,
    /// then this method throws an exception, or sends a warning if
    /// <see cref="ValidatorContainer.RequireMandatoryAttributes"/> is <see langword="false"/>.
    /// </summary>
    /// <param name="value">The value to verify.</param>
    /// <param name="message">The message to send if the value is absent.</param>
    /// <exception cref="ConformanceException">If the value is absent and mandatory values are required.</exception>
    protected virtual void Mandatory(object? value, string message)
    {
        if (IsAbsent(value))
        {
            Report(Container.RequireMandatoryAttributes, message);
        }
    }

    /// <summary>
    /// Verifies that a forbidden value is absent. If the value is neither <see langword="null"/> nor an empty collection,
    /// then this method throws an exception, or sends a warning if
    /// <see cref="ValidatorContainer.EnforceForbiddenAttributes"/> is <see langword="false"/>.
    /// </summary>
    /// <param name="value">The value to verify.</param>
    /// <param name="message">The message to send if the value is present.</param>
    /// <exception cref="ConformanceException">If the value is present and forbidden values are rejected.</exception>
    protected virtual void Forbidden(object? value, string message)
    {
        if (!IsAbsent(value))
        {
            Report(Container.EnforceForbiddenAttributes, message);
        }
    }

    /// <summary>
    /// Throws an exception if the given condition is false.
    /// </summary>
    /// <param name="condition">The condition that must be true.</param>
    /// <param name="message">The message of the exception to throw if the condition is false.</param>
    /// <exception cref="ConformanceException">If the condition is false.</exception>
    protected static void Require([DoesNotReturnIf(false)] bool condition, string message)
    {
        if (!condition)
        {
            throw new ConformanceException(message);
        }
    }

    /// <summary>
    /// Verifies that a value is inside a range of valid values. NaN is accepted.
    /// </summary>
    /// <param name="minimum">The minimal value, inclusive.</param>
    /// <param name="maximum">The maximal value, inclusive.</param>
    /// <param name="value">The value to verify.</param>
    /// <param name="message">The beginning of the message of the exception to throw if the value is outside the range.</param>
    /// <exception cref="ConformanceException">If the value is outside the range.</exception>
    protected static void RequireBetween(double minimum, double maximum, double value, string message)
    {
        if (value < minimum || value > maximum)
        {
            throw new ConformanceException(
                FormattableString.Invariant($"{message} Value {value} is outside the [{minimum} … {maximum}] range."));
        }
    }

    /// <summary>
    /// Verifies that a collection is non-null and has no null element, that its elements comply with the contract of
    /// <see cref="object.Equals(object?)"/>, then validates each element.
    /// </summary>
    /// <typeparam name="T">The type of elements.</typeparam>
    /// <param name="property">The name of the property to validate, for exception messages.</param>
    /// <param name="values">The values of the property.</param>
    /// <param name="validator">The method to invoke for each element.</param>
    /// <param name="mandatory">Whether at least one element must be present.</param>
    /// <exception cref="ConformanceException">If the collection or one of its elements is not valid.</exception>
    protected void ValidateCollection<T>(string property, IEnumerable<T>? values, Action<T> validator, bool mandatory = false)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(validator);
        Require(values is not null, $"{property}: shall not be null. If there are no values, it shall be an empty collection.");
        T[] elements = values.ToArray();
        if (mandatory)
        {
            Mandatory(elements, $"{property}: shall have at least one element.");
        }
        Require(Array.TrueForAll(elements, static e => e is not null), $"{property}: shall not contain null elements.");
        ValidateEquality(property, elements);
        foreach (T element in elements)
        {
            validator(element);
        }
    }

    /// <summary>
    /// Verifies that <see cref="object.Equals(object?)"/> is reflexive, symmetric and transitive for the given elements,
    /// and that equal elements have the same hash code. This method does not validate the elements in other ways.
    /// </summary>
    /// <typeparam name="T">The type of elements.</typeparam>
    /// <param name="property">The name of the property to validate, for exception messages.</param>
    /// <param name="values">The values to verify. Null elements are ignored.</param>
    /// <exception cref="ConformanceException">If an element does not comply with the contract.</exception>
    protected static void ValidateEquality<T>(string property, IEnumerable<T> values)
        where T : class
    {
        T[] elements = [.. values.Where(static e => e is not null)];
        int[] hashCodes = Array.ConvertAll(elements, static e => e.GetHashCode());
        var equal = new bool[elements.Length][];
        for (int i = 0; i < elements.Length; i++)
        {
            T element = elements[i];
            equal[i] = Array.ConvertAll(elements, other => element.Equals(other));
            Require(equal[i][i], $"{property}: Equals(this) shall be true.");
            Require(!element.Equals(null), $"{property}: Equals(null) shall be false.");
        }
        for (int i = 0; i < elements.Length; i++)
        {
            for (int j = 0; j < elements.Length; j++)
            {
                if (equal[i][j])
                {
                    Require(hashCodes[i] == hashCodes[j], $"{property}: equal elements shall have the same hash code.");
                    Require(equal[i].AsSpan().SequenceEqual(equal[j]), $"{property}: Equals shall be symmetric and transitive.");
                }
            }
            Require(hashCodes[i] == elements[i].GetHashCode(), $"{property}: the hash code shall not change.");
        }
    }

    /// <summary>
    /// Runs a validation, unless the given object is already being validated in the current thread.
    /// This method avoids infinite recursion when objects have cyclic references, for example a citation
    /// having an identifier for which the authority is the same citation.
    /// </summary>
    /// <param name="value">The object to validate.</param>
    /// <param name="validation">The validation to run.</param>
    protected static void ValidateOnce(object value, Action validation)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(validation);
        HashSet<object> current = visiting ??= new HashSet<object>(ReferenceEqualityComparer.Instance);
        if (current.Add(value))
        {
            try
            {
                validation();
            }
            finally
            {
                current.Remove(value);
            }
        }
    }

    /// <summary>
    /// Returns whether the given value is null or an empty collection.
    /// </summary>
    private static bool IsAbsent(object? value) =>
        value is null || (value is IEnumerable elements and not string && !elements.Cast<object?>().Any());

    /// <summary>
    /// Throws an exception or sends a warning.
    /// </summary>
    private void Report(bool isError, string message)
    {
        if (isError)
        {
            throw new ConformanceException(message);
        }
        Container.Warning?.Invoke(message);
    }
}
