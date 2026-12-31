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
using OpenGis.Coordinate;
using OpenGis.Geometry;
using OpenGis.Metadata.Quality;
using OpenGis.Parameter;
using OpenGis.Referencing;
using OpenGis.Referencing.Crs;
using OpenGis.Referencing.Cs;
using OpenGis.Referencing.Operation;
using Xunit;

namespace OpenGis.Tests.Referencing;

/// <summary>
/// Tests the default members of the coordinate operation and math transform interfaces.
/// </summary>
public sealed class OperationTest
{
    private sealed class Crs(string name) : Named(name), ICoordinateReferenceSystem
    {
        public ICoordinateSystem CoordinateSystem => throw new NotSupportedException();
    }

    private sealed class Domain : IObjectDomain
    {
        public OpenGis.Util.IInternationalString Scope => null!;
        public OpenGis.Metadata.Extent.IExtent DomainOfValidity => null!;
    }

    private sealed class Accuracy : IPositionalAccuracy
    {
        public IReadOnlyCollection<IResult> Results => [];
    }

    private abstract class Operation() : Named("Operation")
    {
        public IOperationMethod Method { get; } = null!;
        public IParameterValueGroup ParameterValues { get; } = null!;
        public IMathTransform MathTransform { get; } = null!;
        public virtual ICoordinateSet Transform(ICoordinateSet data) => throw new NotSupportedException();
    }

    private sealed class Conversion(Crs? source = null, Crs? target = null) : Operation, IConversion
    {
        public ICoordinateReferenceSystem? SourceCrs => source;
        public ICoordinateReferenceSystem? TargetCrs => target;
    }

    private sealed class Transformation(Crs source, Crs target) : Operation, ITransformation
    {
        public ICoordinateReferenceSystem SourceCrs => source;
        public ICoordinateReferenceSystem TargetCrs => target;
        public string OperationVersion => "v1";
        public ICoordinateReferenceSystem? InterpolationCrs { get; init; }
        public IReadOnlyCollection<IPositionalAccuracy> CoordinateOperationAccuracy { get; } = [new Accuracy()];
        public IReadOnlyCollection<IObjectDomain> Domains { get; } = [new Domain()];
    }

    private sealed class PointMotion(Crs crs) : Operation, IPointMotionOperation
    {
        public ICoordinateReferenceSystem SourceCrs => crs;
        public string OperationVersion => "v2";
    }

    private sealed class Concatenated(params ICoordinateOperation[] steps) : Operation, IConcatenatedOperation
    {
        public IReadOnlyList<ICoordinateOperation> Operations => steps;
    }

    private sealed class PassThrough(ICoordinateOperation operation) : Operation, IPassThroughOperation
    {
        public ICoordinateReferenceSystem? SourceCrs => null;
        public ICoordinateReferenceSystem? TargetCrs => null;
        ICoordinateOperation IPassThroughOperation.Operation => operation;
        public IReadOnlyList<int> ModifiedCoordinates => [2];
    }

    private sealed class Matrix(int rows, int columns, params double[] elements) : IMatrix
    {
        public int RowCount => rows;
        public int ColumnCount => columns;
        public double GetElement(int row, int column) => elements[(row * columns) + column];
        public IMatrix Clone() => new Matrix(rows, columns, [.. elements]);
    }

    private abstract class Scale(double factor)
    {
        protected double Factor => factor;
        public bool IsIdentity => factor == 1;
        public IDirectPosition Transform(IDirectPosition source, IDirectPosition? target) => throw new NotSupportedException();
        public IMatrix Derivative(IDirectPosition? point) => throw new NotSupportedException();
        public void Transform(ReadOnlySpan<double> source, Span<double> target)
        {
            for (int i = 0; i < source.Length; i++)
            {
                target[i] = source[i] * factor;
            }
        }
    }

    private sealed class Scale1D(double factor) : Scale(factor), IMathTransform1D
    {
        public double Transform(double value) => value * Factor;
        public double Derivative(double value) => Factor;
    }

    private sealed class Scale2D(double factor) : Scale(factor), IMathTransform2D
    {
        public (double X, double Y) Transform(double x, double y) => (x * Factor, y * Factor);
        public IMatrix Derivative(double x, double y) => new Matrix(2, 2, Factor, 0, 0, Factor);
    }

    private static readonly Crs A = new("A"), B = new("B"), C = new("C");

    [Fact]
    public void OptionalMembersAreNullOrEmptyByDefault()
    {
        ICoordinateOperation operation = new Conversion();
        Assert.Null(operation.SourceCrs);
        Assert.Null(operation.TargetCrs);
        Assert.Null(operation.InterpolationCrs);
        Assert.Null(operation.OperationVersion);
        Assert.Empty(operation.CoordinateOperationAccuracy);
    }

    [Fact]
    public void SpecializedMembersAreVisibleFromParents()
    {
        ICoordinateOperation operation = new Transformation(A, B);
        Assert.Same(A, operation.SourceCrs);
        Assert.Same(B, operation.TargetCrs);
        Assert.Equal("v1", operation.OperationVersion);

        // The target CRS of a point motion operation is the source CRS.
        operation = new PointMotion(C);
        Assert.Same(C, operation.SourceCrs);
        Assert.Same(C, operation.TargetCrs);
        Assert.Equal("v2", operation.OperationVersion);
    }

    [Fact]
    public void ConcatenatedOperationDefaults()
    {
        var grid = new Crs("Grid");
        ICoordinateOperation operation = new Concatenated(
            new Conversion(A, B), new Transformation(B, C) { InterpolationCrs = grid }, new PointMotion(C));
        Assert.Same(A, operation.SourceCrs);
        Assert.Same(C, operation.TargetCrs);
        Assert.Same(grid, operation.InterpolationCrs);
        Assert.Null(((ICoordinateOperation)new Concatenated(new Conversion(A, B))).InterpolationCrs);
    }

    [Fact]
    public void PassThroughOperationDefaults()
    {
        var step = new Transformation(A, B) { InterpolationCrs = C };
        ICoordinateOperation operation = new PassThrough(step);
        Assert.Same(C, operation.InterpolationCrs);
        Assert.Same(step.CoordinateOperationAccuracy, operation.CoordinateOperationAccuracy);
        Assert.Same(step.Domains, operation.Domains);
    }

    [Fact]
    public void MatrixDefaults()
    {
        IMatrix matrix = new Matrix(2, 2, 1, 0, 0, 1);
        Assert.True(matrix.IsIdentity);
        Assert.Throws<NotSupportedException>(() => matrix.SetElement(0, 0, 1));
        Assert.False(((IMatrix)new Matrix(2, 2, 1, 0, 0.5, 1)).IsIdentity);
        Assert.False(((IMatrix)new Matrix(2, 2, 1, 0, 0, double.NaN)).IsIdentity);
        Assert.False(((IMatrix)new Matrix(1, 2, 1, 0)).IsIdentity);
    }

    [Fact]
    public void MathTransformDefaults()
    {
        foreach ((IMathTransform transform, IMathTransform identity, int dimension) in
            new (IMathTransform, IMathTransform, int)[]
            {
                (new Scale1D(2), new Scale1D(1), 1),
                (new Scale2D(2), new Scale2D(1), 2),
            })
        {
            Assert.Equal(dimension, transform.SourceDimensions);
            Assert.Equal(dimension, transform.TargetDimensions);
            Assert.Same(identity, identity.Inverse());
            Assert.Throws<NoninvertibleTransformException>(transform.Inverse);
            Assert.Throws<NotSupportedException>(transform.ToWkt);

            // Source and target can be the same memory.
            double[] coordinates = [1, 2, 3, 4];
            transform.Transform(coordinates, coordinates);
            Assert.Equal([2, 4, 6, 8], coordinates);
        }
        IMathTransform1D specialized = new Scale1D(1);
        Assert.Same(specialized, specialized.Inverse());
        Assert.Equal((2, 4), new Scale2D(2).Transform(1, 2));
    }

    /// <summary>Keys must have the same values as in Java.</summary>
    [Fact]
    public void PropertyKeys() => Assert.Equal(
        ["operationVersion", "coordinateOperationAccuracy", "formula"],
        new[]
        {
            ICoordinateOperation.OperationVersionKey, ICoordinateOperation.CoordinateOperationAccuracyKey,
            IOperationMethod.FormulaKey,
        });

    [Fact]
    public void Exceptions()
    {
        IMathTransform transform = new Scale1D(2);
        TransformException e = new NoninvertibleTransformException("m") { LastCompletedTransform = transform };
        Assert.Same(transform, e.LastCompletedTransform);
        Assert.Null(new TransformException().LastCompletedTransform);
        Assert.IsAssignableFrom<OpenGis.Util.FactoryException>(new OperationNotFoundException("m"));
    }
}
