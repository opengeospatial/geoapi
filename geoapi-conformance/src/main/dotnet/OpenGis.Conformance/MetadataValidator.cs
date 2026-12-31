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

namespace OpenGis.Conformance;

/// <summary>
/// Validates the metadata objects that are needed by the referencing interfaces:
/// identifiers, citations, extents and data quality.
/// </summary>
public class MetadataValidator : Validator
{
    /// <summary>
    /// Creates a new validator.
    /// </summary>
    /// <param name="container">The validators to use for validating other kinds of objects.</param>
    public MetadataValidator(ValidatorContainer container)
        : base(container)
    {
    }

    /// <summary>
    /// Validates an identifier and its authority.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IIdentifier? value)
    {
        if (value is null)
        {
            return;
        }
        Mandatory(value.Code, "Identifier: shall have a code.");
        Container.Naming.Validate(value.Description);
        Validate(value.Authority);
    }

    /// <summary>
    /// Validates a citation. An identifier of the citation can have the same citation as its authority.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(ICitation? value)
    {
        if (value is null)
        {
            return;
        }
        ValidateOnce(value, () =>
        {
            Mandatory(value.Title, "Citation: shall have a title.");
            Container.Naming.Validate(value.Title);
            Container.Naming.Validate(value.Edition);
            ValidateCollection("Citation.AlternateTitles", value.AlternateTitles, Container.Naming.Validate);
            ValidateCollection("Citation.Identifiers", value.Identifiers, Validate);
        });
    }

    /// <summary>
    /// Validates an extent and its geographic and vertical elements.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IExtent? value)
    {
        if (value is null)
        {
            return;
        }
        Container.Naming.Validate(value.Description);
        ValidateCollection("Extent.GeographicElements", value.GeographicElements, Dispatch);
        ValidateCollection("Extent.VerticalElements", value.VerticalElements, Validate);
    }

    /// <summary>
    /// Validates a geographic extent with the method for its type. Other types of extent have nothing to validate.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Dispatch(IGeographicExtent? value)
    {
        Validate(value as IGeographicDescription);
        Validate(value as IGeographicBoundingBox);
    }

    /// <summary>
    /// Validates a geographic area described by an identifier.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IGeographicDescription? value)
    {
        if (value is null)
        {
            return;
        }
        Mandatory(value.GeographicIdentifier, "GeographicDescription: shall have an identifier.");
        Validate(value.GeographicIdentifier);
    }

    /// <summary>
    /// Validates the longitudes and latitudes of a bounding box. The west bound can be greater than the east bound,
    /// because some implementations use this for boxes that cross the anti-meridian.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IGeographicBoundingBox? value)
    {
        if (value is null)
        {
            return;
        }
        double south = value.SouthBoundLatitude;
        double north = value.NorthBoundLatitude;
        RequireBetween(-180, 180, value.WestBoundLongitude, "GeographicBoundingBox: illegal west bound.");
        RequireBetween(-180, 180, value.EastBoundLongitude, "GeographicBoundingBox: illegal east bound.");
        RequireBetween(-90, 90, south, "GeographicBoundingBox: illegal south bound.");
        RequireBetween(-90, 90, north, "GeographicBoundingBox: illegal north bound.");
        Require(!(south > north), "GeographicBoundingBox: the south bound shall not be greater than the north bound.");
    }

    /// <summary>
    /// Validates the range of a vertical extent.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IVerticalExtent? value)
    {
        if (value is null)
        {
            return;
        }
        Require(value.MinimumValue <= value.MaximumValue,
            "VerticalExtent: the minimum value shall not be greater than the maximum value, or NaN.");
        // TODO: validate VerticalCrs when the CRS validator is available.
    }

    /// <summary>
    /// Validates an element of data quality, such as a positional accuracy.
    /// </summary>
    /// <param name="value">The object to validate, or <see langword="null"/> for doing nothing.</param>
    /// <exception cref="ConformanceException">If the object does not comply with a rule.</exception>
    public virtual void Validate(IElement? value)
    {
        if (value is null)
        {
            return;
        }
        ValidateOnce(value, () =>
        {
            Container.Naming.Validate(value.StandaloneQualityReportDetails);
            // TODO: validate the results when IResult has members.
            ValidateCollection("Element.Results", value.Results, static _ => { }, mandatory: true);
            ValidateCollection("Element.DerivedElements", value.DerivedElements, Validate);
        });
    }
}
