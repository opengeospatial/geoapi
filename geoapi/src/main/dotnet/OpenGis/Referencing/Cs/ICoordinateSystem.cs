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
using OpenGis.Annotation;

namespace OpenGis.Referencing.Cs;

/// <summary>
/// Sequence of non-repeating coordinate system axes that spans a given coordinate space.
/// A coordinate system (CS) is derived from a set of (mathematical) rules
/// for specifying how coordinates in a given space are to be assigned to points.
/// The coordinate values in a coordinate tuple shall be recorded
/// in the order in which the coordinate system axes associations are recorded.
/// </summary>
/// <seealso cref="ICoordinateSystemAxis"/>
[Classifier(Stereotype.Abstract)]
[Uml("CoordinateSystem", Specification.Iso19111)]
public interface ICoordinateSystem : IIdentifiedObject
{
    /// <summary>
    /// Gets the dimension of the coordinate system, which is its number of axes.
    /// </summary>
    int Dimension { get; }

    /// <summary>
    /// Returns the axis for this coordinate system at the specified dimension.
    /// Each coordinate system must have at least one axis.
    /// </summary>
    /// <param name="dimension">The zero-based index of the axis.</param>
    /// <returns>The axis at the specified dimension.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="dimension"/> is negative,
    /// or equal to or greater than <see cref="Dimension"/>.</exception>
    // TODO(SWG): Q4 — GetAxis(int) + Dimension (as in Java) versus a list of axes.
    [Uml("axis", Obligation.Mandatory, Specification.Iso19111)]
    ICoordinateSystemAxis GetAxis(int dimension);
}
