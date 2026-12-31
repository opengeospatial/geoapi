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
using System.Globalization;
using System.Linq;
using OpenGis.Util;

namespace OpenGis.Conformance;

/// <summary>
/// Validates names, namespaces and international strings.
/// </summary>
public class NameValidator : Validator
{
    /// <summary>
    /// Creates a new validator.
    /// </summary>
    /// <param name="container">The validators to use for validating other kinds of objects.</param>
    public NameValidator(ValidatorContainer container)
        : base(container)
    {
    }

    /// <summary>
    /// Validates the text of an international string and its comparison with itself.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IInternationalString? value)
    {
        if (value is null)
        {
            return;
        }
        ValidateText(((object)value).ToString(), "InternationalString: ToString() shall not return null.");
        ValidateText(value.ToString(CultureInfo.InvariantCulture),
            "InternationalString: ToString(CultureInfo) shall not return null.");
        Require(value.Equals(value), "InternationalString: shall be equal to itself.");
        Require(value.CompareTo(value) == 0, "InternationalString: comparison with itself shall return 0.");
    }

    /// <summary>
    /// Validates the name of a namespace. The name must be fully qualified.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(INameSpace? value)
    {
        if (value is null)
        {
            return;
        }
        IGenericName name = value.Name;
        Mandatory(name, "NameSpace: shall have a name.");
        if (name is null)
        {
            return;
        }
        Mandatory(name.Scope, "NameSpace: the name shall have a scope.");
        Require(name.Scope is null or { IsGlobal: true }, "NameSpace: the scope of the name shall be global.");
        Require(ReferenceEquals(name, name.ToFullyQualifiedName()), "NameSpace: the name shall be fully qualified.");
        // The name of the global namespace can be anything, including an empty name.
        if (!value.IsGlobal)
        {
            ValidateName(name);
        }
    }

    /// <summary>
    /// Validates a name with the method for its type.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Dispatch(IGenericName? value)
    {
        Validate(value as ILocalName);
        Validate(value as IScopedName);
        if (value is not (null or ILocalName or IScopedName))
        {
            ValidateName(value);
        }
    }

    /// <summary>
    /// Validates a name that has a single element.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(ILocalName? value)
    {
        if (value is null)
        {
            return;
        }
        Mandatory(value.Scope, "LocalName: shall have a scope.");
        Validate(value.Scope);
        ValidateName(value);
        if (value.ParsedNames is { } parsedNames)
        {
            Require(parsedNames.Count == 1, "LocalName: shall have exactly one parsed name.");
            Require(ReferenceEquals(value, parsedNames[0]), "LocalName: the parsed name shall be the local name itself.");
        }
    }

    /// <summary>
    /// Validates a name that has more than one element.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IScopedName? value)
    {
        if (value is null)
        {
            return;
        }
        INameSpace scope = value.Scope;
        Mandatory(scope, "ScopedName: shall have a scope.");
        Validate(scope);
        ValidateName(value);
        Require(scope is null || scope.Equals(value.Head?.Scope), "ScopedName: the scope of the head shall be the scope of the name.");

        if (value.ParsedNames is not { } parsedNames)
        {
            return;
        }
        bool isGlobal = scope is { IsGlobal: true };
        foreach (ILocalName name in parsedNames)
        {
            Require(!ReferenceEquals(value, name), "ScopedName: a parsed name shall not be the scoped name itself.");
            Require(name.Scope is null || name.Scope.IsGlobal == isGlobal, "ScopedName: only the first element can have a global scope.");
            isGlobal = false;
            Validate(name);
        }

        IGenericName tail = value.Tail;
        Mandatory(tail, "ScopedName: shall have a tail.");
        if (tail is not null)
        {
            Mandatory(tail.ParsedNames, "ScopedName: the tail shall have parsed names.");
            Require(tail.ParsedNames?.SequenceEqual(parsedNames.Skip(1)) ?? true, "ScopedName: the tail shall have all elements except the first one.");
            Require(tail.Depth == value.Depth - 1, "ScopedName: the depth of the tail shall be one less than the depth of the name.");
            Require(Equals(value.Tip, tail.Tip), "ScopedName: the tail shall have the same tip as the name.");
        }

        IGenericName path = value.Path;
        Mandatory(path, "ScopedName: shall have a path.");
        if (path is not null)
        {
            Mandatory(path.ParsedNames, "ScopedName: the path shall have parsed names.");
            Require(path.ParsedNames?.SequenceEqual(parsedNames.SkipLast(1)) ?? true, "ScopedName: the path shall have all elements except the last one.");
            Require(path.Depth == value.Depth - 1, "ScopedName: the depth of the path shall be one less than the depth of the name.");
            Require(Equals(value.Head, path.Head), "ScopedName: the path shall have the same head as the name.");
        }
    }

    /// <summary>
    /// Validates the properties that are common to all names. This method does not validate the scope
    /// and does not invoke the methods for specific types of name, because this could result in an infinite recursion.
    /// </summary>
    private void ValidateName(IGenericName value)
    {
        IReadOnlyList<ILocalName> parsedNames = value.ParsedNames;
        Mandatory(parsedNames, "GenericName: shall have at least one parsed name.");
        if (parsedNames is { Count: > 0 })
        {
            Require(parsedNames.All(static name => name is not null), "GenericName: parsed names shall not contain null elements.");
            ValidateEquality("GenericName.ParsedNames", parsedNames);
            Require(parsedNames.Count == value.Depth, "GenericName: the depth shall be the number of parsed names.");
            Require(parsedNames[0].Equals(value.Head), "GenericName: the head shall be the first parsed name.");
            Require(parsedNames[^1].Equals(value.Tip), "GenericName: the tip shall be the last parsed name.");
        }

        IGenericName fullName = value.ToFullyQualifiedName();
        Mandatory(fullName, "GenericName: ToFullyQualifiedName() shall not return null.");
        Require(fullName is null || value.Scope is null || value.Scope.IsGlobal == ReferenceEquals(fullName, value),
            "GenericName: ToFullyQualifiedName() shall return the same name if and only if the scope is global.");

        string? text = ((object)value).ToString();
        ValidateText(text, "GenericName: ToString() shall not return null.");
        Require(text is null || fullName is null || EndsWith(((object)fullName).ToString(), text),
            "GenericName: the fully qualified name shall end with the name.");

        IInternationalString localized = value.ToInternationalString();
        Mandatory(localized, "GenericName: ToInternationalString() shall not return null.");
        Validate(localized);
        Require(localized is null || fullName is null
            || EndsWith(ToInvariantString(fullName.ToInternationalString()), ToInvariantString(localized)),
            "GenericName: the fully qualified name shall end with the name (localized version).");

        Require(value.Equals(value), "GenericName: shall be equal to itself.");
        Require(value.CompareTo(value) == 0, "GenericName: comparison with itself shall return 0.");
    }

    /// <summary>
    /// Verifies that a text is not null and that its surrogate characters are in valid pairs.
    /// </summary>
    private void ValidateText(string? text, string message)
    {
        Mandatory(text, message);
        bool expectLowSurrogate = false;
        foreach (char c in text ?? "")
        {
            Require(char.IsLowSurrogate(c) == expectLowSurrogate, $"The text shall not have unpaired surrogates: \"{text}\"");
            expectLowSurrogate = char.IsHighSurrogate(c);
        }
        Require(!expectLowSurrogate, $"The text shall not have unpaired surrogates: \"{text}\"");
    }

    /// <summary>
    /// Returns whether a text has the given suffix. If one of the texts is null, the absence is reported elsewhere.
    /// </summary>
    private static bool EndsWith(string? text, string? suffix) =>
        text is null || suffix is null || text.EndsWith(suffix, StringComparison.Ordinal);

    /// <summary>
    /// Returns the text of an international string for the invariant culture.
    /// </summary>
    private static string? ToInvariantString(IInternationalString? value) => value?.ToString(CultureInfo.InvariantCulture);
}
