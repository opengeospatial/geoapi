# GeoAPI SWG meeting: .NET binding agenda

## Status

The C# interfaces for referencing by coordinates (ISO 19111) are merged, with the metadata, parameter and geometry
types that they need. Five questions are open. The first two change interfaces that everybody will implement, so they
should be decided before anyone starts an implementation.

The [ISO 19111 member mapping](iso19111-mapping.md) lists every Java member with its UML identifier and C# equivalent.

| # | Decision requested | Urgency |
| --- | --- | --- |
| 1 | Which .NET types represent dates and epochs? | Blocks the completion of ISO 19111 |
| 2 | Do we anticipate the ISO 19111 change to a single `datum` property? | Affects Java and C# |
| 3 | What must the .NET binding include for GeoAPI 4.0? | Determines the remaining work before the release |
| 4 | How does an application find an implementation? | Can wait for the first implementation |
| 5 | Does a coordinate system also provide a list of axes? | Can be added later without breaking change |

## 1. Dates and epochs

Java uses `java.time.temporal.Temporal`, a common parent of types such as `Year`, `YearMonth`, `LocalDate` and `Instant`.
The type therefore tells how precise the value is. .NET has `DateOnly` and `DateTimeOffset`, but no common parent, no type
for a year or a month alone, and no support for non-Gregorian calendars of other planets.

These members are omitted until a type is chosen. Adding a mandatory member breaks existing implementations.

| Members | Obligation |
| --- | --- |
| `IDynamicReferenceFrame.FrameReferenceEpoch`, `ITemporalDatum.Origin` | Mandatory |
| `IPointMotionOperation.SourceEpoch` and `TargetEpoch` | Mandatory |
| `ICoordinateOperation.SourceEpoch` and `TargetEpoch`, `ICoordinateMetadata.CoordinateEpoch` | Conditional |
| `IDatum.AnchorEpoch` and `PublicationDate` | Optional |

| Option | For | Against |
| --- | --- | --- |
| A. `DateTimeOffset` everywhere | Standard type, simple | An epoch known only as "2010" becomes a precise instant |
| B. Decimal year (`double`) for epochs, `DateTimeOffset` for other dates | ISO 19111 expresses epochs as decimal years | Differs from Java; two representations |
| C. A small GeoAPI type holding a date and its precision | Keeps the precision, closest to Java | One more type to specify and maintain |
| D. `object`, documented as one of the .NET date types | Closest to the flexibility of `Temporal` | No help from the compiler |

**Decision requested:** one option for epochs, and whether other dates use the same type.

## 2. A single `datum` property

ISO 19111:2019 gives each single CRS two conditional properties, `datum` and `datumEnsemble`, and one of them must be present.
The expert group revising ISO 19111 accepted in principle to return to a single `datum` property, with `DatumEnsemble` as a
subtype of `Datum`. This would also allow nested ensembles. The change is not yet approved by ISO or OGC.

Martin proposed, in the review of [PR #120](https://github.com/opengeospatial/geoapi/pull/120), to anticipate this change in GeoAPI.

- **For:** `datum` becomes mandatory and never null. `datumEnsemble` disappears from all CRS interfaces, and the ensemble
  argument from the CRS factory methods. Making this change after GeoAPI 4.0 would be a breaking change.
- **Against:** GeoAPI would depart from the published standard, with no guarantee that the revision keeps this change.

One point needs an answer in both Java and C#. The datum of a geodetic CRS is declared as a geodetic datum, but an ensemble
that is only a `Datum` is not a geodetic datum. Either the declared type becomes the general `Datum`, or an ensemble of geodetic
datums must also be a geodetic datum.

**Decision requested:** anticipate the change in GeoAPI 4.0, or keep the ISO 19111:2019 model.

## 3. Scope of the .NET binding for GeoAPI 4.0

The scope clause of the specification covers metadata, referencing, features and filters. The .NET binding currently covers
referencing, with only the metadata, parameter and geometry types that referencing needs. The full metadata, feature, filter
and temporal packages are not started.

| Option | For | Against |
| --- | --- | --- |
| A. Referencing only, with the types that it needs | Almost complete; can be tested soon with a real implementation | The .NET profile covers less than the specification scope |
| B. Referencing and full metadata | Also covers ISO 19115 | Metadata is a large set of types to port and review |
| C. The same packages as Java | One scope for both languages | Most work; the release may have to wait for .NET |

With A or B, the specification must state which packages the .NET profile covers. New packages can be added in a later
version without breaking existing implementations. With A, the metadata interfaces that are only partially defined, such as
`ICitation`, also need new members later, and those members need default implementations to avoid breaking changes.

**Decision requested:** one of the three options, and whether a tested implementation is required before the release.

## 4. Finding an implementation

In Java, an application finds an implementation of `RegisterOperations` with `ServiceLoader` and `module-info`.
.NET has no equivalent in its base class library that is commonly used for this purpose.

**Proposal:** GeoAPI does not define a mechanism in C#. The application creates the implementation of `IRegisterOperations`,
or receives it by dependency injection, which is the usual practice in .NET. The other factories are then available
from `GetFactory<T>()`.

**Decision requested:** accept the proposal, or specify a discovery mechanism.

## 5. Axes of a coordinate system

ISO 19111 defines `axis` as an ordered association. C# currently follows Java, with `Dimension` and `GetAxis(int)`.
A read-only list named `Axes` would be more natural in .NET, for example in a `foreach` loop.

| Option | Consequence |
| --- | --- |
| A. Keep `GetAxis(int)` and `Dimension` only | Same as Java |
| B. Add `Axes` with a default implementation based on `GetAxis(int)` | More convenient; two ways to get an axis |
| C. Replace `GetAxis(int)` by `Axes` | Most natural in .NET; differs from Java and breaks the current interface |

**Decision requested:** one of the three options.

## For information

- `CoordinateSet` may be renamed in the ISO 19111 revision. No change is proposed now.
- `GenericName` and its related types were removed from ISO 19103:2024. Their replacement waits for the ISO 19111 revision.
- The next work on the .NET side is a set of conformance validators, then an adapter for the ProjNet library
  as a first test of the interfaces with real data.
