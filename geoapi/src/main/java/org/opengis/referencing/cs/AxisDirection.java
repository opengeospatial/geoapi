/*
 *    GeoAPI - Java interfaces for OGC/ISO standards
 *    Copyright © 2004-2025 Open Geospatial Consortium, Inc.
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
package org.opengis.referencing.cs;

import java.util.List;
import java.util.Optional;
import org.opengis.util.CodeList;
import org.opengis.annotation.UML;

import static org.opengis.annotation.Obligation.*;
import static org.opengis.annotation.Specification.*;


/**
 * The direction of positive increase in the coordinate value for a coordinate system axis.
 * This direction is exact in some cases, and is approximate in other cases.
 *
 * <p>Some coordinate systems use non-standard orientations.
 * For example, the first axis in South African grids usually points West, instead of East.
 * This information is relevant for algorithms converting South African grid coordinates into Lat/Long.</p>
 *
 * @author  OGC Topic 2 (for abstract model and documentation)
 * @author  Martin Desruisseaux (IRD, Geomatys)
 * @version 3.1
 * @since GeoAPI 1.0
 *
 * @see CoordinateSystemAxis#getDirection()
 */
@UML(identifier="AxisDirection", specification=ISO_19111)
public final class AxisDirection extends CodeList<AxisDirection> {
    /**
     * Serial number for compatibility with different versions.
     */
    private static final long serialVersionUID = -4405275475770755714L;

    /**
     * Unknown or unspecified axis orientation.
     *
     * @category Other
     *
     * @deprecated Replaced by {@link #UNSPECIFIED} in ISO 19111:2019.
     */
    @Deprecated(since = "3.1")
    @UML(identifier="CS_AxisOrientationEnum.CS_AO_Other", obligation=CONDITIONAL, specification=OGC_01009)
    public static final AxisDirection OTHER;

    /**
     * Axis positive direction is north.
     * In a geographic or projected <abbr>CRS</abbr>, north is defined through the geodetic reference frame.
     * In an engineering <abbr>CRS</abbr>, north may be defined with respect to an engineering object
     * rather than a geographical direction.
     *
     * @category Rose
     */
    @UML(identifier="north", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection NORTH;

    /**
     * Axis positive direction is approximately north-north-east.
     *
     * @category Rose
     */
    @UML(identifier="northNorthEast", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection NORTH_NORTH_EAST;

    /**
     * Axis positive direction is approximately north-east.
     *
     * @category Rose
     */
    @UML(identifier="northEast", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection NORTH_EAST;

    /**
     * Axis positive direction is approximately east-north-east.
     *
     * @category Rose
     */
    @UML(identifier="eastNorthEast", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection EAST_NORTH_EAST;

    /**
     * Axis positive direction is π/2 radians clockwise from north.
     * This is usually used for grid <var>X</var> coordinates and for longitude.
     *
     * @category Rose
     */
    @UML(identifier="east", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection EAST;

    /**
     * Axis positive direction is approximately east-south-east.
     *
     * @category Rose
     */
    @UML(identifier="eastSouthEast", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection EAST_SOUTH_EAST;

    /**
     * Axis positive direction is approximately south-east.
     *
     * @category Rose
     */
    @UML(identifier="southEast", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection SOUTH_EAST;

    /**
     * Axis positive direction is approximately south-south-east.
     *
     * @category Rose
     */
    @UML(identifier="southSouthEast", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection SOUTH_SOUTH_EAST;

    /**
     * Axis positive direction is π radians clockwise from north.
     *
     * @category Rose
     */
    @UML(identifier="south", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection SOUTH;

    /**
     * Axis positive direction is approximately south-south-west.
     *
     * @category Rose
     */
    @UML(identifier="southSouthWest", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection SOUTH_SOUTH_WEST;

    /**
     * Axis positive direction is approximately south-west.
     *
     * @category Rose
     */
    @UML(identifier="southWest", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection SOUTH_WEST;

    /**
     * Axis positive direction is approximately west-south-west.
     *
     * @category Rose
     */
    @UML(identifier="westSouthWest", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection WEST_SOUTH_WEST;

    /**
     * Axis positive direction is 3π/2 radians clockwise from north.
     * This is usually used for Grid <var>X</var> coordinates and Longitude.
     *
     * @category Rose
     */
    @UML(identifier="west", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection WEST;

    /**
     * Axis positive direction is approximately west-north-west.
     *
     * @category Rose
     */
    @UML(identifier="westNorthWest", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection WEST_NORTH_WEST;

    /**
     * Axis positive direction is approximately north-west.
     *
     * @category Rose
     */
    @UML(identifier="northWest", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection NORTH_WEST;

    /**
     * Axis positive direction is approximately north-north-west.
     *
     * @category Rose
     */
    @UML(identifier="northNorthWest", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection NORTH_NORTH_WEST;

    /**
     * Axis positive direction is up relative to gravity.
     * This is used for {@linkplain VerticalCS vertical coordinate systems}.
     *
     * @category Vertical
     */
    @UML(identifier="up", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection UP;

    /**
     * Axis positive direction is down relative to gravity.
     * This is used for {@linkplain VerticalCS vertical coordinate systems}.
     *
     * @category Vertical
     */
    @UML(identifier="down", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection DOWN;

    /**
     * Axis positive direction is toward geocentric <var>X</var>.
     * This is the direction in the equatorial plane from the center of the modeled planet
     * towards the intersection of the equator with the prime meridian.
     *
     * @category Geocentric
     */
    @UML(identifier="geocentricX", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection GEOCENTRIC_X;

    /**
     * Axis positive direction is toward geocentric <var>Y</var>.
     * This is the direction in the equatorial plane from the center of the modeled planet
     * towards the intersection of the equator and the meridian π/2 radians eastwards from the prime meridian.
     *
     * @category Geocentric
     */
    @UML(identifier="geocentricY", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection GEOCENTRIC_Y;

    /**
     * Axis positive direction is toward geocentric <var>Z</var>.
     * This is the direction from the center of the modeled planet
     * parallel to its rotation axis and towards its north pole.
     *
     * @category Geocentric
     */
    @UML(identifier="geocentricZ", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection GEOCENTRIC_Z;

    //  ┌───────────────────────────────────────────────────────────────────────────┐
    //  │ MAINTENANCE NOTE: `ReferenceSystemType.Image` assumes that all code list  │
    //  │ values from `COLUMN_POSITIVE` to `DISPLAY_DOWN` inclusive are for images. │
    //  └───────────────────────────────────────────────────────────────────────────┘

    /**
     * Axis positive direction is towards higher pixel column.
     *
     * @category Image
     */
    @UML(identifier="columnPositive", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection COLUMN_POSITIVE;

    /**
     * Axis positive direction is towards lower pixel column.
     *
     * @category Image
     */
    @UML(identifier="columnNegative", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection COLUMN_NEGATIVE;

    /**
     * Axis positive direction is towards higher pixel row.
     *
     * @category Image
     */
    @UML(identifier="rowPositive", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection ROW_POSITIVE;

    /**
     * Axis positive direction is towards lower pixel row.
     *
     * @category Image
     */
    @UML(identifier="rowNegative", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection ROW_NEGATIVE;

    /**
     * Axis positive direction is right in display.
     *
     * @category Display
     */
    @UML(identifier="displayRight", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection DISPLAY_RIGHT;

    /**
     * Axis positive direction is left in display.
     *
     * @category Display
     */
    @UML(identifier="displayLeft", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection DISPLAY_LEFT;

    /**
     * Axis positive direction is towards top of approximately vertical display surface.
     *
     * @category Display
     */
    @UML(identifier="displayUp", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection DISPLAY_UP;

    /**
     * Axis positive direction is towards bottom of approximately vertical display surface.
     *
     * @category Display
     */
    @UML(identifier="displayDown", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection DISPLAY_DOWN;

    /**
     * Axis positive direction is forward.
     * For an observer at the center of the object this will be towards its front, bow or nose.
     *
     * @category Engineering
     * @since GeoAPI 3.1
     */
    @UML(identifier="forward", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection FORWARD;

    /**
     * Axis positive direction is aft.
     * For an observer at the center of the object this will be towards its back, stern or tail.
     *
     * @category Engineering
     * @since GeoAPI 3.1
     */
    @UML(identifier="aft", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection AFT;

    /**
     * Axis positive direction is port.
     * For an observer looking forward from the center of the object this will be towards its left.
     *
     * @category Engineering
     * @since GeoAPI 3.1
     */
    @UML(identifier="port", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection PORT;

    /**
     * Axis positive direction is starboard.
     * For an observer looking forward from the center of the object this will be towards its right.
     *
     * @category Engineering
     * @since GeoAPI 3.1
     */
    @UML(identifier="starboard", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection STARBOARD;

    /**
     * Axis positive direction is clockwise from a specified direction.
     *
     * @category Engineering
     * @since GeoAPI 3.1
     */
    @UML(identifier="clockwise", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection CLOCKWISE;

    /**
     * Axis positive direction is counter clockwise from a specified direction.
     *
     * @category Engineering
     * @since GeoAPI 3.1
     */
    @UML(identifier="counterClockwise", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection COUNTER_CLOCKWISE;

    /**
     * Axis positive direction is towards the object.
     *
     * @category Engineering
     * @since GeoAPI 3.1
     */
    @UML(identifier="towards", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection TOWARDS;

    /**
     * Axis positive direction is away from the object.
     *
     * @category Engineering
     * @since GeoAPI 3.1
     */
    @UML(identifier="awayFrom", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection AWAY_FROM;

    /**
     * Axis positive direction is towards the future.
     * This is used for {@linkplain TimeCS temporal coordinate systems}.
     *
     * @category Temporal
     */
    @UML(identifier="future", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection FUTURE;

    /**
     * Axis positive direction is towards the past.
     * This is used for {@linkplain TimeCS temporal coordinate systems}.
     *
     * @category Temporal
     */
    @UML(identifier="past", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection PAST;

    /**
     * Axis positive direction is unspecified.
     *
     * @category Other
     * @since GeoAPI 3.1
     */
    @UML(identifier="unspecified", obligation=CONDITIONAL, specification=ISO_19111)
    public static final AxisDirection UNSPECIFIED;

    /**
     * All code list values created in the currently running <abbr>JVM</abbr>.
     */
    private static final List<AxisDirection> VALUES = initialValues(
        // Inline assignments for getting compiler error if a field is missing or duplicated.
        OTHER             = new AxisDirection("OTHER"),
        NORTH             = new AxisDirection("NORTH"),
        NORTH_NORTH_EAST  = new AxisDirection("NORTH_NORTH_EAST"),
        NORTH_EAST        = new AxisDirection("NORTH_EAST"),
        EAST_NORTH_EAST   = new AxisDirection("EAST_NORTH_EAST"),
        EAST              = new AxisDirection("EAST"),
        EAST_SOUTH_EAST   = new AxisDirection("EAST_SOUTH_EAST"),
        SOUTH_EAST        = new AxisDirection("SOUTH_EAST"),
        SOUTH_SOUTH_EAST  = new AxisDirection("SOUTH_SOUTH_EAST"),
        SOUTH             = new AxisDirection("SOUTH",             NORTH),
        SOUTH_SOUTH_WEST  = new AxisDirection("SOUTH_SOUTH_WEST",  NORTH_NORTH_EAST),
        SOUTH_WEST        = new AxisDirection("SOUTH_WEST",        NORTH_EAST),
        WEST_SOUTH_WEST   = new AxisDirection("WEST_SOUTH_WEST",   EAST_NORTH_EAST),
        WEST              = new AxisDirection("WEST",              EAST),
        WEST_NORTH_WEST   = new AxisDirection("WEST_NORTH_WEST",   EAST_SOUTH_EAST),
        NORTH_WEST        = new AxisDirection("NORTH_WEST",        SOUTH_EAST),
        NORTH_NORTH_WEST  = new AxisDirection("NORTH_NORTH_WEST",  SOUTH_SOUTH_EAST),
        UP                = new AxisDirection("UP"),
        DOWN              = new AxisDirection("DOWN",              UP),
        GEOCENTRIC_X      = new AxisDirection("GEOCENTRIC_X"),
        GEOCENTRIC_Y      = new AxisDirection("GEOCENTRIC_Y"),
        GEOCENTRIC_Z      = new AxisDirection("GEOCENTRIC_Z"),
        COLUMN_POSITIVE   = new AxisDirection("COLUMN_POSITIVE"),
        COLUMN_NEGATIVE   = new AxisDirection("COLUMN_NEGATIVE",   COLUMN_POSITIVE),
        ROW_POSITIVE      = new AxisDirection("ROW_POSITIVE"),
        ROW_NEGATIVE      = new AxisDirection("ROW_NEGATIVE",      ROW_POSITIVE),
        DISPLAY_RIGHT     = new AxisDirection("DISPLAY_RIGHT"),
        DISPLAY_LEFT      = new AxisDirection("DISPLAY_LEFT",      DISPLAY_RIGHT),
        DISPLAY_UP        = new AxisDirection("DISPLAY_UP"),
        DISPLAY_DOWN      = new AxisDirection("DISPLAY_DOWN",      DISPLAY_UP),
        FORWARD           = new AxisDirection("FORWARD"),
        AFT               = new AxisDirection("AFT",               FORWARD),
        PORT              = new AxisDirection("PORT"),
        STARBOARD         = new AxisDirection("STARBOARD",         PORT),
        CLOCKWISE         = new AxisDirection("CLOCKWISE"),
        COUNTER_CLOCKWISE = new AxisDirection("COUNTER_CLOCKWISE", CLOCKWISE),
        TOWARDS           = new AxisDirection("TOWARDS"),
        AWAY_FROM         = new AxisDirection("AWAY_FROM",         TOWARDS),
        FUTURE            = new AxisDirection("FUTURE"),
        PAST              = new AxisDirection("PAST",              FUTURE),
        UNSPECIFIED       = new AxisDirection("UNSPECIFIED"));

    static {
        UNSPECIFIED.opposite = UNSPECIFIED;
    }

    /**
     * The direction of negative coordinate values, or {@code null} if unknown.
     */
    private AxisDirection opposite;

    /**
     * Constructs an element of the given name.
     *
     * @param name  the name of the new element. This name shall not be in use by another element of this type.
     */
    private AxisDirection(final String name) {
        super(name);
    }

    /**
     * Constructs an element of the given name.
     *
     * @param name  the name of the new element. This name shall not be in use by another element of this type.
     * @param opposite  the direction of negative coordinate values.
     */
    @SuppressWarnings("LeakingThisInConstructor")
    private AxisDirection(final String name, final AxisDirection opposite) {
        super(name);
        this.opposite = opposite;
        opposite.opposite = this;
    }

    /**
     * Returns the direction of negative coordinate values.
     * For example, the opposite of {@link #NORTH} is {@link #SOUTH} and the opposite of {@link #FUTURE} is {@link #PAST}.
     * The opposite of the opposite (if present) is always {@code this}.
     *
     * @return direction of negative coordinate values.
     *
     * @since GeoAPI 3.1
     */
    public Optional<AxisDirection> opposite() {
        return Optional.ofNullable(opposite);
    }

    /**
     * Returns the list of {@code AxisDirection}s.
     *
     * @return the list of codes declared in the current JVM.
     */
    public static AxisDirection[] values() {
        return VALUES.toArray(AxisDirection[]::new);
    }

    /**
     * Returns the list of codes of the same kind as this code list element.
     * Invoking this method is equivalent to invoking {@link #values()}, except that
     * this method can be invoked on an instance of the parent {@code CodeList} class.
     *
     * @return all code {@linkplain #values() values} for this code list.
     */
    @Override
    public AxisDirection[] family() {
        return values();
    }

    /**
     * Returns the axis direction that matches the given name, or returns a new value if there is no match.
     * This methods returns the first instance (in declaration order) for which the {@linkplain #name() name}
     * is {@linkplain String#equalsIgnoreCase(String) equals, ignoring case}, to the given name.
     * If no existing instance is found, then a new one is created for the given name.
     *
     * @param  code  the name of the code to fetch or to create.
     * @return a code matching the given name.
     */
    public static AxisDirection valueOf(String code) {
        return valueOf(VALUES, code, AxisDirection::new);
    }
}
