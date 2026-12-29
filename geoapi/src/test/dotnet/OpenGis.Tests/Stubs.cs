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
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Referencing;
using OpenGis.Referencing.Cs;
using OpenGis.Util;
using OpenGis.Util.Measure;

namespace OpenGis.Tests;

// Minimal implementations shared by the tests. They provide only the members without default implementation.
internal sealed class Text(string value) : IInternationalString
{
    public string ToString(CultureInfo culture) => value;
    public int CompareTo(IInternationalString? other) =>
        string.CompareOrdinal(value, other?.ToString(CultureInfo.InvariantCulture));
    public override string ToString() => value;
}

internal sealed class SimpleCitation(string title) : ICitation
{
    public IInternationalString Title { get; } = new Text(title);
}

internal sealed class SimpleIdentifier(string code) : IIdentifier
{
    public string Code => code;
}

internal abstract class Named(string name) : IIdentifiedObject
{
    public IIdentifier Name { get; } = new SimpleIdentifier(name);
}

/// <summary>A unit related to its system unit by <c>scale * value + offset</c>, or by a logarithm if requested.</summary>
internal sealed class Unit(UnitKind kind, string symbol, double scale, double offset = 0, bool logarithmic = false,
    IUnitOfMeasure? system = null)
    : IUnitOfMeasure
{
    public static readonly Unit Metre = new(UnitKind.Length, "m", 1);
    public static readonly Unit Kilometre = new(UnitKind.Length, "km", 1000);
    public static readonly Unit Degree = new(UnitKind.Angle, "°", Math.PI / 180);

    public string Symbol => symbol;
    public string Name => symbol;
    public UnitKind Kind => kind;
    public IUnitOfMeasure SystemUnit => system ?? this;
    public double ToSystemUnit(double value) => logarithmic ? Math.Pow(10, value) : (scale * value) + offset;
}

internal sealed class Axis(string abbreviation, AxisDirection direction) : Named(abbreviation), ICoordinateSystemAxis
{
    public string Abbreviation => Name.Code;
    public AxisDirection Direction => direction;
    public IUnitOfMeasure? Unit => null;
}

internal abstract class SimpleCs(params AxisDirection[] directions) : Named("CS")
{
    private readonly Axis[] axes = Array.ConvertAll(directions, d => new Axis(d.Name, d));
    public int Dimension => axes.Length;
    public ICoordinateSystemAxis GetAxis(int dimension) => axes[dimension];
}

internal sealed class EllipsoidalCs(params AxisDirection[] directions) : SimpleCs(directions), IEllipsoidalCs;
internal sealed class CartesianCs(params AxisDirection[] directions) : SimpleCs(directions), ICartesianCs;
internal sealed class LinearCs() : SimpleCs(AxisDirection.Forward), ILinearCs;
internal sealed class VerticalCs() : SimpleCs(AxisDirection.Up), IVerticalCs;
internal sealed class TemporalCs() : SimpleCs(AxisDirection.Future), ITemporalCs
{
    public CoordinateDataType CoordinateType => CoordinateDataType.Measure;
}

/// <summary>Base class of factories where every method is left to its default implementation.</summary>
internal abstract class EmptyFactory : IAuthorityFactory
{
    public ICitation Vendor { get; } = new SimpleCitation("Acme");
    public ICitation Authority => Vendor;
    public virtual IReadOnlySet<string> GetAuthorityCodes(Type type) => new HashSet<string> { type.Name };
}
