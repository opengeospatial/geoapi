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
using System.Text;
using System.Threading;
using OpenGis.Annotation;

namespace OpenGis.Util;

/// <summary>
/// Base class for all code lists. Code lists are like enumerations, but extensible:
/// invoking the <c>ValueOf(string)</c> method of a subclass with a name that was not previously defined
/// creates a new value and adds it to the list returned by <c>Values</c>.
/// </summary>
/// <remarks>
/// <para>
/// Each value receives its name and UML identifier in its constructor, so no reflection is needed
/// to describe a value or to look it up. Each subclass keeps its own list of values in a private static field,
/// declared <em>after</em> the predefined values and initialized by <see cref="InitialValues"/>.
/// Because that field belongs to the subclass, the runtime always initializes the subclass
/// (and therefore creates the predefined values) before the list can be read.
/// The list is add-only and updated without locks.
/// </para>
/// <para>
/// The type parameter <typeparamref name="T"/> shall be the code list subclass itself.
/// Subclasses follow the pattern below. Keeping the constructor private is strongly recommended:
/// it should be invoked only in static field initializers and in the lambda given to <c>ValueOf</c>.
/// </para>
/// <code>
/// public sealed class Foo : CodeList&lt;Foo&gt;
/// {
///     [Uml("bar", Obligation.Conditional, Specification.Iso19111)]
///     public static readonly Foo Bar = new(nameof(Bar), "bar");
///
///     // Must be declared after all predefined values.
///     private static Foo[] values = InitialValues(Bar);
///
///     private Foo(string name, string? identifier = null) : base(name, identifier) { }
///
///     public static IReadOnlyList&lt;Foo&gt; Values => GetValues(ref values);
///     public static Foo ValueOf(string name) => ValueOf(ref values, name, static n => new Foo(n));
///     public override IReadOnlyList&lt;Foo&gt; Family => Values;
/// }
/// </code>
/// <para>
/// Differences from the Java <c>CodeList</c>: no reflection; no <c>ControlledVocabulary</c> interface,
/// because C# enumerations cannot implement interfaces; not <see cref="IComparable{T}"/>
/// (use <see cref="Ordinal"/> for ordering); no serialization support; <c>ValueOf</c> also matches the UML
/// identifier and ignores case and characters other than letters and digits; <see cref="ToString"/>
/// returns the programmatic name, as for C# enumerations.
/// </para>
/// </remarks>
/// <typeparam name="T">The type of the code list subclass.</typeparam>
[Uml("CodeList", Specification.Iso19103)]
public abstract class CodeList<T>
    where T : CodeList<T>
{
    /// <summary>
    /// Creates a new value. The value is not yet part of a list: it is added to the list of its type
    /// by <see cref="InitialValues"/> or by <see cref="ValueOf"/>, which assign the <see cref="Ordinal"/>.
    /// </summary>
    /// <param name="name">The programmatic name. For predefined values, this is the C# member name.</param>
    /// <param name="identifier">The UML identifier, or <see langword="null"/> for values created at run time.</param>
    /// <exception cref="ArgumentException"><paramref name="name"/> is null or blank.</exception>
    protected CodeList(string name, string? identifier)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        Identifier = identifier;
        Ordinal = -1;
    }

    /// <summary>
    /// Gets the programmatic name of this code list value.
    /// For predefined values, this is the C# member name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the identifier declared in the <see cref="UmlAttribute"/> of this value,
    /// or <see langword="null"/> if none. The UML identifier is the ISO or OGC name for this value.
    /// </summary>
    public string? Identifier { get; }

    /// <summary>
    /// Gets all the names of this value: the programmatic <see cref="Name"/>,
    /// followed by the UML <see cref="Identifier"/> if it differs. The returned list is never empty.
    /// </summary>
    /// <remarks>
    /// Those names are typically equal except for the case (programmatic names are Pascal case
    /// while UML names are camel case) and special characters such as <c>'-'</c>.
    /// </remarks>
    public virtual IReadOnlyList<string> Names => Identifier is { } id && id != Name ? [Name, id] : [Name];

    /// <summary>
    /// Gets the position of this value in the list of values of its type,
    /// where the first predefined value has an ordinal of zero.
    /// </summary>
    public int Ordinal { get; private set; }

    /// <summary>
    /// Gets all values of the same type as this value, in ordinal order.
    /// </summary>
    /// <remarks>
    /// This gives the same result as the static <c>Values</c> property of the subclass,
    /// except that it does not require the type to be known at compile time.
    /// </remarks>
    public abstract IReadOnlyList<T> Family { get; }

    /// <summary>
    /// Creates the initial list of values of a code list, and assigns their ordinals in the given order.
    /// Subclasses assign the result to a private static field declared after all predefined values.
    /// </summary>
    /// <param name="values">The predefined values, in declaration order.</param>
    /// <returns>The list of values, to be given to <see cref="GetValues"/> and <see cref="ValueOf"/>.</returns>
    /// <exception cref="ArgumentNullException">A value is null (the field is declared before a predefined value).</exception>
    /// <exception cref="ArgumentException">A value is already in a list, or two values have the same name.</exception>
    protected static T[] InitialValues(params ReadOnlySpan<T> values)
    {
        T[] list = values.ToArray();
        for (int i = 0; i < list.Length; i++)
        {
            T value = list[i] ?? throw new ArgumentNullException(nameof(values),
                $"{typeof(T).Name} value {i} is null. Declare the list of values after the predefined values.");
            if (value.Ordinal >= 0)
            {
                throw new ArgumentException($"{typeof(T).Name}.{value.Name} is already in a list.", nameof(values));
            }
            if (Find(list.AsSpan(0, i), ToComparableName(value.Name)) is not null)
            {
                throw new ArgumentException($"A {typeof(T).Name} named \"{value.Name}\" already exists.", nameof(values));
            }
            value.Ordinal = i;
        }
        return list;
    }

    /// <summary>
    /// Returns a snapshot of all values in the given list, in ordinal order:
    /// the predefined values, followed by values added at run time.
    /// Subclasses expose this as a public static <c>Values</c> property.
    /// </summary>
    /// <param name="values">The private static field holding the list of values of the subclass.</param>
    /// <returns>A snapshot of all values.</returns>
    protected static IReadOnlyList<T> GetValues(ref T[] values) => Array.AsReadOnly(Volatile.Read(ref values));

    /// <summary>
    /// Returns the value matching the given name, or creates a new one and adds it to the list if there is no match.
    /// The name is compared to <see cref="Name"/> and <see cref="Identifier"/>, ignoring case
    /// and ignoring characters other than letters and digits (Unicode letters and digits are allowed).
    /// </summary>
    /// <remarks>
    /// This method takes no lock: a new value is added by atomically replacing the array.
    /// If two threads add the same name at the same time, both get the value added first.
    /// </remarks>
    /// <param name="values">The private static field holding the list of values of the subclass.</param>
    /// <param name="name">The name of the value to get or create.</param>
    /// <param name="constructor">Creates a new value. Shall have no side effect.</param>
    /// <returns>The existing or new value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> or <paramref name="constructor"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="name"/> has no letters or digits.</exception>
    protected static T ValueOf(ref T[] values, string name, Func<string, T> constructor)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(constructor);
        string search = ToComparableName(name);
        if (search.Length == 0)
        {
            throw new ArgumentException($"\"{name}\" is not a valid code name.", nameof(name));
        }
        T[] current = Volatile.Read(ref values);
        T? created = null;
        while (true)
        {
            if (Find(current, search) is { } existing)
            {
                return existing;
            }
            created ??= constructor(name);
            created.Ordinal = current.Length;   // Not yet visible to other threads.
            T[] witness = Interlocked.CompareExchange(ref values, [.. current, created], current);
            if (ReferenceEquals(witness, current))
            {
                return created;
            }
            current = witness;  // Another thread added a value: search again.
        }
    }

    /// <summary>
    /// Returns the <see cref="Name"/> of this value, as for C# enumerations.
    /// </summary>
    /// <returns>The name of this value.</returns>
    public override string ToString() => Name;

    /// <summary>
    /// Returns the value whose name or identifier matches the given comparable name, or null if none.
    /// </summary>
    private static T? Find(ReadOnlySpan<T> candidates, string search)
    {
        foreach (T candidate in candidates)
        {
            if (string.Equals(ToComparableName(candidate.Name), search, StringComparison.OrdinalIgnoreCase) ||
                (candidate.Identifier is { } id && string.Equals(ToComparableName(id), search, StringComparison.OrdinalIgnoreCase)))
            {
                return candidate;
            }
        }
        return null;
    }

    /// <summary>
    /// Keeps only letters and digits, so <c>"NORTH_EAST"</c>, <c>"north-east"</c> and <c>"NorthEast"</c> compare equal.
    /// Letters and digits are tested with <see cref="Rune.IsLetterOrDigit(Rune)"/>, so all Unicode letters are kept.
    /// </summary>
    private static string ToComparableName(string name)
    {
        foreach (Rune c in name.EnumerateRunes())
        {
            if (!Rune.IsLetterOrDigit(c))
            {
                // Create a new string only if the name contains at least one character to remove.
                var buffer = new StringBuilder(name.Length);
                foreach (Rune r in name.EnumerateRunes())
                {
                    if (Rune.IsLetterOrDigit(r))
                    {
                        buffer.Append(r);
                    }
                }
                return buffer.ToString();
            }
        }
        return name;    // Most common case: nothing to remove.
    }
}
