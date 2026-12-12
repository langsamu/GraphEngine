// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class BinaryTests : TestBase
{
    public static IEnumerable<object[]> Data
    {
        get
        {
            yield return [ExpressionType.Add];
            yield return [ExpressionType.AddAssign];
            yield return [ExpressionType.AddAssignChecked];
            yield return [ExpressionType.AddChecked];
            yield return [ExpressionType.And];
            yield return [ExpressionType.AndAlso, typeof(bool)];
            yield return [ExpressionType.AndAssign];
            yield return [ExpressionType.ArrayIndex, typeof(int[]), typeof(int)];
            yield return [ExpressionType.Assign];
            yield return [ExpressionType.Coalesce, typeof(object)];
            yield return [ExpressionType.Divide];
            yield return [ExpressionType.DivideAssign];
            yield return [ExpressionType.Equal];
            yield return [ExpressionType.ExclusiveOr];
            yield return [ExpressionType.ExclusiveOrAssign];
            yield return [ExpressionType.GreaterThan];
            yield return [ExpressionType.GreaterThanOrEqual];
            yield return [ExpressionType.LeftShift];
            yield return [ExpressionType.LeftShiftAssign];
            yield return [ExpressionType.LessThan];
            yield return [ExpressionType.LessThanOrEqual];
            yield return [ExpressionType.Modulo];
            yield return [ExpressionType.ModuloAssign];
            yield return [ExpressionType.Multiply];
            yield return [ExpressionType.MultiplyAssign];
            yield return [ExpressionType.MultiplyAssignChecked];
            yield return [ExpressionType.MultiplyChecked];
            yield return [ExpressionType.NotEqual];
            yield return [ExpressionType.Or];
            yield return [ExpressionType.OrAssign];
            yield return [ExpressionType.OrElse, typeof(bool)];
            yield return [ExpressionType.Power, typeof(double)];
            yield return [ExpressionType.PowerAssign, typeof(double)];
            yield return [ExpressionType.RightShift];
            yield return [ExpressionType.RightShiftAssign];
            yield return [ExpressionType.Subtract];
            yield return [ExpressionType.SubtractAssign];
            yield return [ExpressionType.SubtractAssignChecked];
            yield return [ExpressionType.SubtractChecked];
        }
    }

    [TestMethod]
    [DynamicData(nameof(Data))]
    public void Regular(ExpressionType binaryType, Type? leftType = null, Type? rightType = null)
    {
        leftType ??= typeof(int);
        rightType ??= leftType;

        var expected = Expression.MakeBinary(
            binaryType,
            Expression.Parameter(
                leftType),
            Expression.Parameter(
                rightType));

        var actual = $"""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :binaryExpressionType xt:{binaryType} ;
                :binaryLeft [
                    :parameterType [
                        :typeName "{leftType}" ;
                    ]
                ] ;
                :binaryRight [
                    :parameterType [
                        :typeName "{rightType}" ;
                    ] ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void ReferenceEquals()
    {
        var expected =
            Expression.ReferenceEqual(
                Expression.Parameter(
                    typeof(object)),
                Expression.Parameter(
                    typeof(object)));

        var actual = $"""
            @prefix : <http://example.com/> .

            :s
                a :ReferenceEqual ;
                :binaryLeft [
                    :parameterType [
                        :typeName "System.Object" ;
                    ]
                ] ;
                :binaryRight [
                    :parameterType [
                        :typeName "System.Object" ;
                    ] ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void ReferenceNotEquals()
    {
        var expected =
            Expression.ReferenceNotEqual(
                Expression.Parameter(
                    typeof(object)),
                Expression.Parameter(
                    typeof(object)));

        var actual = $"""
            @prefix : <http://example.com/> .

            :s
                a :ReferenceNotEqual ;
                :binaryLeft [
                    :parameterType [
                        :typeName "System.Object" ;
                    ]
                ] ;
                :binaryRight [
                    :parameterType [
                        :typeName "System.Object" ;
                    ] ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Method()
    {
        var zero =
            Expression.Default(
                typeof(long));

        var expected =
            Expression.Add(
                zero,
                zero,
                typeof(SampleClass).GetMethod(nameof(SampleClass.Equal)));

        var actual = $"""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :binaryExpressionType xt:Add ;
                :binaryLeft _:zero ;
                :binaryRight _:zero ;
                :binaryMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "Equal" ;
                ] ;
            .

            _:zero
                :defaultType [
                    :typeName "System.Int64" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Conversion()
    {
        var @object = typeof(object);
        var @null =
            Expression.Default(
                @object);

        var expected =
            Expression.Coalesce(
                @null,
                @null,
                Expression.Lambda(
                    @null,
                    Expression.Parameter(
                        @object)));

        var actual = $"""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :binaryExpressionType xt:Coalesce ;
                :binaryLeft _:null ;
                :binaryRight _:null ;
                :binaryConversion [
                    :lambdaBody _:null ;
                    :lambdaParameters (
                        [
                            :parameterType _:object ;
                        ]
                    ) ;
                ] ;
            .

            _:object :typeName "System.Object" .
            _:null :defaultType _:object .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void LiftToNull()
    {
        var zero =
            Expression.Default(
                typeof(int?));

        var expected =
            Expression.LessThan(
                zero,
                zero,
                true,
                null);

        var actual = $"""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :binaryExpressionType xt:LessThan ;
                :binaryLeft _:zero ;
                :binaryRight _:zero ;
                :binaryLiftToNull true ;
            .

            _:zero
                :defaultType [
                    :typeName "System.Nullable`1[System.Int32]" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
