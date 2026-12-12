// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class UnaryTests : TestBase
{
    public static IEnumerable<object[]> UnTypedData
    {
        get
        {
            yield return new object[] { ExpressionType.ArrayLength, typeof(object[]) };
            yield return new object[] { ExpressionType.Decrement };
            yield return new object[] { ExpressionType.Increment };
            yield return new object[] { ExpressionType.IsFalse, typeof(bool) };
            yield return new object[] { ExpressionType.IsTrue, typeof(bool) };
            yield return new object[] { ExpressionType.Negate };
            yield return new object[] { ExpressionType.NegateChecked };
            yield return new object[] { ExpressionType.Not };
            yield return new object[] { ExpressionType.OnesComplement };
            yield return new object[] { ExpressionType.PostDecrementAssign };
            yield return new object[] { ExpressionType.PostIncrementAssign };
            yield return new object[] { ExpressionType.PreDecrementAssign };
            yield return new object[] { ExpressionType.PreIncrementAssign };
            yield return new object[] { ExpressionType.UnaryPlus };
        }
    }

    public static IEnumerable<object[]> TypedData
    {
        get
        {
            yield return new object[] { ExpressionType.Convert };
            yield return new object[] { ExpressionType.ConvertChecked };
            yield return new object[] { ExpressionType.TypeAs };
            yield return new object[] { ExpressionType.Unbox, typeof(int) };
        }
    }

    [TestMethod]
    [DynamicData(nameof(UnTypedData))]
    public void UnTyped(ExpressionType expression, Type? operandType = null)
    {
        operandType ??= typeof(int);

        var expected = Expression.MakeUnary(expression, Expression.Parameter(operandType), null!);

        var actual = $"""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :unaryExpressionType xt:{expression} ;
                :unaryOperand [
                    :parameterType [
                        :typeName "{operandType}" ;
                    ] ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    [DynamicData(nameof(TypedData))]
    public void Typed(ExpressionType expression, Type? type = null)
    {
        var operandType = typeof(object);
        type ??= operandType;

        var expected = Expression.MakeUnary(expression, Expression.Parameter(operandType), type);

        var actual = $"""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :unaryExpressionType xt:{expression} ;
                :unaryOperand [
                    :parameterType [
                        :typeName "{operandType}" ;
                    ] ;
                ] ;
                :unaryType [
                    :typeName "{type}" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Quote()
    {
        var expected = Expression.MakeUnary(ExpressionType.Quote, Expression.Lambda(Expression.Constant(0L)), null!);

        var actual = $"""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :unaryExpressionType xt:Quote ;
                :unaryOperand [
                    :lambdaBody [
                        :constantValue 0 ;
                    ] ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Method()
    {
        var expected =
            Expression.Negate(
                Expression.Default(
                    typeof(bool)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.StaticFunctionWithArgument)));

        var actual = $"""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :unaryExpressionType xt:Negate ;
                :unaryOperand [
                    :defaultType [
                        :typeName "System.Boolean" ;
                    ] ;
                ] ;
                :unaryMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "StaticFunctionWithArgument" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
