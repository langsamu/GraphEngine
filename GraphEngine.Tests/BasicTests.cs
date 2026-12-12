// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class BasicTests
{
    [TestMethod]
    public void POC()
    {
        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :blockExpressions (
                    [
                        :binaryExpressionType xt:Subtract ;
                        :binaryLeft [
                            :binaryExpressionType xt:Add ;
                            :binaryLeft [
                                :constantValue 1;
                            ] ;
                            :binaryRight [
                                :constantValue 2;
                            ] ;
                        ] ;
                        :binaryRight [
                            :constantValue 3;
                        ] ;
                    ]
                ) ;
            .
            """);

        var s = g.GetUriNode(":s").In(g);

        var result = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(result.GetDebugView());
    }

    [TestMethod]
    public void Lambda()
    {
        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :lambdaBody [
                    :binaryExpressionType xt:Add ;
                    :binaryLeft [
                        :constantValue 1;
                    ] ;
                    :binaryRight [
                        :constantValue 2;
                    ] ;
                ]
            .
            """);

        var s = g.GetUriNode(":s").In(g);
        var result = (LambdaExpression)ExpressionNode.Choose(s)!.LinqExpression;

        var a = result.Compile().DynamicInvoke();

        Console.WriteLine(a);
    }

    [TestMethod]
    public void NewWithArguments()
    {
        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :newType [
                    :typeName "System.Text.StringBuilder" ;
                ] ;
                :newArguments (
                    [
                        :constantValue "1"^^xsd:int;
                    ]
                ) ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var result = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(result.GetDebugView());
    }

    [TestMethod]
    public void NewWithoutArguments()
    {
        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :newType [
                    :typeName "System.Text.StringBuilder" ;
                ] ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var result = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(result.GetDebugView());
    }

    [TestMethod]
    public void Assign()
    {
        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :binaryExpressionType xt:Assign ;
                :binaryLeft [
                    :parameterType [
                        :typeName "System.Int64" ;
                    ] ;
                ] ;
                :binaryRight [
                    :constantValue 0;
                ] ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var result = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(result.GetDebugView());
    }

    [TestMethod]
    public void Factorial()
    {
        var value = Expression.Parameter(typeof(int));
        var result = Expression.Parameter(typeof(int));
        var label = Expression.Label(typeof(int));
        var expected = Expression.Block(
            [result],
            Expression.Assign(
                result,
                Expression.Constant(1)),
            Expression.Loop(
                Expression.Condition(
                    Expression.GreaterThan(
                        value,
                        Expression.Constant(1)),
                    Expression.MultiplyAssign(
                        result,
                        Expression.PostDecrementAssign(
                            value)),
                    Expression.Break(
                        label,
                        result),
                    typeof(void)),
                label));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            _:constantValue
                :parameterType [
                    :typeName "System.Int32" ;
                ] ;
            .

            _:result
                :parameterType [
                    :typeName "System.Int32" ;
                ] ;
            .

            _:label
                :targetType [
                    :typeName "System.Int32" ;
                ] ;
            .

            _:one
                :constantValue "1"^^xsd:int ;
            .

            :s
                :blockVariables (
                    _:result
                ) ;
                :blockExpressions (
                    [
                        :binaryExpressionType xt:Assign ;
                        :binaryLeft _:result ;
                        :binaryRight _:one ;
                    ]
                    [
                        :loopBody [
                            :conditionTest [
                                :binaryExpressionType xt:GreaterThan ;
                                :binaryLeft _:constantValue ;
                                :binaryRight _:one ;
                            ] ;
                            :conditionIfTrue [
                                :binaryExpressionType xt:MultiplyAssign ;
                                :binaryLeft _:result ;
                                :binaryRight [
                                    :unaryExpressionType xt:PostDecrementAssign ;
                                    :unaryOperand _:constantValue ;
                                ] ;
                            ] ;
                            :conditionIfFalse [
                                a :Break ;
                                :gotoTarget _:label ;
                                :gotoValue _:result ;
                            ] ;
                            :conditionType [
                                :typeName "System.Void" ;
                            ] ;
                        ] ;
                        :loopBreak _:label ;
                    ]
                ) ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void Default()
    {
        var expected = Expression.Default(typeof(byte));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :defaultType [
                    :typeName "System.Byte" ;
                ] ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void NewArrayBounds()
    {
        var expected =
            Expression.NewArrayBounds(
                typeof(long),
                Expression.Constant(0L));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                a :NewArrayBounds ;
                :newArrayType [
                    :typeName "System.Int64" ;
                ] ;
                :newArrayExpressions (
                    [
                        :constantValue 0 ;
                    ]
                ) ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void NewArrayInit()
    {
        var expected = Expression.NewArrayInit(typeof(long), Expression.Constant(0L));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                a :NewArrayInit ;
                :newArrayType [
                    :typeName "System.Int64" ;
                ] ;
                :newArrayExpressions (
                    [
                        :constantValue 0 ;
                    ]
                ) ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void TryFault()
    {
        var expected = Expression.TryFault(
            Expression.Constant(0L),
            Expression.Constant(0L));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :tryBody _:zero ;
                :tryFault _:zero ;
            .
            _:zero
                :constantValue 0 ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void TryFinally()
    {
        var expected = Expression.TryFinally(
            Expression.Constant(0L),
            Expression.Constant(0L));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :tryBody _:zero ;
                :tryFinally _:zero ;
            .
            _:zero
                :constantValue 0 ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void TryCatchTypeBody()
    {
        var expected = Expression.TryCatch(
            Expression.Constant(0L),
            Expression.Catch(
                typeof(Exception),
                Expression.Constant(0L)));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :tryBody _:zero ;
                :tryHandlers (
                    [
                        :catchType [
                            :typeName "System.Exception" ;
                        ] ;
                        :catchBody _:zero ;
                    ]
                ) ;
            .
            _:zero
                :constantValue 0 ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void TryCatchVariableBody()
    {
        var expected = Expression.TryCatch(
            Expression.Constant(0L),
            Expression.Catch(
                Expression.Parameter(
                    typeof(Exception)),
                Expression.Constant(0L)));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :tryBody _:zero ;
                :tryHandlers (
                    [
                        :catchVariable [
                            :parameterType [
                                :typeName "System.Exception" ;
                            ] ;
                        ] ;
                        :catchBody _:zero ;
                    ]
                ) ;
            .
            _:zero
                :constantValue 0 ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void TryCatchTypeBodyFilter()
    {
        var expected = Expression.TryCatch(
            Expression.Constant(0L),
            Expression.Catch(
                typeof(Exception),
                Expression.Constant(0L),
                Expression.Equal(
                    Expression.Constant(0L),
                    Expression.Constant(0L))));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :tryBody _:zero ;
                :tryHandlers (
                    [
                        :catchType [
                            :typeName "System.Exception" ;
                        ] ;
                        :catchBody _:zero ;
                        :catchFilter [
                            :binaryExpressionType xt:Equal ;
                            :binaryLeft _:zero ;
                            :binaryRight _:zero ;
                        ] ;
                    ]
                ) ;
            .
            _:zero
                :constantValue 0 ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void TryCatchVariableBodyFilter()
    {
        var expected = Expression.TryCatch(
            Expression.Constant(0L),
            Expression.Catch(
                Expression.Parameter(
                    typeof(Exception)),
                Expression.Constant(0L),
                Expression.Equal(
                    Expression.Constant(0L),
                    Expression.Constant(0L))));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :tryBody _:zero ;
                :tryHandlers (
                    [
                        :catchVariable [
                            :parameterType [
                                :typeName "System.Exception" ;
                            ] ;
                        ] ;
                        :catchBody _:zero ;
                        :catchFilter [
                            :binaryExpressionType xt:Equal ;
                            :binaryLeft _:zero ;
                            :binaryRight _:zero ;
                        ] ;
                    ]
                ) ;
            .
            _:zero
                :constantValue 0 ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void ArrayAccess()
    {
        var expected = Expression.ArrayAccess(
            Expression.Parameter(
                typeof(int[])),
            Expression.Parameter(
                typeof(int)));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :arrayAccessArray [
                    :parameterType [
                        :typeName "System.Int32[]" ;
                    ] ;
                ] ;
                :arrayAccessIndexes (
                    [
                        :parameterType [
                            :typeName "System.Int32" ;
                        ] ;
                    ]
                ) ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void Empty()
    {
        var expected = Expression.Empty();

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                a :Empty ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void Label()
    {
        var expected = Expression.Label(
            Expression.Label(
                typeof(int),
                "target"),
            Expression.Parameter(
                typeof(int)));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :labelTarget [
                    :targetName "target" ;
                    :targetType _:int ;
                ] ;
                :labelDefaultValue [
                    :parameterType _:int ;
                ] ;
            .

            _:int
                :typeName "System.Int32" ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void ArrayIndex_index()
    {
        var expected = Expression.ArrayIndex(
            Expression.Parameter(
                typeof(int[])),
            Expression.Parameter(
                typeof(int)));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :arrayIndexArray [
                    :parameterType [
                        :typeName "System.Int32[]" ;
                    ] ;
                ] ;
                :arrayIndexIndex [
                    :parameterType [
                        :typeName "System.Int32" ;
                    ] ;
                ] ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void ArrayIndex_indexes()
    {
        var expected = Expression.ArrayIndex(
            Expression.Parameter(
                typeof(int[])),
            [
                Expression.Parameter(
                    typeof(int)),
            ]);

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :arrayIndexArray [
                    :parameterType [
                        :typeName "System.Int32[]" ;
                    ] ;
                ] ;
                :arrayIndexIndexes (
                    [
                        :parameterType [
                            :typeName "System.Int32" ;
                        ] ;
                    ]
                ) ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void Condition()
    {
        var param = Expression.Parameter(typeof(bool));
        var expected = Expression.Condition(param, param, param);

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :conditionTest _:param ;
                :conditionIfTrue _:param ;
                :conditionIfFalse _:param ;
            .

            _:param
                :parameterType [
                    :typeName "System.Boolean" ;
                ] ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void ConditionType()
    {
        var expected = Expression.Condition(
            Expression.Parameter(typeof(bool)),
            Expression.Parameter(typeof(SampleClass)),
            Expression.Parameter(typeof(SampleDerivedClass)),
            typeof(SampleClass));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :conditionTest [:parameterType [:typeName "System.Boolean" ;]] ;
                :conditionIfTrue [:parameterType _:C1] ;
                :conditionIfFalse [:parameterType [:typeName "GraphEngine.Tests.SampleDerivedClass, GraphEngine.Tests" ;]] ;
                :conditionType _:C1 ;
            .

            _:C1 :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void IfThen()
    {
        var param = Expression.Parameter(typeof(bool));
        var expected = Expression.IfThen(param, param);

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                a :IfThen ;
                :conditionTest _:param ;
                :conditionIfTrue _:param ;
            .

            _:param
                :parameterType [
                    :typeName "System.Boolean" ;
                ] ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void IfThenElse()
    {
        var param = Expression.Parameter(typeof(bool));
        var expected = Expression.IfThenElse(param, param, param);

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                a :IfThenElse ;
                :conditionTest _:param ;
                :conditionIfTrue _:param ;
                :conditionIfFalse _:param ;
            .

            _:param
                :parameterType [
                    :typeName "System.Boolean" ;
                ] ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void IfThenElseTypeLast()
    {
        var param = Expression.Parameter(typeof(bool));
        var expected = Expression.IfThenElse(param, param, param);

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :conditionTest _:param ;
                :conditionIfTrue _:param ;
                :conditionIfFalse _:param ;
                a :IfThenElse ;
            .

            _:param
                :parameterType [
                    :typeName "System.Boolean" ;
                ] ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        actual.Should().Be(expected);
    }

    [TestMethod]
    public void EatYourOwnDogfood()
    {
        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix : <http://example.com/> .

            :s
                :lambdaBody [
                    :callInstance _:g ;
                    :callMethodName "Clear" ;
                ] ;
                :lambdaParameters (
                    _:g
                ) ;
            .

            _:g
                :parameterType [
                    :typeName "VDS.RDF.IGraph, dotNetRDF" ;
                ] ;
            .
            """);

        var s = g.GetUriNode(":s").In(g);

        var parsed = ExpressionNode.Choose(s)!.LinqExpression;
        var lambdaExpression = (LambdaExpression)parsed;
        var lambda = lambdaExpression.Compile();

        Assert.AreEqual(12, g.Triples.Count); // 8 explicit, 4 implicit
        var result = lambda.DynamicInvoke(g);
        Assert.AreEqual(0, g.Triples.Count);
    }

    [TestMethod]
    public void ReasoningPOC()
    {
        using var g = new GraphEngine.Graph();
        g.LoadFromEmbeddedResource("GraphEngine.Tests.Resources.Examples.FibonacciSequenceUntyped.ttl, GraphEngine.Tests");

        var s = g.GetUriNode(new Uri("http://example.com/s")).In(g);

        var expression = ExpressionNode.Choose(s)!.LinqExpression;
        Console.WriteLine(expression.GetDebugView());

        var lambda = Expression.Lambda(expression);
        var actual = lambda.Compile().DynamicInvoke();

        Assert.AreEqual(21L, actual);
    }
}
