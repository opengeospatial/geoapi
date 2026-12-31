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
using System.Globalization;
using System.Linq;
using OpenGis.Referencing;
using OpenGis.Referencing.Crs;
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Datum;
using OpenGis.Referencing.Operation;
using OpenGis.Util;
using Xunit;

namespace OpenGis.Tests.Referencing;

/// <summary>
/// Tests the default members of <see cref="IRegisterOperations"/>.
/// </summary>
public sealed class RegisterOperationsTest
{
    private sealed class Crs() : Named("Test"), ICoordinateReferenceSystem
    {
        public ICoordinateSystem CoordinateSystem => throw new NotSupportedException();
    }

    private sealed class CrsFactory : EmptyFactory, ICrsAuthorityFactory
    {
        public ICoordinateReferenceSystem CreateCoordinateReferenceSystem(string code) => new Crs();
        public IInternationalString? GetDescriptionText(Type type, string code) => new Text("CRS " + code);
    }

    private sealed class DatumFactory : EmptyFactory, IDatumAuthorityFactory
    {
        public override IReadOnlySet<string> GetAuthorityCodes(Type type) => new HashSet<string> { "datum" };
    }

    private abstract class Register : IRegisterOperations
    {
        public IReadOnlySet<ICoordinateOperation> FindCoordinateOperations(
            ICoordinateReferenceSystem source, ICoordinateReferenceSystem target) => new HashSet<ICoordinateOperation>();
        public bool AreMembersOfSameEnsemble(ICoordinateReferenceSystem source, ICoordinateReferenceSystem target) => false;
    }

    private sealed class EmptyRegister : Register;

    private sealed class FullRegister : Register, IRegisterOperations
    {
        private readonly object[] factories = [new CrsFactory(), new DatumFactory()];
        public T? GetFactory<T>() where T : class, IFactory => factories.OfType<T>().FirstOrDefault();
    }

    [Fact]
    public void DelegatesToFactories()
    {
        IRegisterOperations register = new FullRegister();
        Assert.Equal("Acme", register.Vendor.Title.ToString(CultureInfo.InvariantCulture));
        Assert.Equal("Acme", register.Authority.Title.ToString(CultureInfo.InvariantCulture));
        Assert.IsType<Crs>(register.FindCoordinateReferenceSystem("4326"));
        Assert.Equal("CRS 4326",
            register.GetDescriptionText(typeof(IVerticalCrs), "4326")?.ToString(CultureInfo.InvariantCulture));
        Assert.Equal(["IVerticalCrs"], register.GetAuthorityCodes(typeof(IVerticalCrs)));
        foreach (Type type in new[]
            { typeof(IVerticalDatum), typeof(IDatumEnsemble<IGeodeticDatum>), typeof(IEllipsoid), typeof(IPrimeMeridian) })
        {
            Assert.Equal(["datum"], register.GetAuthorityCodes(type));
        }
        Assert.Empty(register.GetAuthorityCodes(typeof(ICartesianCs)));
        Assert.Empty(register.GetAuthorityCodes(typeof(IOperationMethod)));
        Assert.Throws<UnimplementedServiceException>(() => register.FindCoordinateOperation("1234"));
    }

    [Fact]
    public void WorksWithoutFactories()
    {
        IRegisterOperations register = new EmptyRegister();
        Assert.Null(register.Vendor);
        Assert.Null(register.Authority);
        Assert.Null(register.GetDescriptionText(typeof(IVerticalCrs), "4326"));
        var e = Assert.Throws<UnimplementedServiceException>(() => register.FindCoordinateReferenceSystem("4326"));
        Assert.Contains(nameof(EmptyRegister), e.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AmbiguousOrUnknownTypesAreRejected()
    {
        IRegisterOperations register = new FullRegister();
        Assert.Throws<ArgumentException>(() => register.GetAuthorityCodes(typeof(IIdentifiedObject)));
        Assert.Throws<ArgumentException>(() => register.GetAuthorityCodes(typeof(string)));
        Assert.Throws<ArgumentException>(() => register.GetAuthorityCodes(typeof(BothCrsAndDatum)));
        Assert.Throws<ArgumentNullException>(() => register.GetAuthorityCodes(null!));
    }

    private abstract class BothCrsAndDatum() : Named("Both"), ICoordinateReferenceSystem, IDatum
    {
        public abstract ICoordinateSystem CoordinateSystem { get; }
    }

    [Fact]
    public void DefaultFactoryIsNullOrIllegal()
    {
        IRegisterOperations register = new EmptyRegister();
        Assert.Null(register.GetFactory<ICrsAuthorityFactory>());
        Assert.Null(register.GetFactory<ICsFactory>());
        Assert.Null(register.GetFactory<IMathTransformFactory>());
        Assert.Throws<ArgumentException>(register.GetFactory<IFactory>);
        Assert.Throws<ArgumentException>(register.GetFactory<IAuthorityFactory>);
        Assert.Throws<ArgumentException>(register.GetFactory<IObjectFactory>);
        Assert.Throws<ArgumentException>(register.GetFactory<IRegisterOperations>);
        Assert.Throws<ArgumentException>(register.GetFactory<INameFactory>);
        Assert.Throws<ArgumentException>(register.GetFactory<CrsFactory>);
    }
}
