# ISO 19111 member mapping: Java to C#

This table shows how each ISO 19111 element of the Java API appears in the C# binding. It is generated from the
`@UML` annotations of the Java API and the `[Uml]` attributes of the C# binding, and covers
57 types and 181 members.

- **UML identifier:** as annotated in Java. The specification is shown in parentheses when it is not ISO 19111.
- **Obl.:** obligation, as annotated in Java. M is mandatory, C conditional, O optional and F forbidden.
- **Omitted, Q2:** the C# member waits for the choice of .NET types for dates and epochs (17 rows).
- A member is repeated in a sub-interface when that interface gives it a more specific type, obligation or default value.

Not included: factories and math transforms (from OGC 01-009, not ISO 19111), and members that GeoAPI adds
without a UML identifier.

## Base types

Java package `org.opengis.referencing`, C# namespace `OpenGis.Referencing`.

### `IIdentifiedObject`

Java `IdentifiedObject`, UML `IdentifiedObject`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getName()` | `name` | M | `IIdentifier Name` |
| `getAlias()` | `alias` | O | `IReadOnlyCollection<IGenericName> Aliases` |
| `getIdentifiers()` | `identifier` | O | `IReadOnlySet<IIdentifier> Identifiers` |
| `getDomains()` | `ObjectUsage.domain` | O | `IReadOnlyCollection<IObjectDomain> Domains` |
| `getRemarks()` | `remarks` | O | `IInternationalString? Remarks` |

### `IObjectDomain`

Java `ObjectDomain`, UML `ObjectDomain`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getScope()` | `scope` | M | `IInternationalString Scope` |
| `getDomainOfValidity()` | `domainOfValidity` | M | `IExtent DomainOfValidity` |

### `IRegisterOperations`

Java `RegisterOperations`, UML `RegisterOperations`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `findCoordinateReferenceSystem()` | `findCoordinateReferenceSystem` | M | `ICoordinateReferenceSystem FindCoordinateReferenceSystem(string code)` |
| `findCoordinateOperation()` | `findCoordinateOperation` | M | `ICoordinateOperation FindCoordinateOperation(string code)` |
| `findCoordinateOperations()` | `findCoordinateOperations` | M | `IReadOnlySet<ICoordinateOperation> FindCoordinateOperations(ICoordinateReferenceSystem source, ICoordinateReferenceSystem target)` |
| `areMembersOfSameEnsemble()` | `areMembersOfSameEnsemble` | M | `bool AreMembersOfSameEnsemble(ICoordinateReferenceSystem source, ICoordinateReferenceSystem target)` |

## Coordinate systems

Java package `org.opengis.referencing.cs`, C# namespace `OpenGis.Referencing.Cs`.

### `IAffineCs`

Java `AffineCS`, UML `AffineCS`

No member of its own.

### `AxisDirection`

Java `AxisDirection`, UML `AxisDirection`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `NORTH` | `north` | C | `North` |
| `NORTH_NORTH_EAST` | `northNorthEast` | C | `NorthNorthEast` |
| `NORTH_EAST` | `northEast` | C | `NorthEast` |
| `EAST_NORTH_EAST` | `eastNorthEast` | C | `EastNorthEast` |
| `EAST` | `east` | C | `East` |
| `EAST_SOUTH_EAST` | `eastSouthEast` | C | `EastSouthEast` |
| `SOUTH_EAST` | `southEast` | C | `SouthEast` |
| `SOUTH_SOUTH_EAST` | `southSouthEast` | C | `SouthSouthEast` |
| `SOUTH` | `south` | C | `South` |
| `SOUTH_SOUTH_WEST` | `southSouthWest` | C | `SouthSouthWest` |
| `SOUTH_WEST` | `southWest` | C | `SouthWest` |
| `WEST_SOUTH_WEST` | `westSouthWest` | C | `WestSouthWest` |
| `WEST` | `west` | C | `West` |
| `WEST_NORTH_WEST` | `westNorthWest` | C | `WestNorthWest` |
| `NORTH_WEST` | `northWest` | C | `NorthWest` |
| `NORTH_NORTH_WEST` | `northNorthWest` | C | `NorthNorthWest` |
| `UP` | `up` | C | `Up` |
| `DOWN` | `down` | C | `Down` |
| `GEOCENTRIC_X` | `geocentricX` | C | `GeocentricX` |
| `GEOCENTRIC_Y` | `geocentricY` | C | `GeocentricY` |
| `GEOCENTRIC_Z` | `geocentricZ` | C | `GeocentricZ` |
| `COLUMN_POSITIVE` | `columnPositive` | C | `ColumnPositive` |
| `COLUMN_NEGATIVE` | `columnNegative` | C | `ColumnNegative` |
| `ROW_POSITIVE` | `rowPositive` | C | `RowPositive` |
| `ROW_NEGATIVE` | `rowNegative` | C | `RowNegative` |
| `DISPLAY_RIGHT` | `displayRight` | C | `DisplayRight` |
| `DISPLAY_LEFT` | `displayLeft` | C | `DisplayLeft` |
| `DISPLAY_UP` | `displayUp` | C | `DisplayUp` |
| `DISPLAY_DOWN` | `displayDown` | C | `DisplayDown` |
| `FORWARD` | `forward` | C | `Forward` |
| `AFT` | `aft` | C | `Aft` |
| `PORT` | `port` | C | `Port` |
| `STARBOARD` | `starboard` | C | `Starboard` |
| `CLOCKWISE` | `clockwise` | C | `Clockwise` |
| `COUNTER_CLOCKWISE` | `counterClockwise` | C | `CounterClockwise` |
| `TOWARDS` | `towards` | C | `Towards` |
| `AWAY_FROM` | `awayFrom` | C | `AwayFrom` |
| `FUTURE` | `future` | C | `Future` |
| `PAST` | `past` | C | `Past` |
| `UNSPECIFIED` | `unspecified` | C | `Unspecified` |

### `ICartesianCs`

Java `CartesianCS`, UML `CartesianCS`

No member of its own.

### `CoordinateDataType`

Java `CoordinateDataType`, UML `CoordinateDataType`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `INTEGER` | `integer` | C | `Integer` |
| `MEASURE` | `measure` | C | `Measure` |
| `DATE_TIME` | `dateTime` | C | `DateTime` |

### `ICoordinateSystem`

Java `CoordinateSystem`, UML `CoordinateSystem`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getAxis()` | `axis` | M | `ICoordinateSystemAxis GetAxis(int dimension)` |

### `ICoordinateSystemAxis`

Java `CoordinateSystemAxis`, UML `CoordinateSystemAxis`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getAbbreviation()` | `axisAbbrev` | M | `string Abbreviation` |
| `getDirection()` | `axisDirection` | M | `AxisDirection Direction` |
| `getUnit()` | `axisUnitID` | C | `IUnitOfMeasure? Unit` |
| `getMinimumValue()` | `minimumValue` | O | `double MinimumValue` |
| `getMaximumValue()` | `maximumValue` | O | `double MaximumValue` |
| `getRangeMeaning()` | `rangeMeaning` | C | `RangeMeaning? RangeMeaning` |

### `ICylindricalCs`

Java `CylindricalCS`, UML `CylindricalCS`

No member of its own.

### `IEllipsoidalCs`

Java `EllipsoidalCS`, UML `EllipsoidalCS`

No member of its own.

### `ILinearCs`

Java `LinearCS`, UML `LinearCS`

No member of its own.

### `IParametricCs`

Java `ParametricCS`, UML `ParametricCS`

No member of its own.

### `IPolarCs`

Java `PolarCS`, UML `PolarCS`

No member of its own.

### `RangeMeaning`

Java `RangeMeaning`, UML `RangeMeaning`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `EXACT` | `exact` | C | `Exact` |
| `WRAPAROUND` | `wraparound` | C | `Wraparound` |

### `ISphericalCs`

Java `SphericalCS`, UML `SphericalCS`

No member of its own.

### `ITemporalCs`

Java `TimeCS`, UML `TemporalCS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getCoordinateType()` | `coordinateType` | M | `CoordinateDataType CoordinateType` |

### `IVerticalCs`

Java `VerticalCS`, UML `VerticalCS`

No member of its own.

## Datums

Java package `org.opengis.referencing.datum`, C# namespace `OpenGis.Referencing.Datum`.

### `IDatum`

Java `Datum`, UML `Datum`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getAnchorDefinition()` | `anchorDefinition` | O | `IInternationalString? AnchorDefinition` |
| `getAnchorEpoch()` | `anchorEpoch` | O | *omitted, Q2* |
| `getPublicationDate()` | `publicationDate` | O | *omitted, Q2* |
| `getConventionalRS()` | `conventionalRS` | O | `IIdentifiedObject? ConventionalRS` |

### `IDatumEnsemble<TDatum>`

Java `DatumEnsemble`, UML `DatumEnsemble`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getMembers()` | `datum` | M | `IReadOnlyCollection<TDatum> Members` |
| `getEnsembleAccuracy()` | `ensembleAccuracy` | M | `IPositionalAccuracy EnsembleAccuracy` |

### `IDynamicReferenceFrame`

Java `DynamicReferenceFrame`, UML type not annotated

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getFrameReferenceEpoch()` | `frameReferenceEpoch` | M | *omitted, Q2* |

### `IEllipsoid`

Java `Ellipsoid`, UML `Ellipsoid`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getAxisUnit()` | `getAxisUnit` (OGC 01-009) | M | `IUnitOfMeasure AxisUnit` |
| `getSemiMajorAxis()` | `semiMajorAxis` | M | `double SemiMajorAxis` |
| `getSemiMedianAxis()` | `semiMedianAxis` | O | `double? SemiMedianAxis` |
| `getSemiMinorAxis()` | `secondDefiningParameter.semiMinorAxis` | C | `double SemiMinorAxis` |
| `getInverseFlattening()` | `secondDefiningParameter.inverseFlattening` | C | `double InverseFlattening` |
| `isIvfDefinitive()` | `CS_Ellipsoid.isIvfDefinitive` (OGC 01-009) | M | `bool IsIvfDefinitive` |
| `isSphere()` | `secondDefiningParameter.isSphere` | C | `bool IsSphere` |

### `IEngineeringDatum`

Java `EngineeringDatum`, UML `EngineeringDatum`

No member of its own.

### `IGeodeticDatum`

Java `GeodeticDatum`, UML `GeodeticReferenceFrame`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getEllipsoid()` | `ellipsoid` | C | `IEllipsoid Ellipsoid` |
| `getPrimeMeridian()` | `primeMeridian` | M | `IPrimeMeridian PrimeMeridian` |

### `IParametricDatum`

Java `ParametricDatum`, UML `ParametricDatum`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getDatumDefiningParameter()` | `datumDefiningParameter` | O | `IParameterValueGroup? DatumDefiningParameter` |

### `IPrimeMeridian`

Java `PrimeMeridian`, UML `PrimeMeridian`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getGreenwichLongitude()` | `greenwichLongitude` | M | `double GreenwichLongitude` |
| `getAngularUnit()` | `getAngularUnit` (OGC 01-009) | M | `IUnitOfMeasure AngularUnit` |

### `RealizationMethod`

Java `RealizationMethod`, UML `RealizationMethod`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `LEVELLING` | `levelling` | C | `Levelling` |
| `GEOID` | `geoid` | C | `Geoid` |
| `TIDAL` | `tidal` | C | `Tidal` |

### `ITemporalDatum`

Java `TemporalDatum`, UML `TemporalDatum`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getOrigin()` | `origin` | M | *omitted, Q2* |

### `IVerticalDatum`

Java `VerticalDatum`, UML `VerticalReferenceFrame`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getRealizationMethod()` | `realizationMethod` | O | `RealizationMethod? RealizationMethod` |

## Coordinate reference systems

Java package `org.opengis.referencing.crs`, C# namespace `OpenGis.Referencing.Crs`.

### `ICompoundCrs`

Java `CompoundCRS`, UML `CompoundCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getSingleComponents()` | `componentReferenceSystem` | M | `IReadOnlyList<ISingleCrs> SingleComponents` |

### `ICoordinateReferenceSystem`

Java `CoordinateReferenceSystem`, UML `CRS`

No member of its own.

### `IDerivedCrs`

Java `DerivedCRS`, UML `DerivedCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getBaseCRS()` | `baseCRS` | M | `ISingleCrs BaseCrs` |
| `getConversionFromBase()` | `derivingConversion` | M | `IConversion ConversionFromBase` |

### `IEngineeringCrs`

Java `EngineeringCRS`, UML `EngineeringCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getDatum()` | `datum` | C | `IEngineeringDatum? Datum` |
| `getDatumEnsemble()` | `datumEnsemble` | C | `IDatumEnsemble<IEngineeringDatum>? DatumEnsemble` |

### `IGeodeticCrs`

Java `GeodeticCRS`, UML `GeodeticCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getDatum()` | `datum` | C | `IGeodeticDatum? Datum` |
| `getDatumEnsemble()` | `datumEnsemble` | C | `IDatumEnsemble<IGeodeticDatum>? DatumEnsemble` |

### `IGeographicCrs`

Java `GeographicCRS`, UML `GeographicCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getCoordinateSystem()` | `coordinateSystem` | M | `IEllipsoidalCs CoordinateSystem` |

### `IParametricCrs`

Java `ParametricCRS`, UML `ParametricCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getCoordinateSystem()` | `coordinateSystem` | M | `IParametricCs CoordinateSystem` |
| `getDatum()` | `datum` | C | `IParametricDatum? Datum` |
| `getDatumEnsemble()` | `datumEnsemble` | C | `IDatumEnsemble<IParametricDatum>? DatumEnsemble` |

### `IProjectedCrs`

Java `ProjectedCRS`, UML `ProjectedCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getBaseCRS()` | `baseCRS` | M | `IGeodeticCrs BaseCrs` |
| `getCoordinateSystem()` | `coordinateSystem` | M | `ICartesianCs CoordinateSystem` |
| `getDatum()` | `datum` | M | `IGeodeticDatum? Datum` |
| `getDatumEnsemble()` | `datumEnsemble` | M | `IDatumEnsemble<IGeodeticDatum>? DatumEnsemble` |

### `ISingleCrs`

Java `SingleCRS`, UML `SingleCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getCoordinateSystem()` | `coordinateSystem` | M | `ICoordinateSystem CoordinateSystem` |
| `getDatum()` | `datum` | C | `IDatum? Datum` |
| `getDatumEnsemble()` | `datumEnsemble` | C | `IDatumEnsemble<IDatum>? DatumEnsemble` |

### `ITemporalCrs`

Java `TemporalCRS`, UML `TemporalCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getCoordinateSystem()` | `coordinateSystem` | M | `ITemporalCs CoordinateSystem` |
| `getDatum()` | `datum` | C | `ITemporalDatum? Datum` |
| `getDatumEnsemble()` | `datumEnsemble` | C | `IDatumEnsemble<ITemporalDatum>? DatumEnsemble` |

### `IVerticalCrs`

Java `VerticalCRS`, UML `VerticalCRS`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getCoordinateSystem()` | `coordinateSystem` | M | `IVerticalCs CoordinateSystem` |
| `getDatum()` | `datum` | C | `IVerticalDatum? Datum` |
| `getDatumEnsemble()` | `datumEnsemble` | C | `IDatumEnsemble<IVerticalDatum>? DatumEnsemble` |

## Coordinate operations

Java package `org.opengis.referencing.operation`, C# namespace `OpenGis.Referencing.Operation`.

### `IConcatenatedOperation`

Java `ConcatenatedOperation`, UML `ConcatenatedOperation`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getOperations()` | `coordOperation` | M | `IReadOnlyList<ICoordinateOperation> Operations` |
| `getSourceCRS()` | `sourceCRS` | C | `ICoordinateReferenceSystem? SourceCrs` |
| `getTargetCRS()` | `targetCRS` | C | `ICoordinateReferenceSystem? TargetCrs` |
| `getInterpolationCRS()` | `interpolationCRS` | O | `ICoordinateReferenceSystem? InterpolationCrs` |
| `getSourceEpoch()` | `sourceCoordinateEpoch` | C | *omitted, Q2* |
| `getTargetEpoch()` | `targetCoordinateEpoch` | C | *omitted, Q2* |

### `IConversion`

Java `Conversion`, UML `Conversion`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getSourceCRS()` | `sourceCRS` | O | `ICoordinateReferenceSystem? SourceCrs` |
| `getTargetCRS()` | `targetCRS` | O | `ICoordinateReferenceSystem? TargetCrs` |
| `getSourceEpoch()` | `sourceCoordinateEpoch` | F | *omitted, Q2* |
| `getTargetEpoch()` | `targetCoordinateEpoch` | F | *omitted, Q2* |
| `getOperationVersion()` | `operationVersion` | F | `string? OperationVersion` |

### `ICoordinateOperation`

Java `CoordinateOperation`, UML `CoordinateOperation`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getSourceCRS()` | `sourceCRS` | C | `ICoordinateReferenceSystem? SourceCrs` |
| `getTargetCRS()` | `targetCRS` | C | `ICoordinateReferenceSystem? TargetCrs` |
| `getInterpolationCRS()` | `interpolationCRS` | O | `ICoordinateReferenceSystem? InterpolationCrs` |
| `getSourceEpoch()` | `sourceCoordinateEpoch` | C | *omitted, Q2* |
| `getTargetEpoch()` | `targetCoordinateEpoch` | C | *omitted, Q2* |
| `getOperationVersion()` | `operationVersion` | C | `string? OperationVersion` |
| `getCoordinateOperationAccuracy()` | `coordinateOperationAccuracy` | O | `IReadOnlyCollection<IPositionalAccuracy> CoordinateOperationAccuracy` |
| `getMathTransform()` | `CT_CoordinateTransformation.getMathTransform` (OGC 01-009) | M | `IMathTransform MathTransform` |
| `transform()` | `transform` | M | `ICoordinateSet Transform(ICoordinateSet data)` |

### `IFormula`

Java `Formula`, UML `Formula`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getFormula()` | `formula` | C | `IInternationalString? Formula` |
| `getCitation()` | `formulaCitation` | C | `ICitation? Citation` |

### `IOperationMethod`

Java `OperationMethod`, UML `OperationMethod`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getFormula()` | `formulaReference` | M | `IFormula Formula` |
| `getParameters()` | `parameter` | O | `IParameterDescriptorGroup Parameters` |

### `IPassThroughOperation`

Java `PassThroughOperation`, UML `PassThroughOperation`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getOperation()` | `coordOperation` | M | `ICoordinateOperation Operation` |
| `getModifiedCoordinates()` | `modifiedCoordinate` | M | `IReadOnlyList<int> ModifiedCoordinates` |
| `getInterpolationCRS()` | `interpolationCRS` | O | `ICoordinateReferenceSystem? InterpolationCrs` |
| `getSourceEpoch()` | `sourceCoordinateEpoch` | C | *omitted, Q2* |
| `getTargetEpoch()` | `targetCoordinateEpoch` | C | *omitted, Q2* |
| `getDomains()` | `ObjectUsage.domain` | O | `IReadOnlyCollection<IObjectDomain> Domains` |
| `getCoordinateOperationAccuracy()` | `coordinateOperationAccuracy` | O | `IReadOnlyCollection<IPositionalAccuracy> CoordinateOperationAccuracy` |

### `IPointMotionOperation`

Java `PointMotionOperation`, UML `PointMotionOperation`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getSourceCRS()` | `sourceCRS` | M | `ICoordinateReferenceSystem SourceCrs` |
| `getTargetCRS()` | `targetCRS` | M | `ICoordinateReferenceSystem TargetCrs` |
| `getSourceEpoch()` | `sourceCoordinateEpoch` | M | *omitted, Q2* |
| `getTargetEpoch()` | `targetCoordinateEpoch` | M | *omitted, Q2* |
| `getOperationVersion()` | `operationVersion` | M | `string OperationVersion` |

### `ISingleOperation`

Java `SingleOperation`, UML `SingleOperation`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getMethod()` | `method` | M | `IOperationMethod Method` |
| `getParameterValues()` | `parameterValue` | O | `IParameterValueGroup ParameterValues` |

### `ITransformation`

Java `Transformation`, UML `Transformation`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getSourceCRS()` | `sourceCRS` | M | `ICoordinateReferenceSystem SourceCrs` |
| `getTargetCRS()` | `targetCRS` | M | `ICoordinateReferenceSystem TargetCrs` |
| `getSourceEpoch()` | `sourceCoordinateEpoch` | F | *omitted, Q2* |
| `getTargetEpoch()` | `targetCoordinateEpoch` | F | *omitted, Q2* |
| `getOperationVersion()` | `operationVersion` | M | `string OperationVersion` |

## Parameters

Java package `org.opengis.parameter`, C# namespace `OpenGis.Parameter`.

### `IGeneralParameterDescriptor`

Java `GeneralParameterDescriptor`, UML `GeneralOperationParameter`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getName()` | `name` | M | `IIdentifier Name` (inherited from `IIdentifiedObject`) |
| `getDirection()` | `SV_Parameter.direction` (ISO 19115) | M | `ParameterDirection Direction` |
| `getDescription()` | `SV_Parameter.description` (ISO 19115) | O | `IInternationalString? Description` |
| `getMinimumOccurs()` | `OperationParameterGroup.minimumOccurs` | O | `int MinimumOccurs` |
| `getMaximumOccurs()` | `OperationParameterGroup.maximumOccurs` | O | `int MaximumOccurs` |

### `IGeneralParameterValue`

Java `GeneralParameterValue`, UML `GeneralParameterValue`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getDescriptor()` | `parameter` | M | `IGeneralParameterDescriptor Descriptor` |

### `IParameterDescriptor`

Java `ParameterDescriptor`, UML `OperationParameter`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getValueType()` | `DQM_Parameter.valueType` (ISO 19157) | M | `ITypeName ValueType` |
| `getValueClass()` | `GC_ParameterInfo.type` (OGC 01-004) | M | `Type ValueClass` |
| `getMinimumValue()` | `GC_ParameterInfo.minimumValue` (OGC 01-004) | O | `IComparable? MinimumValue` |
| `getMaximumValue()` | `GC_ParameterInfo.maximumValue` (OGC 01-004) | O | `IComparable? MaximumValue` |
| `getDefaultValue()` | `GC_ParameterInfo.defaultValue` (OGC 01-004) | O | `object? DefaultValue` |

### `IParameterDescriptorGroup`

Java `ParameterDescriptorGroup`, UML `OperationParameterGroup`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `descriptors()` | `parameter` | M | `IReadOnlyList<IGeneralParameterDescriptor> Descriptors` |

### `IParameterValue`

Java `ParameterValue`, UML `OperationParameterValue`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getDescriptor()` | `parameter` | M | `IParameterDescriptor Descriptor` |
| `doubleValue()` | `ParameterValue.value` | C | `double DoubleValue()` |
| `intValue()` | `ParameterValue.integerValue` | C | `int IntegerValue()` |
| `booleanValue()` | `ParameterValue.booleanValue` | C | `bool BooleanValue()` |
| `stringValue()` | `ParameterValue.stringValue` | C | `string? StringValue()` |
| `doubleValueList()` | `ParameterValue.valueList` | C | `IReadOnlyList<double>? DoubleValueList()` |
| `intValueList()` | `ParameterValue.integerValueList` | C | `IReadOnlyList<int>? IntegerValueList()` |
| `valueFile()` | `ParameterValue.valueFile` | C | `Uri? ValueFile()` |

### `IParameterValueGroup`

Java `ParameterValueGroup`, UML `ParameterValueGroup`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getDescriptor()` | `group` | M | `IParameterDescriptorGroup Descriptor` |
| `values()` | `parameterValue` | M | `IReadOnlyList<IGeneralParameterValue> Values` |

## Coordinates

Java package `org.opengis.coordinate`, C# namespace `OpenGis.Coordinate`.

### `ICoordinateMetadata`

Java `CoordinateMetadata`, UML `CoordinateMetadata`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getCoordinateReferenceSystem()` | `crs` | M | `ICoordinateReferenceSystem CoordinateReferenceSystem` |
| `getCoordinateEpoch()` | `coordinateEpoch` | C | *omitted, Q2* |

### `ICoordinateSet`

Java `CoordinateSet`, UML `CoordinateSet`

| Java | UML identifier | Obl. | C# |
| --- | --- | :-: | --- |
| `getCoordinateMetadata()` | `coordinateMetadata` | M | `ICoordinateMetadata CoordinateMetadata` |
| `iterator()` | `coordinateTuple` | M | `IEnumerator<IDirectPosition> GetEnumerator()` |
