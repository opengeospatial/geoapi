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
using OpenGis.Metadata.Extent;
using OpenGis.Parameter;
using OpenGis.Referencing;
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Operation;
using OpenGis.Util;

namespace OpenGis.Conformance;

/// <summary>
/// Validates the properties that are common to all <see cref="IIdentifiedObject"/> instances.
/// This is also the base class of the validators of specific types of identified objects.
/// </summary>
public class ReferencingValidator : Validator
{
    /// <summary>
    /// The types of identified objects that have a validator.
    /// </summary>
    private static readonly Type[] SupportedTypes =
    [
        typeof(ICoordinateSystem),
        typeof(ICoordinateSystemAxis),
        typeof(IGeneralParameterDescriptor),
        typeof(IOperationMethod),
    ];

    /// <summary>
    /// Creates a new validator.
    /// </summary>
    /// <param name="container">The validators to use for validating other kinds of objects.</param>
    public ReferencingValidator(ValidatorContainer container)
        : base(container)
    {
    }

    /// <summary>
    /// Validates an object with the validator of its type.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    /// <exception cref="NotSupportedException">
    /// If the object implements a more specific GeoAPI interface for which there is no validator yet.
    /// </exception>
    public virtual void Dispatch(IIdentifiedObject? value)
    {
        if (value is null)
        {
            return;
        }
        // Do not let users believe that a CRS, for example, is valid while only its name has been verified.
        Type? unsupported = Array.Find(value.GetType().GetInterfaces(), static type =>
            type.Assembly == typeof(IIdentifiedObject).Assembly && type != typeof(IIdentifiedObject)
            && type.IsAssignableTo(typeof(IIdentifiedObject))
            && !Array.Exists(SupportedTypes, supported => type.IsAssignableTo(supported)));
        if (unsupported is not null)
        {
            throw new NotSupportedException($"There is no validator for {unsupported.Name} yet.");
        }
        Container.CoordinateSystem.Dispatch(value as ICoordinateSystem);
        Container.CoordinateSystem.Validate(value as ICoordinateSystemAxis);
        Container.Parameter.Dispatch(value as IGeneralParameterDescriptor);
        Container.CoordinateOperation.Validate(value as IOperationMethod);
        if (!Array.Exists(SupportedTypes, type => type.IsInstanceOfType(value)))
        {
            ValidateIdentifiedObject(value);
        }
    }

    /// <summary>
    /// Validates the scope and domain of validity of an object.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IObjectDomain? value)
    {
        if (value is null)
        {
            return;
        }
        IInternationalString scope = value.Scope;
        Mandatory(scope, "ObjectDomain: shall have a scope.");
        Container.Naming.Validate(scope);

        IExtent domain = value.DomainOfValidity;
        Mandatory(domain, "ObjectDomain: shall have a domain of validity.");
        Container.Metadata.Validate(domain);
    }

    /// <summary>
    /// Validates the name, identifiers, aliases, domains and remarks of an object. Subclasses should invoke this method
    /// before they validate the properties that are specific to the type of object.
    /// </summary>
    /// <param name="value">The object to validate.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    protected void ValidateIdentifiedObject(IIdentifiedObject value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Mandatory(value.Name, "IdentifiedObject: shall have a name.");
        Container.Metadata.Validate(value.Name);
        ValidateCollection("IdentifiedObject.Identifiers", value.Identifiers, Container.Metadata.Validate);
        ValidateCollection("IdentifiedObject.Aliases", value.Aliases, Container.Naming.Dispatch);
        ValidateCollection("IdentifiedObject.Domains", value.Domains, Container.Referencing.Validate);
        Container.Naming.Validate(value.Remarks);
    }
}
