// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class CallTests : TestBase
{
    [TestMethod]
    public void Method()
    {
        var expected =
            Expression.Call(
                typeof(SampleClass).GetMethod(nameof(SampleClass.StaticMethod))!);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "StaticMethod" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Method_Arguments()
    {
        var expected =
            Expression.Call(
                typeof(SampleClass).GetMethod(nameof(SampleClass.StaticMethodWithArgument))!,
                Expression.Constant(0L));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "StaticMethodWithArgument" ;
                ] ;
                :callArguments (
                    [
                        :constantValue 0;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Method_TypeArguments()
    {
        var expected =
            Expression.Call(
                typeof(SampleClass).GetMethod(nameof(SampleClass.GenericStaticMethod))!.MakeGenericMethod(typeof(object)));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "GenericStaticMethod" ;
                    :methodTypeArguments (
                        [
                            :typeName "System.Object"
                        ]
                    ) ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Method_TypeArguments_Arguments()
    {
        var expected =
            Expression.Call(
                typeof(SampleClass).GetMethod(nameof(SampleClass.GenericStaticMethodWithArgument))!.MakeGenericMethod(typeof(object)),
                Expression.Constant(0L));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "GenericStaticMethodWithArgument" ;
                    :methodTypeArguments (
                        [
                            :typeName "System.Object"
                        ]
                    ) ;
                ] ;
                :callArguments (
                    [
                        :constantValue 0;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Method_Instance()
    {
        var expected =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.InstanceMethod))!);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "InstanceMethod" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Method_Instance_Arguments()
    {
        var expected =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.InstanceMethodWithArgument))!,
                Expression.Constant(0L));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "InstanceMethodWithArgument" ;
                ] ;
                :callArguments (
                    [
                        :constantValue 0;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Method_Instance_TypeArguments()
    {
        var expected =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.GenericInstanceMethod))!.MakeGenericMethod(typeof(object)));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "GenericInstanceMethod" ;
                    :methodTypeArguments (
                        [
                            :typeName "System.Object"
                        ]
                    ) ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Method_Instance_TypeArguments_Arguments()
    {
        var expected =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.GenericInstanceMethodWithArgument))!.MakeGenericMethod(typeof(object)),
                Expression.Constant(0L));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "GenericInstanceMethodWithArgument" ;
                    :methodTypeArguments (
                        [
                            :typeName "System.Object"
                        ]
                    ) ;
                ] ;
                :callArguments (
                    [
                        :constantValue 0;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Type()
    {
        var expected =
            Expression.Call(
                typeof(SampleClass),
                nameof(SampleClass.StaticMethod),
                [],
                []);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                :callMethodName "StaticMethod" ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Type_Arguments()
    {
        var expected =
            Expression.Call(
                typeof(SampleClass),
                nameof(SampleClass.StaticMethodWithArgument),
                [],
                [
                    Expression.Constant(0L),
                ]);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                :callMethodName "StaticMethodWithArgument" ;
                :callArguments (
                    [
                        :constantValue 0;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Type_TypeArguments()
    {
        var expected =
            Expression.Call(
                typeof(SampleClass),
                nameof(SampleClass.GenericStaticMethod),
                [
                    typeof(object),
                ],
                []);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                :callMethodName "GenericStaticMethod" ;
                :callTypeArguments (
                    [
                        :typeName "System.Object"
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Type_TypeArguments_Arguments()
    {
        var expected =
            Expression.Call(
                typeof(SampleClass),
                nameof(SampleClass.GenericStaticMethodWithArgument),
                [
                    typeof(object),
                ],
                [
                    Expression.Constant(0L),
                ]);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                :callMethodName "GenericStaticMethodWithArgument" ;
                :callTypeArguments (
                    [
                        :typeName "System.Object" ;
                    ]
                ) ;
                :callArguments (
                    [
                        :constantValue 0;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Default()
    {
        var expected =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                nameof(SampleClass.InstanceMethod),
                [],
                []);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethodName "InstanceMethod" ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Default_Arguments()
    {
        var expected =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                nameof(SampleClass.InstanceMethodWithArgument),
                [],
                [
                    Expression.Constant(0L),
                ]);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethodName "InstanceMethodWithArgument" ;
                :callArguments (
                    [
                        :constantValue 0;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Default_TypeArguments()
    {
        var expected =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                nameof(SampleClass.GenericInstanceMethod),
                [
                    typeof(object),
                ],
                []);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethodName "GenericInstanceMethod" ;
                :callTypeArguments (
                    [
                        :typeName "System.Object" ;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Instance_TypeArgumentss_Arguments()
    {
        var expected =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                nameof(SampleClass.GenericInstanceMethodWithArgument),
                [
                    typeof(object),
                ],
                [
                    Expression.Constant(0L),
                ]);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethodName "GenericInstanceMethodWithArgument" ;
                :callTypeArguments (
                    [
                        :typeName "System.Object" ;
                    ]
                ) ;
                :callArguments (
                    [
                        :constantValue 0;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void NothingSpecified_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callArguments ( ) ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*needs a Method, or a MethodName with a Type or an Instance.*");
    }

    [TestMethod]
    public void MethodName_WithoutTypeOrInstance_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethodName "StaticMethod" ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*needs a Method, or a MethodName with a Type or an Instance.*");
    }

    [TestMethod]
    public void Type_WithoutMethodName_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                    :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                ] ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*needs a Method, or a MethodName with a Type or an Instance.*");
    }

    [TestMethod]
    public void Method_NotFound_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "Missing" ;
                ] ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Method_WithoutType_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberName "StaticMethod" ;
                ] ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Method_WithoutName_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Method_InstanceMethodWithoutInstance_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "InstanceMethod" ;
                ] ;
            .
            """;

        ShouldThrow<ArgumentException>(actual, "*");
    }

    [TestMethod]
    public void Method_TooFewArguments_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "StaticMethodWithArgument" ;
                ] ;
            .
            """;

        ShouldThrow<ArgumentException>(actual, "*");
    }

    [TestMethod]
    public void Method_TooManyArguments_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "StaticMethod" ;
                ] ;
                :callArguments (
                    [
                        :constantValue 0 ;
                    ]
                ) ;
            .
            """;

        ShouldThrow<ArgumentException>(actual, "*");
    }

    [TestMethod]
    public void Method_WrongArgumentType_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callMethod [
                    :memberType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                    :memberName "StaticMethodWithArgument" ;
                ] ;
                :callArguments (
                    [
                        :constantValue "text" ;
                    ]
                ) ;
            .
            """;

        ShouldThrow<ArgumentException>(actual, "*");
    }

    [TestMethod]
    public void Type_MethodNotFound_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                    :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                ] ;
                :callMethodName "Missing" ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Type_TooFewArguments_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                    :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                ] ;
                :callMethodName "StaticMethodWithArgument" ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Type_WrongArgumentType_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                    :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                ] ;
                :callMethodName "StaticMethodWithArgument" ;
                :callArguments (
                    [
                        :constantValue "text" ;
                    ]
                ) ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Type_InstanceMethodWithoutInstance_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                    :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                ] ;
                :callMethodName "InstanceMethod" ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Default_MethodNotFound_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethodName "Missing" ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Default_TooFewArguments_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callInstance [
                    :newType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :callMethodName "InstanceMethodWithArgument" ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Type_MissingTypeName_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                    :unrelated "x" ;
                ] ;
                :callMethodName "StaticMethod" ;
            .
            """;

        ShouldThrow<InvalidOperationException>(actual, "*");
    }

    [TestMethod]
    public void Type_UnknownType_Throws()
    {
        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :callType [
                    :typeName "No.Such.Type, GraphEngine.Tests" ;
                ] ;
                :callMethodName "StaticMethod" ;
            .
            """;

        ShouldThrow<TypeLoadException>(actual, "Could not resolve type 'No.Such.Type'*");
    }
}
