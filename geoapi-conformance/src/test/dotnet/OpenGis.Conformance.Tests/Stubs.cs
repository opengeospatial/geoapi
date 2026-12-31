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
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Metadata.Extent;
using OpenGis.Metadata.Quality;
using OpenGis.Referencing;
using OpenGis.Util;

namespace OpenGis.Conformance.Tests;

// Minimal implementations. They are valid by default, and each test breaks a single rule.
internal sealed class Text(string value) : IInternationalString
{
    public int SelfComparison { get; init; }
    public string ToString(CultureInfo culture) => value;
    public int CompareTo(IInternationalString? other) =>
        ReferenceEquals(this, other) ? SelfComparison : string.CompareOrdinal(value, other?.ToString(CultureInfo.InvariantCulture));
    public override string ToString() => value;
}

internal sealed class Identifier(string code) : IIdentifier
{
    public string Code => code;
    public ICitation? Authority { get; set; }
    public IInternationalString? Description { get; init; }
}

internal sealed class Citation : ICitation
{
    public IInternationalString Title { get; init; } = new Text("A title");
    public IReadOnlyCollection<IInternationalString> AlternateTitles { get; init; } = [];
    public IReadOnlyCollection<IIdentifier> Identifiers { get; init; } = [];
}

internal sealed class Extent : IExtent
{
    public IReadOnlyCollection<IGeographicExtent> GeographicElements { get; init; } = [];
    public IReadOnlyCollection<IVerticalExtent> VerticalElements { get; init; } = [];
}

internal sealed class BoundingBox(double west, double east, double south, double north) : IGeographicBoundingBox
{
    public double WestBoundLongitude => west;
    public double EastBoundLongitude => east;
    public double SouthBoundLatitude => south;
    public double NorthBoundLatitude => north;
}

internal sealed class GeographicDescription(IIdentifier identifier) : IGeographicDescription
{
    public IIdentifier GeographicIdentifier => identifier;
}

internal sealed class VerticalExtent(double minimum, double maximum) : IVerticalExtent
{
    public double MinimumValue => minimum;
    public double MaximumValue => maximum;
    public Referencing.Crs.IVerticalCrs VerticalCrs => null!;
}

internal sealed class Result : IResult;

internal sealed class Accuracy : IPositionalAccuracy
{
    public IReadOnlyCollection<IResult> Results { get; init; } = [new Result()];
}

internal sealed class Domain : IObjectDomain
{
    public IInternationalString Scope { get; init; } = new Text("Tests");
    public IExtent DomainOfValidity { get; init; } = new Extent();
}

internal sealed class IdentifiedObject : IIdentifiedObject
{
    public IIdentifier Name { get; init; } = new Identifier("A name");
    public IReadOnlyCollection<IGenericName> Aliases { get; init; } = [];
    public IReadOnlySet<IIdentifier> Identifiers { get; init; } = new HashSet<IIdentifier>();
    public IReadOnlyCollection<IObjectDomain> Domains { get; init; } = [];
    public IInternationalString? Remarks { get; init; }
}

/// <summary>A namespace identified by zero, one or many parts. The global namespace has no part.</summary>
internal sealed class NameSpace(params string[] parts) : INameSpace
{
    public static readonly NameSpace Global = new();
    public string[] Parts => parts;
    public bool IsGlobal => parts.Length == 0;
    public IGenericName Name { get => field ??= Names.Create(Global, IsGlobal ? [""] : parts); init; }
    public override bool Equals(object? obj) => obj is NameSpace other && parts.SequenceEqual(other.Parts);
    public override int GetHashCode() => string.Join(':', parts).GetHashCode(StringComparison.Ordinal);
}

internal static class Names
{
    public static IGenericName Create(NameSpace scope, params string[] parts) =>
        parts.Length == 1 ? new LocalName(scope, parts[0]) : new ScopedName(scope, parts);
}

internal abstract class NameBase(NameSpace scope, string[] parts) : IGenericName
{
    public INameSpace Scope => scope;
    public virtual int Depth => parts.Length;
    public IReadOnlyList<ILocalName> ParsedNames => [.. parts.Select((part, i) =>
        this as ILocalName ?? new LocalName(new NameSpace([.. scope.Parts, .. parts.Take(i)]), part))];
    public ILocalName Head => ParsedNames[0];
    public ILocalName Tip => ParsedNames[^1];
    public IGenericName ToFullyQualifiedName() => scope.IsGlobal ? this : Names.Create(NameSpace.Global, [.. scope.Parts, .. parts]);
    public IScopedName Push(IGenericName scope) => throw new NotSupportedException();
    public IInternationalString ToInternationalString() => new Text(ToString());
    public int CompareTo(IGenericName? other) => string.CompareOrdinal(ToString(), other?.ToString());
    public override string ToString() => string.Join(':', parts);
    public override bool Equals(object? obj) => obj is NameBase other && scope.Equals(other.Scope) && ToString() == other.ToString();
    public override int GetHashCode() => ToString().GetHashCode(StringComparison.Ordinal);
}

internal sealed class LocalName(NameSpace scope, string name) : NameBase(scope, [name]), ILocalName;

internal sealed class ScopedName(NameSpace scope, params string[] parts) : NameBase(scope, parts), IScopedName
{
    private readonly NameSpace scope = scope;
    private readonly string[] parts = parts;
    public override int Depth => WrongDepth ?? base.Depth;
    public int? WrongDepth { get; init; }
    public IGenericName Tail { get => field ??= Names.Create(new NameSpace([.. scope.Parts, parts[0]]), parts[1..]); init; }
    public IGenericName Path { get => field ??= Names.Create(scope, parts[..^1]); init; }
}
