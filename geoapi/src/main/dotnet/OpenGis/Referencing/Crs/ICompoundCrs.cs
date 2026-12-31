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
using OpenGis.Referencing.Cs;

namespace OpenGis.Referencing.Crs;

/// <summary>
/// A CRS describing the position of points through two or more independent CRS.
/// Two CRS are independent of each other if coordinate values in one cannot be converted or
/// transformed into coordinate values in the other.
/// </summary>
/// <remarks>
/// <para>
/// For spatial coordinates, a number of constraints exist for the construction of compound CRS.
/// For example, the CRS that are combined should not contain any duplicate or redundant axes.
/// Valid combinations include (non-exhaustive list):
/// </para>
/// <list type="bullet">
///   <item>Geographic 2D + Vertical</item>
///   <item>Geographic 2D + Engineering 1D (near vertical)</item>
///   <item>Projected 2D + Vertical</item>
///   <item>Projected 2D + Engineering 1D (near vertical)</item>
///   <item>Engineering (horizontal 2D) + Vertical</item>
///   <item>Engineering (1D linear) + Vertical</item>
/// </list>
/// <para>
/// Any coordinate reference system, or any of the above listed combinations, can have an <see cref="ITemporalCrs"/>
/// added. More than one temporal CRS may be added if these axes represent different time quantities.
/// </para>
/// </remarks>
/// <seealso cref="ICrsAuthorityFactory.CreateCompoundCrs"/>
/// <seealso cref="ICrsFactory.CreateCompoundCrs"/>
[Uml("CompoundCRS", Specification.Iso19111)]
public interface ICompoundCrs : ICoordinateReferenceSystem
{
    /// <summary>
    /// Gets the ordered list of CRS components. The list may contain nested compound CRS.
    /// For a list without nesting, as required by ISO 19111, see <see cref="SingleComponents"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A four dimensional compound CRS can be made of three single CRS: a horizontal, a vertical and a temporal one.
    /// The horizontal and vertical CRS are often grouped in a three-dimensional compound CRS with its own metadata,
    /// in particular an EPSG code. If nested compound CRS were not allowed, the metadata of the 3D part would be lost.
    /// This loss can reduce the capability to search for the best transformation in a registry.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (generalization):</b> added as an alternative to the association defined by ISO 19111
    /// for resolving the problem of metadata loss. The ISO 19111 requirement is still available
    /// as <see cref="SingleComponents"/>.
    /// </para>
    /// </remarks>
    IReadOnlyList<ICoordinateReferenceSystem> Components { get; }

    /// <summary>
    /// Gets the ordered list of CRS components, none of which itself compound.
    /// If this compound CRS contains nested compound CRS components, then those components are flattened recursively
    /// in a sequence of <see cref="ISingleCrs"/> objects.
    /// </summary>
    /// <exception cref="InvalidOperationException">A compound CRS contains itself, directly or indirectly.</exception>
    [Uml("componentReferenceSystem", Obligation.Mandatory, Specification.Iso19111)]
    IReadOnlyList<ISingleCrs> SingleComponents
    {
        get
        {
            var singles = new List<ISingleCrs>();
            Flatten(this, singles, new Stack<ICompoundCrs>());
            return singles.AsReadOnly();
        }
    }

    /// <summary>
    /// Gets a view over all coordinate systems of this compound CRS.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The coordinate system shall have a <see cref="ICoordinateSystem.Dimension">dimension</see> equal to the sum
    /// of the dimensions of all <see cref="Components">components</see>, and axes obtained from the coordinate system
    /// of each component in the same order. The default implementation delegates to the components on each call.
    /// Implementers should provide their own implementation for better performance or other characteristics
    /// such as WKT support.
    /// </para>
    /// <para>
    /// <b>Departure from ISO 19111 (generalization):</b> ISO 19111 defines this property for <see cref="ISingleCrs"/>
    /// only. GeoAPI declares it for compound CRS as well for user convenience.
    /// </para>
    /// </remarks>
    ICoordinateSystem ICoordinateReferenceSystem.CoordinateSystem => new CompoundCs(this);

    /// <summary>
    /// Appends recursively all single components of the given compound CRS in the given list.
    /// </summary>
    /// <param name="compound">The compound CRS to flatten.</param>
    /// <param name="singles">The list where to add single components.</param>
    /// <param name="parents">The compound CRS being flattened, as a safety against infinite recursion.</param>
    private static void Flatten(ICompoundCrs compound, List<ISingleCrs> singles, Stack<ICompoundCrs> parents)
    {
        foreach (ICompoundCrs parent in parents)
        {
            if (ReferenceEquals(parent, compound))
            {
                throw new InvalidOperationException("Recursive components detected.");
            }
        }

        parents.Push(compound);
        foreach (ICoordinateReferenceSystem crs in compound.Components)
        {
            if (crs is ISingleCrs single)
            {
                singles.Add(single);
            }
            else if (crs is ICompoundCrs nested)
            {
                Flatten(nested, singles, parents);
            }
        }

        parents.Pop();
    }
}
