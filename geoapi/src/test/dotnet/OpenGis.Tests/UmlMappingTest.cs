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
using System.Linq;
using System.Reflection;
using OpenGis.Annotation;
using OpenGis.Coordinate;
using OpenGis.Geometry;
using OpenGis.Metadata.Extent;
using OpenGis.Parameter;
using OpenGis.Referencing;
using OpenGis.Referencing.Crs;
using OpenGis.Referencing.Datum;
using OpenGis.Referencing.Operation;
using Xunit;

namespace OpenGis.Tests;

/// <summary>
/// Verifies the UML identifiers, obligations and stereotypes of the parameter, datum, CRS, operation and geometry types.
/// </summary>
public sealed class UmlMappingTest
{
    /// <summary>
    /// Compares the attributes with the values of the Java <c>@UML</c> annotations. M, O, C and F stand for mandatory,
    /// optional, conditional and forbidden. The specification is shown when different from the one of the type.
    /// Members without <c>[Uml]</c> are not listed.
    /// </summary>
    [Theory]
    [InlineData(typeof(ICoordinateMetadata), "CoordinateMetadata@Iso19111", null, "CoordinateReferenceSystem=crs:M")]
    [InlineData(typeof(ICoordinateSet), "CoordinateSet@Iso19111", null,
        "CoordinateMetadata=coordinateMetadata:M, GetEnumerator=coordinateTuple:M")]
    [InlineData(typeof(IDirectPosition), "DirectPosition@Iso19107", Stereotype.DataType,
        "CoordinateReferenceSystem=coordinateReferenceSystem:M, Dimension=dimension:M, " +
        "GetCoordinates=coordinate:M")]
    [InlineData(typeof(IEnvelope), "GM_Envelope@Iso19107", Stereotype.DataType,
        "LowerCorner=lowerCorner:M, UpperCorner=upperCorner:M")]
    [InlineData(typeof(IGeneralParameterDescriptor), "GeneralOperationParameter@Iso19111", Stereotype.Abstract,
        "Description=SV_Parameter.description:O@Iso19115, Direction=SV_Parameter.direction:M@Iso19115, " +
        "MaximumOccurs=OperationParameterGroup.maximumOccurs:O, " +
        "MinimumOccurs=OperationParameterGroup.minimumOccurs:O")]
    [InlineData(typeof(IGeneralParameterValue), "GeneralParameterValue@Iso19111", Stereotype.Abstract,
        "Descriptor=parameter:M")]
    [InlineData(typeof(IParameterDescriptor), "OperationParameter@Iso19111", null,
        "DefaultValue=GC_ParameterInfo.defaultValue:O@Ogc01004, " +
        "MaximumValue=GC_ParameterInfo.maximumValue:O@Ogc01004, " +
        "MinimumValue=GC_ParameterInfo.minimumValue:O@Ogc01004, " +
        "ValueClass=GC_ParameterInfo.type:M@Ogc01004, ValueType=DQM_Parameter.valueType:M@Iso19157")]
    [InlineData(typeof(IParameterDescriptorGroup), "OperationParameterGroup@Iso19111", null,
        "Descriptors=parameter:M")]
    [InlineData(typeof(IParameterDescriptor<>), "none", null,
        "ValueClass=GC_ParameterInfo.type:M@Ogc01004")]
    [InlineData(typeof(IParameterValue), "OperationParameterValue@Iso19111", Stereotype.Union,
        "BooleanValue=ParameterValue.booleanValue:C, Descriptor=parameter:M, " +
        "DoubleValue=ParameterValue.value:C, DoubleValueList=ParameterValue.valueList:C, " +
        "IntegerValue=ParameterValue.integerValue:C, " +
        "IntegerValueList=ParameterValue.integerValueList:C, StringValue=ParameterValue.stringValue:C, " +
        "ValueFile=ParameterValue.valueFile:C")]
    [InlineData(typeof(IParameterValueGroup), "ParameterValueGroup@Iso19111", null,
        "Descriptor=group:M, Values=parameterValue:M")]
    [InlineData(typeof(IParameterValue<>), "none", null,
        "Descriptor=parameter:M@Iso19111")]
    [InlineData(typeof(InvalidParameterNameException), "GC_InvalidParameterName@Ogc01004", null,
        "")]
    [InlineData(typeof(InvalidParameterValueException), "GC_InvalidParameterValue@Ogc01004", null,
        "")]
    [InlineData(typeof(ParameterDirection), "SV_ParameterDirection@Iso19115", null,
        "In=in:C, InOut=in/out:C, Out=out:C")]
    [InlineData(typeof(IReferenceSystem), "MD_ReferenceSystem@Iso19115", null,
        "ReferenceSystemType=referenceSystemType:O")]
    [InlineData(typeof(IRegisterOperations), "RegisterOperations@Iso19111", null,
        "AreMembersOfSameEnsemble=areMembersOfSameEnsemble:M, " +
        "FindCoordinateOperation=findCoordinateOperation:M, " +
        "FindCoordinateOperations=findCoordinateOperations:M, " +
        "FindCoordinateReferenceSystem=findCoordinateReferenceSystem:M")]
    [InlineData(typeof(ReferenceSystemType), "MD_ReferenceSystemTypeCode@Iso19115", null,
        "CompoundEngineeringParametric=compoundEngineeringParametric:C, " +
        "CompoundEngineeringParametricTemporal=compoundEngineeringParametricTemporal:C, " +
        "CompoundEngineeringTemporal=compoundEngineeringTemporal:C, " +
        "CompoundEngineeringVertical=compoundEngineeringVertical:C, " +
        "CompoundEngineeringVerticalTemporal=compoundEngineeringVerticalTemporal:C, " +
        "CompoundGeographic2DParametric=compoundGeographic2DParametric:C, " +
        "CompoundGeographic2DParametricTemporal=compoundGeographic2DParametricTemporal:C, " +
        "CompoundGeographic2DTemporal=compoundGeographic2DTemporal:C, " +
        "CompoundGeographic2DVertical=compoundGeographic2DVertical:C, " +
        "CompoundGeographic2DVerticalTemporal=compoundGeographic2DVerticalTemporal:C, " +
        "CompoundGeographic3DTemporal=compoundGeographic3DTemporal:C, " +
        "CompoundProjected2DParametric=compoundProjected2DParametric:C, " +
        "CompoundProjected2DParametricTemporal=compoundProjected2DParametricTemporal:C, " +
        "CompoundProjectedTemporal=compoundProjectedTemporal:C, " +
        "CompoundProjectedVertical=compoundProjectedVertical:C, " +
        "CompoundProjectedVerticalTemporal=compoundProjectedVerticalTemporal:C, " +
        "Engineering=engineering:C, EngineeringDesign=engineeringDesign:C, " +
        "EngineeringImage=engineeringImage:C, GeodeticGeocentric=geodeticGeocentric:C, " +
        "GeodeticGeographic2D=geodeticGeographic2D:C, GeodeticGeographic3D=geodeticGeographic3D:C, " +
        "GeographicIdentifier=geographicIdentifier:C, Linear=linear:C, Parametric=parametric:C, " +
        "Projected=projected:C, Temporal=temporal:C, Vertical=vertical:C")]
    [InlineData(typeof(ICompoundCrs), "CompoundCRS@Iso19111", null,
        "SingleComponents=componentReferenceSystem:M")]
    [InlineData(typeof(ICoordinateReferenceSystem), "CRS@Iso19111", Stereotype.Abstract,
        "")]
    [InlineData(typeof(ICrsAuthorityFactory), "CS_CoordinateSystemAuthorityFactory@Ogc01009", null,
        "CreateCompoundCrs=createCompoundCoordinateSystem:M, " +
        "CreateCoordinateReferenceSystem=createHorizontalCoordinateSystem:M, " +
        "CreateGeographicCrs=createGeographicCoordinateSystem:M, " +
        "CreateProjectedCrs=createProjectedCoordinateSystem:M, " +
        "CreateVerticalCrs=createVerticalCoordinateSystem:M")]
    [InlineData(typeof(ICrsFactory), "CS_CoordinateSystemFactory@Ogc01009", null,
        "CreateCompoundCrs=createCompoundCoordinateSystem:M, " +
        "CreateDerivedCrs=createFittedCoordinateSystem:M, " +
        "CreateEngineeringCrs=createLocalCoordinateSystem:M, " +
        "CreateEngineeringCrs=createLocalCoordinateSystem:M, CreateFromWkt=createFromWKT:M, " +
        "CreateFromXml=createFromXML:M, CreateGeographicCrs=createGeographicCoordinateSystem:M, " +
        "CreateProjectedCrs=createProjectedCoordinateSystem:M, " +
        "CreateVerticalCrs=createVerticalCoordinateSystem:M")]
    [InlineData(typeof(IDerivedCrs), "DerivedCRS@Iso19111", null,
        "BaseCrs=baseCRS:M, ConversionFromBase=derivingConversion:M")]
    [InlineData(typeof(IEngineeringCrs), "EngineeringCRS@Iso19111", null,
        "Datum=datum:C, DatumEnsemble=datumEnsemble:C")]
    [InlineData(typeof(IGeodeticCrs), "GeodeticCRS@Iso19111", null,
        "Datum=datum:C, DatumEnsemble=datumEnsemble:C")]
    [InlineData(typeof(IGeographicCrs), "GeographicCRS@Iso19111", null,
        "CoordinateSystem=coordinateSystem:M")]
    [InlineData(typeof(IParametricCrs), "ParametricCRS@Iso19111", null,
        "CoordinateSystem=coordinateSystem:M, Datum=datum:C, DatumEnsemble=datumEnsemble:C")]
    [InlineData(typeof(IProjectedCrs), "ProjectedCRS@Iso19111", null,
        "BaseCrs=baseCRS:M, CoordinateSystem=coordinateSystem:M, Datum=datum:M, " +
        "DatumEnsemble=datumEnsemble:M")]
    [InlineData(typeof(ISingleCrs), "SingleCRS@Iso19111", Stereotype.Abstract,
        "CoordinateSystem=coordinateSystem:M, Datum=datum:C, DatumEnsemble=datumEnsemble:C")]
    [InlineData(typeof(ITemporalCrs), "TemporalCRS@Iso19111", null,
        "CoordinateSystem=coordinateSystem:M, Datum=datum:C, DatumEnsemble=datumEnsemble:C")]
    [InlineData(typeof(IVerticalCrs), "VerticalCRS@Iso19111", null,
        "CoordinateSystem=coordinateSystem:M, Datum=datum:C, DatumEnsemble=datumEnsemble:C")]
    [InlineData(typeof(IDatum), "Datum@Iso19111", Stereotype.Abstract,
        "AnchorDefinition=anchorDefinition:O, ConventionalRS=conventionalRS:O")]
    [InlineData(typeof(IDatumAuthorityFactory), "CS_CoordinateSystemAuthorityFactory@Ogc01009", null,
        "CreateEllipsoid=createEllipsoid:M, CreateGeodeticDatum=createHorizontalDatum:M, " +
        "CreatePrimeMeridian=createPrimeMeridian:M, CreateVerticalDatum=createVerticalDatum:M")]
    [InlineData(typeof(IDatumEnsemble<>), "DatumEnsemble@Iso19111", null,
        "EnsembleAccuracy=ensembleAccuracy:M, Members=datum:M")]
    [InlineData(typeof(IDatumFactory), "CS_CoordinateSystemFactory@Ogc01009", null,
        "CreateEllipsoid=createEllipsoid:M, CreateEngineeringDatum=createLocalDatum:M, " +
        "CreateFlattenedSphere=createFlattenedSphere:M, CreateGeodeticDatum=createHorizontalDatum:M, " +
        "CreatePrimeMeridian=createPrimeMeridian:M, CreateVerticalDatum=createVerticalDatum:M")]
    [InlineData(typeof(IDynamicReferenceFrame), "none", Stereotype.Abstract,
        "")]
    [InlineData(typeof(IEllipsoid), "Ellipsoid@Iso19111", null,
        "AxisUnit=getAxisUnit:M@Ogc01009, " +
        "InverseFlattening=secondDefiningParameter.inverseFlattening:C, " +
        "IsIvfDefinitive=CS_Ellipsoid.isIvfDefinitive:M@Ogc01009, " +
        "IsSphere=secondDefiningParameter.isSphere:C, SemiMajorAxis=semiMajorAxis:M, " +
        "SemiMedianAxis=semiMedianAxis:O, SemiMinorAxis=secondDefiningParameter.semiMinorAxis:C")]
    [InlineData(typeof(IEngineeringDatum), "EngineeringDatum@Iso19111", null,
        "")]
    [InlineData(typeof(IGeodeticDatum), "GeodeticReferenceFram@Iso19111", null,
        "Ellipsoid=ellipsoid:C, PrimeMeridian=primeMeridian:M")]
    [InlineData(typeof(IParametricDatum), "ParametricDatum@Iso19111", null,
        "DatumDefiningParameter=datumDefiningParameter:O")]
    [InlineData(typeof(IPrimeMeridian), "PrimeMeridian@Iso19111", null,
        "AngularUnit=getAngularUnit:M@Ogc01009, GreenwichLongitude=greenwichLongitude:M")]
    [InlineData(typeof(ITemporalDatum), "TemporalDatum@Iso19111", null,
        "")]
    [InlineData(typeof(IVerticalDatum), "VerticalReferenceFrame@Iso19111", null,
        "RealizationMethod=realizationMethod:O")]
    [InlineData(typeof(RealizationMethod), "RealizationMethod@Iso19111", null,
        "Geoid=geoid:C, Levelling=levelling:C, Tidal=tidal:C")]
    [InlineData(typeof(IConcatenatedOperation), "ConcatenatedOperation@Iso19111", null,
        "InterpolationCrs=interpolationCRS:O, Operations=coordOperation:M, SourceCrs=sourceCRS:C, " +
        "TargetCrs=targetCRS:C")]
    [InlineData(typeof(IConversion), "Conversion@Iso19111", null,
        "OperationVersion=operationVersion:F, SourceCrs=sourceCRS:O, TargetCrs=targetCRS:O")]
    [InlineData(typeof(ICoordinateOperation), "CoordinateOperation@Iso19111", Stereotype.Abstract,
        "CoordinateOperationAccuracy=coordinateOperationAccuracy:O, " +
        "InterpolationCrs=interpolationCRS:O, " +
        "MathTransform=CT_CoordinateTransformation.getMathTransform:M@Ogc01009, " +
        "OperationVersion=operationVersion:C, SourceCrs=sourceCRS:C, TargetCrs=targetCRS:C, Transform=transform:M")]
    [InlineData(typeof(ICoordinateOperationAuthorityFactory), "CT_CoordinateTransformationAuthorityFactory@Ogc01009", null,
        "CreateCoordinateOperation=createFromTransformationCode:M, " +
        "CreateFromCoordinateReferenceSystemCodes=createFromCoordinateSystemCodes:M")]
    [InlineData(typeof(ICoordinateOperationFactory), "CT_CoordinateTransformationFactory@Ogc01009", null,
        "")]
    [InlineData(typeof(IFormula), "Formula@Iso19111", Stereotype.Union,
        "Citation=formulaCitation:C, Formula=formula:C")]
    [InlineData(typeof(IMathTransform), "CT_MathTransform@Ogc01009", null,
        "Derivative=derivative:M, Inverse=inverse:M, IsIdentity=isIdentity:M, " +
        "SourceDimensions=getDimSource:M, TargetDimensions=getDimTarget:M, ToWkt=getWKT:M, " +
        "Transform=transform:M, Transform=transformList:M")]
    [InlineData(typeof(IMathTransformBuilder), "none", null,
        "Create=MathTransformFactory.createParameterizedTransform:M@Ogc01009")]
    [InlineData(typeof(IMathTransformFactory), "CT_MathTransformFactory@Ogc01009", null,
        "CreateAffineTransform=createAffineTransform:M, " +
        "CreateConcatenatedTransform=createConcatenatedTransform:M, CreateFromWkt=createFromWKT:M, " +
        "CreatePassThroughTransform=createPassThroughTransform:M")]
    [InlineData(typeof(IMatrix), "PT_Matrix@Ogc01009", null,
        "ColumnCount=num_col:M, GetElement=elt:M, RowCount=num_row:M")]
    [InlineData(typeof(IOperationMethod), "OperationMethod@Iso19111", null,
        "Formula=formulaReference:M, Parameters=parameter:O")]
    [InlineData(typeof(IPassThroughOperation), "PassThroughOperation@Iso19111", null,
        "CoordinateOperationAccuracy=coordinateOperationAccuracy:O, Domains=ObjectUsage.domain:O, " +
        "InterpolationCrs=interpolationCRS:O, ModifiedCoordinates=modifiedCoordinate:M, " +
        "Operation=coordOperation:M")]
    [InlineData(typeof(IPointMotionOperation), "PointMotionOperation@Iso19111", null,
        "OperationVersion=operationVersion:M, SourceCrs=sourceCRS:M, TargetCrs=targetCRS:M")]
    [InlineData(typeof(ISingleOperation), "SingleOperation@Iso19111", Stereotype.Abstract,
        "Method=method:M, ParameterValues=parameterValue:O")]
    [InlineData(typeof(ITransformation), "Transformation@Iso19111", null,
        "OperationVersion=operationVersion:M, SourceCrs=sourceCRS:M, TargetCrs=targetCRS:M")]
    [InlineData(typeof(IVerticalExtent), "EX_VerticalExtent@Iso19115", null,
        "MaximumValue=maximumValue:M, MinimumValue=minimumValue:M, VerticalCrs=verticalCRS:C")]
    public void MatchesJava(Type type, string identifier, Stereotype? stereotype, string members)
    {
        UmlAttribute? uml = type.GetCustomAttribute<UmlAttribute>();
        Assert.Equal(identifier, uml is null ? "none" : $"{uml.Identifier}@{uml.Specification}");
        Assert.Equal(stereotype, type.GetCustomAttribute<ClassifierAttribute>()?.Value);

        // Non-public members are the explicit default implementations.
        const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        IEnumerable<string> actual =
            from member in type.GetMembers(Declared)
            let attribute = member.GetCustomAttribute<UmlAttribute>()
            where attribute is not null
            let suffix = attribute.Specification == uml?.Specification ? "" : "@" + attribute.Specification
            select $"{member.Name.Split('.')[^1]}={attribute.Identifier}:{attribute.Obligation.ToString()[0]}{suffix}";
        Assert.Equal(members, string.Join(", ", actual.Order(StringComparer.Ordinal)));
    }
}
