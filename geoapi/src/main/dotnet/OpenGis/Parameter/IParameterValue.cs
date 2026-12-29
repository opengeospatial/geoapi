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
using OpenGis.Annotation;
using OpenGis.Util.Measure;

namespace OpenGis.Parameter;

/// <summary>
/// A single parameter value used by an operation method.
/// Most parameter values are numeric and can be obtained by the <see cref="IntegerValue"/>
/// or <see cref="DoubleValue()"/> methods. But other types of parameter values are possible
/// and can be handled by the more generic <see cref="Value"/> property and <see cref="SetValue(object?)"/> method.
/// </summary>
/// <remarks>
/// <para>
/// All <c>FooValue()</c> methods in this interface are convenience methods converting the value from
/// <see cref="object"/> to some commonly used types. They are methods instead of properties because they fail
/// if the value is of another type. Those types are specified in ISO 19111 as a union of attributes,
/// listed below with the corresponding getter and setter methods:
/// </para>
/// <list type="table">
///   <listheader><term>ISO attribute</term><description>Getter and setter</description></listheader>
///   <item><term>(any)</term>
///     <description><see cref="Value"/>, <see cref="SetValue(object?)"/></description></item>
///   <item><term><c>stringValue</c></term>
///     <description><see cref="StringValue"/>, <see cref="SetValue(object?)"/></description></item>
///   <item><term><c>value</c></term>
///     <description><see cref="DoubleValue()"/>, <see cref="SetValue(double)"/>, or
///     <see cref="DoubleValue(IUnitOfMeasure)"/>, <see cref="SetValue(double, IUnitOfMeasure)"/></description></item>
///   <item><term><c>valueList</c></term>
///     <description><see cref="DoubleValueList()"/>, <see cref="SetValue(object?)"/>, or
///     <see cref="DoubleValueList(IUnitOfMeasure)"/>,
///     <see cref="SetValue(IReadOnlyList{double}, IUnitOfMeasure)"/></description></item>
///   <item><term><c>integerValue</c></term>
///     <description><see cref="IntegerValue"/>, <see cref="SetValue(int)"/></description></item>
///   <item><term><c>integerValueList</c></term>
///     <description><see cref="IntegerValueList"/>, <see cref="SetValue(object?)"/></description></item>
///   <item><term><c>booleanValue</c></term>
///     <description><see cref="BooleanValue"/>, <see cref="SetValue(bool)"/></description></item>
///   <item><term><c>valueFile</c></term>
///     <description><see cref="ValueFile"/>, <see cref="SetValue(object?)"/></description></item>
///   <item><term><c>valueFileCitation</c>, <c>geographicObject</c></term>
///     <description><see cref="Value"/>, <see cref="SetValue(object?)"/></description></item>
/// </list>
/// <para>
/// The type and constraints on parameter values are given by the <see cref="Descriptor">descriptor</see>.
/// Instances are created by the <see cref="IParameterDescriptor.CreateValue"/> method.
/// The <see cref="IParameterValue{T}"/> sub-interface can be used when the type is known at compile time.
/// </para>
/// <para>
/// <b>Departure from ISO 19111 (integration):</b> this interface merges the <c>OperationParameterValue</c> interface
/// and the <c>ParameterValue</c> union. The <c>valueFileCitation</c> and <c>geographicObject</c> properties were
/// omitted because those more complex objects can be specified by the <see cref="Value"/> property.
/// </para>
/// </remarks>
/// <seealso cref="IParameterDescriptor"/>
/// <seealso cref="IParameterValueGroup"/>
[Classifier(Stereotype.Union)]
[Uml("OperationParameterValue", Specification.Iso19111)]
public interface IParameterValue : IGeneralParameterValue
{
    /// <summary>
    /// Gets the abstract definition of this parameter value.
    /// </summary>
    [Uml("parameter", Obligation.Mandatory, Specification.Iso19111)]
    new IParameterDescriptor Descriptor { get; }

    /// <inheritdoc/>
    IGeneralParameterDescriptor IGeneralParameterValue.Descriptor => Descriptor;

    /// <summary>
    /// Gets the unit of measure of the parameter value, or <see langword="null"/> if the parameter value has no unit
    /// (for example because it is a <see cref="string"/>). Note that "no unit" does not mean "dimensionless".
    /// </summary>
    IUnitOfMeasure? Unit { get; }

    /// <summary>
    /// Gets the parameter value as an object, or <see langword="null"/> if no value has been set
    /// and there is no default value.
    /// </summary>
    /// <remarks>
    /// The object type is typically (but not restricted to) <see cref="double"/>, <see cref="int"/>,
    /// <see cref="bool"/>, <see cref="string"/>, <see cref="Uri"/>, or an array of <see cref="double"/>
    /// or <see cref="int"/>. If no value has been set, then this property gives the
    /// <see cref="IParameterDescriptor.DefaultValue">default value</see>.
    /// </remarks>
    object? Value { get; }

    /// <summary>
    /// Returns the numeric value of this parameter in the specified unit of measure.
    /// This convenience method applies unit conversion on the fly as needed.
    /// </summary>
    /// <remarks>
    /// The default implementation calls <see cref="DoubleValue()"/> and converts the result using
    /// <see cref="IUnitOfMeasure.ToSystemUnit"/>. It supports units related by a scale factor and an offset.
    /// </remarks>
    /// <param name="unit">The unit of measure for the value to be returned.</param>
    /// <returns>The numeric value represented by this parameter after conversion to the given unit.</returns>
    /// <exception cref="ArgumentException">The specified unit is invalid for this parameter.</exception>
    /// <exception cref="InvalidParameterTypeException">The value is not a numeric type.</exception>
    /// <exception cref="InvalidOperationException">The value cannot be returned for another reason.</exception>
    double DoubleValue(IUnitOfMeasure unit) =>
        ParameterConversions.Convert(this, DoubleValue(), unit);

    /// <summary>
    /// Returns the numeric value of this parameter. The unit of measurement is given by <see cref="Unit"/>.
    /// </summary>
    /// <remarks>
    /// The default implementation gets the <see cref="Value"/>, then tries to cast it.
    /// <para>
    /// <b>Departure from ISO 19111 (rename):</b> renamed from <c>value</c> for consistency with the other
    /// <c>FooValue()</c> methods.
    /// </para>
    /// </remarks>
    /// <returns>The value represented by this parameter.</returns>
    /// <exception cref="InvalidParameterTypeException">The value is not of the requested type.</exception>
    /// <exception cref="InvalidOperationException">The value cannot be returned for another reason.</exception>
    [Uml("ParameterValue.value", Obligation.Conditional, Specification.Iso19111)]
    double DoubleValue() =>
        ParameterConversions.ToDouble(this);

    /// <summary>
    /// Returns the integer value of this parameter, usually used for a count.
    /// An integer value does not have an associated unit of measure.
    /// </summary>
    /// <remarks>
    /// The default implementation gets the <see cref="Value"/>, then tries to cast it.
    /// As in Java, a floating point value is truncated.
    /// </remarks>
    /// <returns>The value represented by this parameter.</returns>
    /// <exception cref="InvalidParameterTypeException">The value is not of the requested type.</exception>
    /// <exception cref="InvalidOperationException">The value cannot be returned for another reason.</exception>
    [Uml("ParameterValue.integerValue", Obligation.Conditional, Specification.Iso19111)]
    int IntegerValue() =>
        ParameterConversions.ToInt32(this);

    /// <summary>
    /// Returns the Boolean value of this parameter.
    /// A Boolean value does not have an associated unit of measure.
    /// </summary>
    /// <remarks>
    /// The default implementation gets the <see cref="Value"/>, then tries to cast it.
    /// </remarks>
    /// <returns>The value represented by this parameter.</returns>
    /// <exception cref="InvalidParameterTypeException">The value is not of the requested type.</exception>
    /// <exception cref="InvalidOperationException">The value cannot be returned for another reason.</exception>
    [Uml("ParameterValue.booleanValue", Obligation.Conditional, Specification.Iso19111)]
    bool BooleanValue() =>
        Value is bool value ? value : throw ParameterConversions.InvalidType(this);

    /// <summary>
    /// Returns the string value of this parameter, or <see langword="null"/> if none.
    /// A string value does not have an associated unit of measure.
    /// </summary>
    /// <remarks>
    /// The default implementation gets the <see cref="Value"/>, then tries to cast it.
    /// </remarks>
    /// <returns>The value represented by this parameter.</returns>
    /// <exception cref="InvalidParameterTypeException">The value is not of the requested type.</exception>
    /// <exception cref="InvalidOperationException">The value cannot be returned for another reason.</exception>
    [Uml("ParameterValue.stringValue", Obligation.Conditional, Specification.Iso19111)]
    string? StringValue() =>
        ParameterConversions.Cast<string>(this);

    /// <summary>
    /// Returns an ordered sequence of numeric values in the specified unit of measure,
    /// or <see langword="null"/> if none.
    /// This convenience method applies unit conversions on the fly as needed.
    /// </summary>
    /// <remarks>
    /// The default implementation calls <see cref="DoubleValueList()"/>, then converts the values
    /// as <see cref="DoubleValue(IUnitOfMeasure)"/> does.
    /// </remarks>
    /// <param name="unit">The unit of measure for the values to be returned.</param>
    /// <returns>The values represented by this parameter after conversion to the given unit.</returns>
    /// <exception cref="ArgumentException">The specified unit is invalid for this parameter.</exception>
    /// <exception cref="InvalidParameterTypeException">The value is not a sequence of numbers.</exception>
    /// <exception cref="InvalidOperationException">The value cannot be returned for another reason.</exception>
    IReadOnlyList<double>? DoubleValueList(IUnitOfMeasure unit) =>
        ParameterConversions.Convert(this, DoubleValueList(), unit);

    /// <summary>
    /// Returns an ordered sequence of two or more numeric values of this parameter,
    /// where each value has the same associated unit of measure, or <see langword="null"/> if none.
    /// </summary>
    /// <remarks>
    /// The default implementation gets the <see cref="Value"/>, then tries to cast it.
    /// <para>
    /// <b>Departure from ISO 19111 (rename):</b> renamed from <c>valueList</c> for consistency with
    /// <see cref="DoubleValue()"/>, and because the elements are numbers rather than measures.
    /// </para>
    /// </remarks>
    /// <returns>The value represented by this parameter.</returns>
    /// <exception cref="InvalidParameterTypeException">The value is not of the requested type.</exception>
    /// <exception cref="InvalidOperationException">The value cannot be returned for another reason.</exception>
    [Uml("ParameterValue.valueList", Obligation.Conditional, Specification.Iso19111)]
    IReadOnlyList<double>? DoubleValueList() =>
        ParameterConversions.Cast<IReadOnlyList<double>>(this);

    /// <summary>
    /// Returns an ordered sequence of two or more integer values of this parameter, usually used for counts,
    /// or <see langword="null"/> if none. These integer values do not have an associated unit of measure.
    /// </summary>
    /// <remarks>
    /// The default implementation gets the <see cref="Value"/>, then tries to cast it.
    /// </remarks>
    /// <returns>The value represented by this parameter.</returns>
    /// <exception cref="InvalidParameterTypeException">The value is not of the requested type.</exception>
    /// <exception cref="InvalidOperationException">The value cannot be returned for another reason.</exception>
    [Uml("ParameterValue.integerValueList", Obligation.Conditional, Specification.Iso19111)]
    IReadOnlyList<int>? IntegerValueList() =>
        ParameterConversions.Cast<IReadOnlyList<int>>(this);

    /// <summary>
    /// Returns a reference to a file or a part of a file containing one or more parameter values,
    /// or <see langword="null"/> if none.
    /// </summary>
    /// <remarks>
    /// The default implementation gets the <see cref="Value"/>, then tries to cast it.
    /// When referencing a part of a file, that file must contain multiple identified parts, such as an XML encoded
    /// document. Furthermore, the referenced file or part of a file can reference another part of the same or
    /// different files, as allowed in XML documents.
    /// </remarks>
    /// <returns>The value represented by this parameter.</returns>
    /// <exception cref="InvalidParameterTypeException">The value is not of the requested type.</exception>
    /// <exception cref="InvalidOperationException">The value cannot be returned for another reason.</exception>
    [Uml("ParameterValue.valueFile", Obligation.Conditional, Specification.Iso19111)]
    Uri? ValueFile() =>
        ParameterConversions.Cast<Uri>(this);

    /// <summary>
    /// Sets the parameter value as a sequence of floating point values and their associated unit.
    /// </summary>
    /// <param name="values">The parameter values.</param>
    /// <param name="unit">The unit for the specified values.</param>
    /// <exception cref="InvalidParameterValueException">The floating point type is inappropriate for this parameter,
    /// or a value is illegal for some other reason (for example out of range).</exception>
    void SetValue(IReadOnlyList<double> values, IUnitOfMeasure unit);

    /// <summary>
    /// Sets the parameter value as a floating point and its associated unit.
    /// </summary>
    /// <param name="value">The parameter value.</param>
    /// <param name="unit">The unit for the specified value.</param>
    /// <exception cref="InvalidParameterValueException">The floating point type is inappropriate for this parameter,
    /// or the value is illegal for some other reason (for example out of range).</exception>
    void SetValue(double value, IUnitOfMeasure unit);

    /// <summary>
    /// Sets the parameter value as a floating point.
    /// The default implementation delegates to <see cref="SetValue(object?)"/>.
    /// </summary>
    /// <param name="value">The parameter value.</param>
    /// <exception cref="InvalidParameterValueException">The floating point type is inappropriate for this parameter,
    /// or the value is illegal for some other reason (for example out of range).</exception>
    void SetValue(double value) => SetValue((object)value);

    /// <summary>
    /// Sets the parameter value as an integer.
    /// The default implementation delegates to <see cref="SetValue(object?)"/>.
    /// </summary>
    /// <param name="value">The parameter value.</param>
    /// <exception cref="InvalidParameterValueException">The integer type is inappropriate for this parameter,
    /// or the value is illegal for some other reason (for example out of range).</exception>
    void SetValue(int value) => SetValue((object)value);

    /// <summary>
    /// Sets the parameter value as a Boolean.
    /// The default implementation delegates to <see cref="SetValue(object?)"/>.
    /// </summary>
    /// <param name="value">The parameter value.</param>
    /// <exception cref="InvalidParameterValueException">The Boolean type is inappropriate
    /// for this parameter.</exception>
    void SetValue(bool value) => SetValue((object)value);

    /// <summary>
    /// Sets the parameter value as an object.
    /// </summary>
    /// <remarks>
    /// The object type is typically (but not restricted to) <see cref="double"/>, <see cref="int"/>,
    /// <see cref="bool"/>, <see cref="string"/>, <see cref="Uri"/>, or an array of <see cref="double"/>
    /// or <see cref="int"/>. Implementations may choose to convert a wider range of types.
    /// </remarks>
    /// <param name="value">The parameter value.</param>
    /// <exception cref="InvalidParameterValueException">The type of the value is incorrect for this parameter,
    /// or the value is illegal for some other reason (for example a number out of range).</exception>
    void SetValue(object? value);

    /// <summary>
    /// Returns a copy of this parameter value.
    /// </summary>
    /// <returns>A copy of this parameter value.</returns>
    new IParameterValue Clone();

    /// <inheritdoc/>
    IGeneralParameterValue IGeneralParameterValue.Clone() => Clone();
}
