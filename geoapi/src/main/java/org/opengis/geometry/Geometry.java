/*
 *    GeoAPI - Java interfaces for OGC/ISO standards
 *    Copyright © 2003-2024 Open Geospatial Consortium, Inc.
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
package org.opengis.geometry;

import org.opengis.annotation.UML;
import static org.opengis.annotation.Specification.*;


/**
 * Parent interface of any geometry, a set of direct positions in a coordinate reference system.
 * A geometry behaves as a possibly infinite set of positions.
 *
 * <p>This is currently a place-holder for future development.</p>
 *
 * @author  Martin Desruisseaux (IRD, Geomatys)
 * @version 3.1
 * @since GeoAPI 3.0
 */
@UML(identifier="Geometry", specification=ISO_19107)
public interface Geometry {
    /**
     * Returns the minimum bounding box for this geometry.
     * The representation of an envelope is as two direct positions,
     * one containing all the minimums, and another all the maximums.
     * In some cases, this coordinate will be outside the range of validity for the Spatial Reference System.
     *
     * @return envelope in geometry coordinate reference system.
     *
     * @since GeoAPI 3.1
     */
    @UML(identifier="envelope", specification=ISO_19107)
    Envelope getEnvelope();
}
