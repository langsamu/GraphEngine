// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class SwitchTests
{
    [TestMethod]
    public void All()
    {
        var expected =
            Expression.Switch(
                typeof(SampleClass),
                Expression.Constant(0L),
                Expression.Default(typeof(SampleDerivedClass)),
                typeof(SampleClass).GetMethod("Equal"),
                Expression.SwitchCase(
                    Expression.Default(typeof(SampleDerivedClass)),
                    Expression.Constant(0L)));

        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :switchType [
                    :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                ] ;
                :switchSwitchValue _:zero ;
                :switchDefaultBody [
                    :defaultType [
                        :typeName "GraphEngine.Tests.SampleDerivedClass, GraphEngine.Tests" ;
                    ]
                ] ;
                :switchCases (
                    [
                        :caseTestValues (
                            _:zero
                        ) ;
                        :caseBody [
                            :defaultType [
                                :typeName "GraphEngine.Tests.SampleDerivedClass, GraphEngine.Tests" ;
                            ]
                        ] ;
                    ]
                ) ;
                :switchComparison [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "Equal" ;
                ] ;
            .

            _:zero
                :constantValue 0 ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        actual.Should().Be(expected);

        Console.WriteLine(actual.GetDebugView());

        // Make sure custom type is used
        Assert.AreEqual(typeof(SampleClass), actual.Type);

        // Make sure custom comparison is used
        Assert.Throws<TargetInvocationException>(() => Expression.Lambda(actual).Compile().DynamicInvoke());
    }
}
