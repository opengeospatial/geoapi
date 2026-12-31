# Tasks: GeoAPI .NET binding

Task list derived from `CLAUDE.md` §6 (work plan) and `DESIGN.md` (FR-1 to FR-6, non-functional
requirements, milestones). Where they disagree, `CLAUDE.md` wins; differences are listed at the end.

Status: `[ ]` to do · `[~]` in review · `[x]` approved by Venkata · `[-]` deferred/blocked

## Rules for every task

1. Plan first: list files, show the Java -> C# mapping for every member, list anything the rules do not cover. No files until approved.
2. Read the Java source of every interface ported; copy `@UML` identifier and obligation exactly. Flag suspicious identifiers, never fix silently.
3. Apache 2.0 / OGC license header on every `.cs` file; XML doc comment on every public member, adapted from the Javadoc.
4. Open questions get `// TODO(SWG): ...` and are reported, not decided.
5. Finish with `dotnet build geoapi/src/main/dotnet/OpenGis.sln` (zero warnings) and `dotnet test geoapi/src/main/dotnet/OpenGis.sln`.
6. Stop for review after each task. Never commit, push or open PRs.

## Phase 0: foundation

### [x] 0.1 Solution skeleton

- Create `geoapi/src/main/dotnet/OpenGis.sln`, `Directory.Build.props`, `OpenGis/OpenGis.csproj`.
- `Directory.Build.props`: `net10.0`, `Nullable` enable, `TreatWarningsAsErrors` true, `GenerateDocumentationFile` true, `LangVersion` latest.
- Folders: `Annotation/ Util/ Util/Measure/ Metadata/ Parameter/ Referencing/{Crs,Cs,Datum,Operation}/ Geometry/`.
- Create `geoapi/src/test/dotnet/OpenGis.Tests` (xUnit; test packages allowed in the test project only).
- Checkpoint: approval needed to add `bin/` and `obj/` to `.gitignore`.
- Done when: empty solution builds with zero warnings and `dotnet test` runs.
- Done: classic `.sln` format; `geoapi/src/test/dotnet/Directory.Build.props` imports the main props; xUnit 2.9.3;
  `bin/` and `obj/` added to the root `.gitignore`. CLAUDE.md §8 test command needs updating to the solution path.

### [x] 0.2 `OpenGis.Annotation`

Source: `geoapi/src/main/java/org/opengis/annotation/`.

| Java | C# |
| --- | --- |
| `UML.java` | `UmlAttribute` (`[Uml(identifier, obligation, specification)]`, optional version) |
| `Classifier.java` | `ClassifierAttribute` |
| `Obligation.java` | `Obligation` enum, incl. `Forbidden` |
| `Specification.java` | `Specification` enum, Pascal-case members (`Iso19111`, ...) |
| `Stereotype.java` | `Stereotype` enum |
| `ResourceBundles.java` | not ported (Java-only mechanism) |

- Tests: attributes readable by reflection on types, properties and enum members.
- Done: `Version`/`DefaultVersion` are `int`; `Stereotype.DataType`; `Iso19115Part2`/`Iso19115Part3`;
  `DefaultVersion` is a C# 14 extension property in `SpecificationExtensions`; `OGC_07022` (marked for removal in Java) not ported.

### [x] 0.3 `OpenGis.Util` and `OpenGis.Util.Measure`

Source: `geoapi/src/main/java/org/opengis/util/`.

| Java | C# |
| --- | --- |
| `GenericName`, `LocalName`, `ScopedName`, `MemberName`, `TypeName`, `NameSpace`, `NameFactory` | `IGenericName`, `ILocalName`, `IScopedName`, `IMemberName`, `ITypeName`, `INameSpace`, `INameFactory` (`Head`/`Tip`; `aName` -> `ToString()`) |
| `InternationalString` | `IInternationalString` with `ToString(CultureInfo)` |
| `CodeList` | `CodeList<T>` with static `ValueOf(string)`; values kept in each subclass (Q5 closed) |
| `ControlledVocabulary` | Not ported: C# enums cannot implement it (Q1 closed); `CodeList<T>` carries its members |
| `Factory` | `IFactory` |
| `FactoryException`, `NoSuchIdentifierException`, `UnimplementedServiceException` | concrete exception classes |
| `Record`, `RecordSchema`, `RecordType`, `Type` | Deferred to Phase 2 (full metadata). Only referenced in Javadoc by `MemberName`/`TypeName`; used in code only by `metadata/content`, `distribution`, `quality`, `spatial`. The `Type` in `TypeName.toJavaType()` and `NameFactory.createTypeName(..., Type)` is `java.lang.reflect.Type` -> `System.Type`. |

`OpenGis.Util.Measure` (no Java source; Java uses JSR-385). Basis: CLAUDE.md §3 Units, DESIGN FR-5,
Python `opengis/util/measure.py`:

- `IUnitOfMeasure`: `Symbol`, `Name`, `Kind` (`UnitKind`), `SystemUnit`, `ToSystemUnit(double)`.
- `UnitKind`: length, angle, scale, time, ..., other; no member at 0.
- `IMeasure`: `Value`, `Unit`.
- No arithmetic, parsing or dimension algebra.

Done (merged in PR #119):
- `IFactory`, `INameFactory`, `UnimplementedServiceException` moved to 1.1: `Factory.getVendor()` returns `Citation`.
- `CodeList<T>` ported from the `dotnet-codelist-prototype` branch (no reflection). PR #119 review: values now kept in a
  private static field of each subclass (`InitialValues`, `GetValues(ref)`, `ValueOf(ref, ...)`, lock-free), as Java
  did in 97e0fd0d5 to fix a deadlock; `Family` is abstract as in Java. Names compared on Unicode letters and digits.
  Not `IComparable`, no serialization.
- `IControlledVocabulary` removed (PR #119 review, Q1 option a): enums stay C# `enum`.
- Name types (`IGenericName` family) carry `TODO(SWG)` Q6: removed from ISO 19103:2024; the replacement waits for
  the ISO 19111 revision (`IdentifiedObject.alias`), to be revisited last.
- `IInternationalString` and the name interfaces redeclare `ToString()` to carry docs and `[Uml("aName")]`/`[Uml("scopedName")]`;
  side effect: callers of `IInternationalString.ToString()` get analyzer CA1304 (use `ToString(CultureInfo)`).
- `ILocalName` defaults (`Depth`, `ParsedNames`, `Head`, `Tip`) are explicit default implementations; `[Uml]` kept on them.
- `TypeName.toJavaType()` -> `ITypeName.ToSystemType()` returning `Type?`.
- `FactoryException` has the 3 standard .NET constructors (Java's cause-only constructor dropped);
  `NoSuchIdentifierException` adds them to Java's two, `getIdentifierCode()` -> `string? IdentifierCode`.
- `UnitKind`: 11 members numbered from 1, each `[Uml("Uom...")]` (ISO 19103:2015 subtypes; no `UomCurrency`,
  no `UomVelocity` since GeoAPI currently uses units only with scalars), then `Other = 12`; no member at 0 so `default` is detectable.
  Member-level `[Uml]` on `IUnitOfMeasure`/`IMeasure` left as `TODO(SWG)` until verified against ISO 19103:2015 §C.4.

## Phase 1: ISO 19111 referencing (dependency order)

### [x] 1.1 `OpenGis.Metadata` subset

Only the members referencing needs.

| Java | C# |
| --- | --- |
| `metadata/citation/Citation` | `ICitation` |
| `metadata/Identifier` | `IIdentifier` |
| `metadata/extent/Extent` | `IExtent`, with `IGeographicExtent`, `IGeographicBoundingBox`, `IGeographicDescription` |
| `metadata/quality/PositionalAccuracy` | `IPositionalAccuracy`, with `IElement`, `IResult` |
| `util/Factory`, `util/NameFactory`, `util/UnimplementedServiceException` | `IFactory`, `INameFactory`, `UnimplementedServiceException` (moved from 0.3: need `ICitation`) |

Done (merged in PR #120):
- Namespaces `OpenGis.Metadata`, `.Citation`, `.Extent`, `.Quality`, as in the specification's package mapping table.
- Omitted members all have a default in Java, so adding them later does not break implementers:
  - `IExtent.VerticalElements`: added in step 1.5 (`IVerticalExtent` needs `IVerticalCrs`).
  - `IExtent.TemporalElements`, `ICitation` dates, `IResult.DateTime`: `TODO(SWG)` Q2.
  - Other `ICitation` members, measure, evaluation method, result scope, `IBoundingPolygon`: Phase 2 or later.
- `IResult` has no subtypes yet: `QuantitativeResult` needs the `Record` types (Phase 2). Until then, accuracy values
  cannot be read through the interfaces.
- Members deprecated in Java are not ported.
- `INameFactory` takes `string` where Java takes `CharSequence` (string or international string).
- `UnimplementedServiceException` has the 3 standard .NET constructors plus Java's two with factory and type.

### [x] 1.2 `OpenGis.Referencing`

| Java (`referencing/`) | C# |
| --- | --- |
| `IdentifiedObject` | `IIdentifiedObject` (with `Domains`; `ObjectUsage` omitted) |
| `ReferenceSystem` | `IReferenceSystem : IIdentifiedObject` |
| `ObjectDomain` | `IObjectDomain` |
| `AuthorityFactory`, `ObjectFactory` | `IAuthorityFactory`, `IObjectFactory` |
| `NoSuchAuthorityCodeException` | `NoSuchAuthorityCodeException` |

Done (merged in PR #120):
- `ReferenceSystemType` and `IReferenceSystem.ReferenceSystemType` moved to 1.5: `IsInstance` tests CRS and CS types.
- `IRegisterOperations` moved to 1.7: its abstract methods need `ICoordinateReferenceSystem` and `ICoordinateOperation`.
- `getAlias()` -> `Aliases` (plural, as other .NET collections); `[Uml("alias")]` and the `"alias"` key are unchanged.
- `Class<? extends IdentifiedObject>` arguments -> `System.Type`, with `ArgumentException` if not an `IIdentifiedObject`.
- `ToWkt()` throws `NotSupportedException` by default (Java `UnsupportedOperationException`).
- `IObjectFactory` property values: collections (including arrays) where Java requires arrays; keys unchanged.
- `NoSuchAuthorityCodeException` has the 3 standard .NET constructors plus Java's three.

### [x] 1.3 `OpenGis.Referencing.Cs`

Java `referencing/cs/`: `CoordinateSystem`, `CoordinateSystemAxis`, `AffineCS`, `CartesianCS`,
`CylindricalCS`, `EllipsoidalCS`, `LinearCS`, `ParametricCS`, `PolarCS`, `SphericalCS`, `TimeCS`,
`VerticalCS`, `AxisDirection`, `RangeMeaning`, `CoordinateDataType`, `TimeUnit`, `CSFactory`,
`CSAuthorityFactory`.

- C# names: `ICoordinateSystem`, `ICoordinateSystemAxis`, `IAffineCs`, `ICartesianCs`, ..., `ICsFactory`, `ICsAuthorityFactory`.
- `AxisDirection.Opposite` kept.
- `TODO(SWG)` Q4: `GetAxis(int)` + `Dimension` vs `Axes` list.

Done (merged in PR #120):
- `GetAxis(int)` + `Dimension` used pending Q4. An `Axes` list could be added later with a default implementation.
- `TimeCS` -> `ITemporalCs`, the ISO 19111:2019 name (`[Uml("TemporalCS")]`); factory methods are `CreateTemporalCs`.
- `TimeUnit` (package-private helper) and `TimeCS.getTemporalUnit()` not ported: conversion to `java.time`, no UML identifier.
- `@Produces` (Java internal annotation) not ported; needed only by `IRegisterOperations` (1.7), to be solved there.
- Fixed dimensions (1, 2 or 3) are explicit default implementations of `ICoordinateSystem.Dimension`.
- `ICsAuthorityFactory.CreateUnit` keeps the Java `@UML` identifier, which holds two names in one string.
- Internal class `Errors` holds the messages and type check shared by factory defaults (also for 1.4 to 1.7).

### [x] 1.4 `OpenGis.Referencing.Datum`

Java `referencing/datum/`: `Datum`, `DatumEnsemble`, `DynamicReferenceFrame`, `Ellipsoid`,
`EngineeringDatum`, `GeodeticDatum`, `ParametricDatum`, `PrimeMeridian`, `TemporalDatum`,
`VerticalDatum`, `RealizationMethod`, `DatumFactory`, `DatumAuthorityFactory`.

- `IEllipsoid` exposes `SemiMinorAxis`, `InverseFlattening`, `IsIvfDefinitive`.
- `IGeodeticDatum.Ellipsoid` non-nullable with documented null case.
- `TemporalDatum` origin type: `TODO(SWG)` Q2 if it uses `Temporal`/`Instant`.

Done (merged in PR #120):
- Omitted, `TODO(SWG)` Q2: `IDatum.AnchorEpoch` and `PublicationDate` (key constants kept), `IDynamicReferenceFrame.FrameReferenceEpoch`,
  `ITemporalDatum.Origin`, `IDatumFactory.CreateTemporalDatum` and the dynamic datum overloads. `FrameReferenceEpoch` and `Origin`
  are mandatory: adding them later will break implementers.
- `DatumEnsemble<?>` -> `IDatumEnsemble<IDatum>`; the interface is covariant (`out TDatum`).
- `getConventionalRS()` -> `ConventionalRS` (`RS` has two letters, so it stays upper case).
- Fixed in Java and C# after PR #120: `"GeodeticReferenceFrame"`.

### [x] 1.5 `OpenGis.Referencing.Crs`

Java `referencing/crs/`: `CoordinateReferenceSystem`, `SingleCRS`, `CompoundCRS`, `CompoundCS`,
`DerivedCRS`, `EngineeringCRS`, `GeodeticCRS`, `GeographicCRS`, `ParametricCRS`, `ProjectedCRS`,
`TemporalCRS`, `VerticalCRS`, `CRSFactory`, `CRSAuthorityFactory`.

- `CoordinateSystem` on `ICoordinateReferenceSystem` (derived, no `[Uml]`); redeclared with `[Uml]` on `ISingleCrs`.
- Sub-interfaces specialize with `new` + explicit default bridge (CLAUDE.md §3 pattern).
- `conversion` -> `ConversionFromBase`.
- From 1.2: `ReferenceSystemType` (code list, 28 values, with `IsInstance`) and `IReferenceSystem.ReferenceSystemType`.
- From 1.1: `IVerticalExtent` and `IExtent.VerticalElements`.
- `CompoundCS` lives in Java `crs` package: confirm C# namespace (`Crs` as in Java, or `Cs`).

Done (merged in PR #120):
- `Datum` and `DatumEnsemble` are nullable (conditional: one or the other).
- `CompoundCs` is an internal class in namespace `Crs`, as in Java.
- A class implementing both `IDerivedCrs` and, for example, `IGeodeticCrs` must implement `ISingleCrs.Datum` and
  `DatumEnsemble` explicitly, because it inherits two defaults. Documented in `IDerivedCrs`.
- `CreateDerivedCrs` takes an `ISingleCrs` base (Java announces this change). Component lists are `params IReadOnlyList<…>`.
- `ReferenceSystemType.GeographicIdentifier` has no condition: the ISO 19112 types are not ported.
- `referencing/gazetteer` (ISO 19112) is not in the plan and not ported.
- Reported in PR #120:
  - `CompoundCRS.flatten` throws "Recursive components detected" when a compound CRS has two nested compound components. Fixed in Java; C# never had the bug.
  - `ProjectedCRS.getDatum()` and `getDatumEnsemble()` are both `MANDATORY`, but only one can be present. Confirmed as an error; the correction depends on Q7.
  - `ReferenceSystem.getReferenceSystemType()` never returned `ENGINEERING_IMAGE` or `LINEAR`, because `ENGINEERING` was tested first.
    Fixed in Java and C#: `Engineering` is now after `Linear`, `EngineeringImage` and `EngineeringDesign`.

### [x] 1.6 `OpenGis.Parameter`

Java `parameter/`: `GeneralParameterDescriptor`, `GeneralParameterValue`, `ParameterDescriptor`,
`ParameterDescriptorGroup`, `ParameterValue`, `ParameterValueGroup`, `ParameterDirection`, and
exceptions `InvalidParameterCardinalityException`, `InvalidParameterNameException`,
`InvalidParameterTypeException`, `InvalidParameterValueException`, `ParameterNotFoundException`.

- Unified parameter framework (`OperationParameter` -> `IParameterDescriptor`).
- `ParameterDescriptor<T>` / `ParameterValue<T>` -> `IParameterDescriptor` / `IParameterValue` (not generic).

Done (merged in PR #120):
- Generic interfaces removed after the PR #120 review: their type safety does not justify two interfaces.
  Values are given as `object`, or by typed getters.
- `getValueType()` -> `ValueType` (`ITypeName`); `getValueClass()` -> `ValueClass` (`Type`).
- Getters that may fail are methods: `DoubleValue()`, `IntegerValue()`, `IntegerValueList()`, `BooleanValue()`, `StringValue()`, `ValueFile()`.
- `descriptor(name)`, `parameter(name)`, `groups(name)` -> `GetDescriptor`, `GetParameter`, `GetGroups`. Lists are read-only.
- Unit conversion: `IUnitOfMeasure` converts only to the system unit, so the default assumes a linear target unit, verifies the
  result, and throws `ArgumentException` otherwise.
- Exceptions extend `ArgumentException` or `InvalidOperationException` (Java `IllegalArgumentException`, `IllegalStateException`).
- Reported in PR #120, fixed in Java: `doubleValueList(Unit)` threw `InvalidParameterTypeException` for incompatible units, but its Javadoc said
  `IllegalArgumentException`. C# followed the Javadoc.

### [x] 1.7 `OpenGis.Referencing.Operation` and `OpenGis.Geometry` (two types)

Java `referencing/operation/`: `CoordinateOperation`, `SingleOperation`, `ConcatenatedOperation`,
`Conversion`, `Transformation`, `PassThroughOperation`, `PointMotionOperation`, `OperationMethod`,
`Formula`, `MathTransform`, `MathTransform1D`, `MathTransform2D`, `Matrix`, `MathTransformFactory`,
`CoordinateOperationFactory`, `CoordinateOperationAuthorityFactory`, and exceptions
`TransformException`, `NoninvertibleTransformException`, `OperationNotFoundException`.

- `ICoordinateOperation.MathTransform` (separate from the operation).
- Array transforms: `ReadOnlySpan<double>` source, `Span<double>` target.
- `Inverse()`, `Transform(...)`, `ToWkt()` stay methods.
- From 1.2: `RegisterOperations` -> `OpenGis.Referencing.IRegisterOperations`; `TODO(SWG)` Q3 (discovery).

Java `geometry/`: `DirectPosition` -> `OpenGis.Geometry.IDirectPosition`, `Envelope` -> `IEnvelope`. Nothing else from geometry.

Done (merged in PR #120):
- Omitted, `TODO(SWG)` Q2: `SourceEpoch` and `TargetEpoch` of operations. They are mandatory in `IPointMotionOperation`: adding
  them later will break implementers.
- `CoordinateOperation.transform(CoordinateSet)` added in step 1.8.
- `Matrix.getNumRow()`/`getNumCol()` -> `RowCount`/`ColumnCount`.
- `float[]` and buffer variants of `MathTransform.transform` not ported: spans of `double` replace arrays and `DoubleBuffer`; callers convert `float` data.
- `IMathTransform2D` uses `(double X, double Y)`; Java2D methods (`Point2D`, `createTransformedShape`) not ported.
- `MathTransform.Builder` -> `IMathTransformBuilder`.
- `IDirectPosition.GetCoordinates()` is a method because it returns a copy.
- `IRegisterOperations`: `Vendor` and `Authority` are null when no factory is available, as in Java (documented).
  `GetFactory(Class)` -> `GetFactory<T>()`. Discovery left to the application pending Q3.
- `UmlMappingTest` verifies the identifiers, obligations and stereotypes of all types of 1.4 to 1.7.

### [x] 1.8 `OpenGis.Coordinate`

Added to the plan after 1.7. Java `coordinate/`: `CoordinateSet`, `CoordinateMetadata`,
`MismatchedCoordinateMetadataException`, `MismatchedDimensionException`. `BufferToPoint` is an internal Java helper.

| Java | C# |
| --- | --- |
| `CoordinateSet` | `ICoordinateSet : IEnumerable<IDirectPosition>` |
| `CoordinateSet.getCoordinateMetadata()`, `getDimension()`, `iterator()` | `CoordinateMetadata`, `Dimension`, `GetEnumerator()` (`coordinateTuple`) |
| `CoordinateMetadata.getCoordinateReferenceSystem()` | `ICoordinateMetadata.CoordinateReferenceSystem` |
| `CoordinateMetadata.getCoordinateEpoch()` | `ICoordinateMetadata.CoordinateEpoch`: `TODO(SWG)` Q2 (conditional, has a default) |
| `MismatchedCoordinateMetadataException`, `MismatchedDimensionException` | same names, extending `ArgumentException` |
| `CoordinateOperation.transform(CoordinateSet)` | `ICoordinateOperation.Transform(ICoordinateSet)` |

Done (merged in PR #120):
- Omitted, `TODO(SWG)` Q2: `ICoordinateMetadata.CoordinateEpoch` (conditional, will have a default). Everything else is independent of Q2.
- `stream()` not ported: `IEnumerable<T>` provides LINQ, and `AsParallel()` for parallel processing.
- `asDoubleBuffers()` -> `IEnumerable<ReadOnlyMemory<double>>? AsDoubleBuffers()`. Null means "not available", empty means "no coordinates".
- `asFloatBuffers()` not ported, as the `float` transforms. Could be added later with a default.
- `Transform(ICoordinateSet)` is mandatory without default. `TransformException` may be thrown during enumeration (documented).
- `IMathTransform` documents `MismatchedDimensionException` for positions; the span method keeps `ArgumentException`.
- Python: `coordinate_referencea_system` (typo) reported in PR #120 and fixed. Not yet reported: the module is
  `opengis.referencing.coordinate` while Java and the specification use a top-level package.
- The ISO 19111 expert group may rename `CoordinateSet` (PR #120). No change for now.

## SWG deliverables (only when requested)

- [~] S.1 Agenda for the first Agora meeting: `docs/swg-agenda.md` (Q2, Q7, Q3, Q4).
- [~] S.2 `docs/iso19111-mapping.md`: ISO 19111 member mapping (Java member -> UML id -> C# member), generated from Java `@UML`, as a Markdown table in `geoapi/src/main/dotnet/docs/`.

## Phase 2, part 1: conformance validators

Library in `geoapi-conformance/src/main/dotnet/OpenGis.Conformance`, tests in `geoapi-conformance/src/test/dotnet`.
Failures are reported by `ConformanceException`, so the library has no dependency on a test framework.

- [~] 2.1 Foundation: `Validator`, `ValidatorContainer`, `NameValidator`, `MetadataValidator`, `ReferencingValidator`.
- [~] 2.2 `CoordinateSystemValidator`: coordinate systems and axes.
- [~] 2.3 `ParameterValidator`: descriptors, values and groups.
- [~] 2.4 `OperationValidator`: math transforms, operation methods and formulas only.
- Differences with the Java validators: a spherical CS can have 2 dimensions, opposite axes are not perpendicular,
  the unit of an axis is optional where the interface allows it, and parameter values are converted to the unit
  of their descriptor before the verification of their range.
- [-] Validators of datums, CRS and coordinate operations: wait for Q2 and Q7.
- [-] Numerical tests (`TransformTestCase`, `AffineTransformTest`) and ProjNet adapter: separate plans.

## Later phases (not scheduled)

- Phase 2: conformance suite in `geoapi-conformance/src/main/dotnet` (validators `CRSValidator`, `CSValidator`, `DatumValidator`, `OperationValidator`, `ParameterValidator`; then `ObjectFactoryTest`, `AuthorityFactoryTest`, `ParameterizedTransformTest`, `AffineTransformTest`, `WKTParserTest`); ProjNet adapter; full metadata (ISO 19115-1/-2, 19157).
- Phase 3: `OpenGis.Geometry`, `.Feature`, `.Filter`, `.Temporal`; .NET profile annex; NuGet release.

## Deferred / blocked (needs a decision)

- [-] `Microsoft.CodeAnalysis.PublicApiAnalyzers` (DESIGN NFR): conflicts with "no dependencies beyond the BCL".
- [-] GitHub Actions workflow (DESIGN NFR): `.github` must not be modified without approval.
- [-] NuGet packaging, SourceLink, symbols, versioning `4.0.0-preview.N` (DESIGN NFR): publication not decided.
- [x] User README (`geoapi/src/main/dotnet/README.md`): update its Status table as each step lands.
- [ ] DocFX API reference site (DESIGN NFR): agreed to add with 0.3, as a local dotnet tool (no library dependency);
  one overview page per namespace written with each step. Publishing on geoapi.org is the maintainer's decision.
- [-] Specification `.NET` column and `profiles/dotnet` annex: `src/main/metanorma` on hold.
- [-] D.1 Refresh DESIGN.md naming to `OpenGis` conventions (optional; your call).

## Open questions (do not decide)

| # | Question | Affects |
| --- | --- | --- |
| Q1 | ~~Enumerations vs `IControlledVocabulary`~~ Closed in PR #119: interface dropped, enums stay C# `enum` | 0.2, 0.3, every enum |
| Q2 | .NET types for `PositionInTime`, `Time`, `Instant` | 1.1 (`IExtent`), 1.4 (`IDatum`, `IDynamicReferenceFrame`, `ITemporalDatum`), 1.7 (epochs), 1.8 (`ICoordinateMetadata`) |
| Q3 | Implementation discovery for `IRegisterOperations` | 1.7 |
| Q4 | `GetAxis(int)` + `Dimension` vs `Axes` list | 1.3 |
| Q5 | ~~Whether the `CodeList<T>` registry lives in the base class~~ Closed in PR #119: in each subclass, as in Java | 0.3 |
| Q6 | Replacement for the `GenericName` family, removed from ISO 19103:2024. Waits for the ISO 19111 revision; revisit last (PR #119) | 0.3, 1.2 (`Aliases`), 1.6 (parameter names) |
| Q7 | Anticipate the ISO 19111 revision: a single mandatory `datum` property, no `datumEnsemble`, and `DatumEnsemble` as a subtype of `Datum`. Proposed by Martin in PR #120 for the next SWG meeting; not yet approved by ISO or OGC | 1.4 (`IDatumEnsemble`), 1.5 (every `ISingleCrs`), conformance validators |

Also open from DESIGN.md: NuGet under OGC account; where adapters live; `netstandard2.1` support.
Closed: attribute name is `[Uml]` (`UmlAttribute`).

## DESIGN.md vs CLAUDE.md differences (CLAUDE.md applies)

| DESIGN.md | CLAUDE.md |
| --- | --- |
| Root `OpenGIS`; `UMLAttribute`/`[UML]`; `ISingleCRS`; `Specification.ISO_19111` | `OpenGis`; `UmlAttribute`/`[Uml]`; `ISingleCrs`; `Specification.Iso19111` |
| Annotation has no `ClassifierAttribute` | `ClassifierAttribute` and `Obligation.Forbidden` included |
| Metadata subset: `ICitation`, `IIdentifier`, `IExtent` | adds `IPositionalAccuracy` |
| `Time` -> `TimeOnly` | open question Q2 |
| Collections -> `IReadOnlySet`/`IReadOnlyList` | `IReadOnlyCollection<T>` by default; list/set only when ordered/unique |
| Attribute name is an open question | decided: `[Uml]` |
| PublicApiAnalyzers, CI, NuGet, SourceLink, DocFX | no extra dependencies, no `.github` edits, no packaging config |
| Geometry entirely in Phase 3 | `IDirectPosition`, `IEnvelope` added in 1.7 |
