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
using OpenGis.Metadata;
using OpenGis.Metadata.Citation;
using OpenGis.Metadata.Extent;
using OpenGis.Metadata.Quality;
using OpenGis.Parameter;
using OpenGis.Referencing;
using OpenGis.Referencing.Operation;
using OpenGis.Util;

namespace OpenGis.Conformance;

/// <summary>
/// Validates any supported GeoAPI object, by delegating to the validator of each type.
/// </summary>
/// <remarks>
/// <para>
/// This class can be used with any test framework:
/// </para>
/// <code>
/// var validators = new ValidatorContainer();
/// validators.Validate(myObject);      // Throws ConformanceException on the first violation.
/// </code>
/// <para>
/// A container is thread-safe if its configuration is not modified while it is used.
/// </para>
/// </remarks>
public class ValidatorContainer
{
    /// <summary>
    /// Creates a container with the default validators.
    /// </summary>
    public ValidatorContainer()
    {
        Naming = new NameValidator(this);
        Metadata = new MetadataValidator(this);
        Referencing = new ReferencingValidator(this);
        CoordinateSystem = new CoordinateSystemValidator(this);
        Parameter = new ParameterValidator(this);
        CoordinateOperation = new OperationValidator(this);
    }

    /// <summary>
    /// Gets or sets whether the absence of a mandatory value is an error. The default is <see langword="true"/>.
    /// Implementers can use <see langword="false"/> while they are developing their library:
    /// missing values are then sent to <see cref="Warning"/>.
    /// </summary>
    public bool RequireMandatoryAttributes { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the presence of a forbidden value is an error. The default is <see langword="true"/>.
    /// If <see langword="false"/>, then unexpected values are sent to <see cref="Warning"/>.
    /// Some values are optional in a parent interface and forbidden in a sub-interface.
    /// </summary>
    public bool EnforceForbiddenAttributes { get; set; } = true;

    /// <summary>
    /// Gets or sets the action to run for each warning, or <see langword="null"/> for ignoring warnings.
    /// It can be a method of the test framework, for example <c>ITestOutputHelper.WriteLine</c> in xUnit
    /// or <c>TestContext.WriteLine</c> in NUnit.
    /// </summary>
    public Action<string>? Warning { get; set; }

    /// <summary>
    /// Gets or sets the validator of names and international strings.
    /// </summary>
    public NameValidator Naming { get; set => field = NonNull(value); }

    /// <summary>
    /// Gets or sets the validator of identifiers, citations, extents and data quality.
    /// </summary>
    public MetadataValidator Metadata { get; set => field = NonNull(value); }

    /// <summary>
    /// Gets or sets the validator of the properties that are common to all identified objects.
    /// </summary>
    public ReferencingValidator Referencing { get; set => field = NonNull(value); }

    /// <summary>
    /// Gets or sets the validator of coordinate systems and axes.
    /// </summary>
    public CoordinateSystemValidator CoordinateSystem { get; set => field = NonNull(value); }

    /// <summary>
    /// Gets or sets the validator of parameter descriptors and values.
    /// </summary>
    public ParameterValidator Parameter { get; set => field = NonNull(value); }

    /// <summary>
    /// Gets or sets the validator of math transforms, operation methods and formulas.
    /// </summary>
    public OperationValidator CoordinateOperation { get; set => field = NonNull(value); }

    /// <summary>
    /// Validates the given object. If it implements more than one supported interface, then all of them are validated.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    /// <exception cref="NotSupportedException">If there is no validator for this type of object.</exception>
    public virtual void Validate(object? value)
    {
        if (value is null)
        {
            return;
        }
        bool found = false;
        if (value is IInternationalString text)
        {
            Naming.Validate(text);
            found = true;
        }
        if (value is INameSpace nameSpace)
        {
            Naming.Validate(nameSpace);
            found = true;
        }
        if (value is IGenericName name)
        {
            Naming.Dispatch(name);
            found = true;
        }
        if (value is IIdentifier identifier)
        {
            Metadata.Validate(identifier);
            found = true;
        }
        if (value is ICitation citation)
        {
            Metadata.Validate(citation);
            found = true;
        }
        if (value is IExtent extent)
        {
            Metadata.Validate(extent);
            found = true;
        }
        if (value is IGeographicExtent geographicExtent)
        {
            Metadata.Dispatch(geographicExtent);
            found = true;
        }
        if (value is IVerticalExtent verticalExtent)
        {
            Metadata.Validate(verticalExtent);
            found = true;
        }
        if (value is IElement element)
        {
            Metadata.Validate(element);
            found = true;
        }
        if (value is IObjectDomain domain)
        {
            Referencing.Validate(domain);
            found = true;
        }
        if (value is IIdentifiedObject identifiedObject)
        {
            Referencing.Dispatch(identifiedObject);
            found = true;
        }
        if (value is IGeneralParameterValue parameter)
        {
            Parameter.Dispatch(parameter);
            found = true;
        }
        if (value is IMathTransform transform)
        {
            CoordinateOperation.Validate(transform);
            found = true;
        }
        if (value is IFormula formula)
        {
            CoordinateOperation.Validate(formula);
            found = true;
        }
        if (!found)
        {
            throw new NotSupportedException($"There is no validator for objects of type {value.GetType()}.");
        }
    }

    /// <summary>
    /// Verifies that a validator is not null.
    /// </summary>
    private static T NonNull<T>(T validator)
        where T : Validator
    {
        ArgumentNullException.ThrowIfNull(validator);
        return validator;
    }
}
