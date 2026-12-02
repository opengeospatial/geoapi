/*
 *    GeoAPI - Java interfaces for OGC/ISO standards
 *    Copyright © 2023-2024 Open Geospatial Consortium, Inc.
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


/**
 * Java interfaces derived from specifications of <cite>International Organization for Standardization</cite> (ISO)
 * and <cite>Open Geospatial Consortium</cite> (OGC), pending review.
 * Some of those interfaces may migrate to the normative GeoAPI module when they will be considered ready.
 *
 * <p>Every interfaces defined in the <a href="http://www.geoapi.org/snapshot/">normative module</a> are reproduced here.
 * Consequently, importing the {@code geoapi-pending} module in a project is sufficient for using both the normative and
 * the experimental interfaces.</p>
 *
 * @version 4.0
 * @since GeoAPI 2.2
 */
module org.opengis.geoapi.pending {
    requires transitive org.opengis.geoapi;
    exports org.opengis.geometry.primitive;
    exports org.opengis.geometry.aggregate;
    exports org.opengis.geometry.complex;
    exports org.opengis.geometry.coordinate;
    exports org.opengis.coverage;
    exports org.opengis.coverage.grid;
    exports org.opengis.observation;
    exports org.opengis.observation.coverage;
    exports org.opengis.observation.sampling;
}
