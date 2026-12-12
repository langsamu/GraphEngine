// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class MemberInitTests : TestBase
{
    [TestMethod]
    public void No_bindings()
    {
        var expected =
            Expression.MemberInit(
                Expression.New(
                    typeof(SampleClass)));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :memberInitNewExpression [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Bind()
    {
        var expected =
            Expression.MemberInit(
                Expression.New(
                    typeof(SampleClass)),
                Expression.Bind(
                    typeof(SampleClass).GetField(nameof(SampleClass.InstanceField))!,
                    Expression.Constant(string.Empty)));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :memberInitNewExpression [
                    :newType _:C3 ;
                ] ;
                :memberInitBindings (
                    [
                        :bindMember [
                            :memberType _:C3 ;
                            :memberName "InstanceField" ;
                        ] ;
                        :bindExpression [
                            :constantValue "" ;
                        ] ;
                    ]
                ) ;
            .

            _:C3
                :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void ListBind()
    {
        var expected =
            Expression.MemberInit(
                Expression.New(
                    typeof(SampleClass)),
                Expression.ListBind(
                    typeof(SampleClass).GetProperty(nameof(SampleClass.ListProperty))!,
                    Expression.ElementInit(
                        typeof(List<long>).GetMethod("Add")!,
                        Expression.Constant(0L))));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :memberInitNewExpression [
                    :newType _:C3 ;
                ] ;
                :memberInitBindings (
                    [
                        :bindMember [
                            :memberType _:C3 ;
                            :memberName "ListProperty" ;
                        ] ;
                        :listBindInitializers (
                            [
                                :elementInitAddMethod [
                                    :memberType [
                                        :typeName "System.Collections.Generic.List`1[System.Int64]" ;
                                    ] ;
                                    :memberName "Add" ;
                                ] ;
                                :elementInitArguments (
                                    [
                                        :constantValue 0 ;
                                    ]
                                ) ;
                            ]
                        ) ;
                    ]
                ) ;
            .

            _:C3
                :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void MemberBind()
    {
        var expected =
            Expression.MemberInit(
                Expression.New(
                    typeof(SampleClass)),
                Expression.MemberBind(
                    typeof(SampleClass).GetField(nameof(SampleClass.ComplexField))!,
                    Expression.Bind(
                        typeof(SampleClass).GetField(nameof(SampleClass.InstanceField))!,
                        Expression.Constant(
                            string.Empty))));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :memberInitNewExpression [
                    :newType _:C3 ;
                ] ;
                :memberInitBindings (
                    [
                        :bindMember [
                            a :Member ;
                            :memberType _:C3 ;
                            :memberName "ComplexField" ;
                        ] ;
                        :memberBindBindings (
                            [
                                :bindMember [
                                    :memberType _:C3 ;
                                    :memberName "InstanceField" ;
                                ] ;
                                :bindExpression [
                                    :constantValue "" ;
                                ] ;
                            ]
                        ) ;
                    ]
                ) ;
            .

            _:C3
                a :Type ;
                :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
