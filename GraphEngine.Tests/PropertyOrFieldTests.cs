// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class PropertyOrFieldTests : TestBase
{
    [TestMethod]
    public void Name()
    {
        var expected =
            Expression.PropertyOrField(
                Expression.Parameter(typeof(SampleClass)),
                nameof(SampleClass.InstanceField));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                a :PropertyOrField ;
                :memberAccessName "InstanceField" ;
            .
            """;

        ((Action)(() => ShouldBe(actual, expected))).Should().Throw<InvalidOperationException>();
    }

    [TestMethod]
    public void ExpressionName()
    {
        var expected =
            Expression.PropertyOrField(
                Expression.Parameter(typeof(SampleClass)),
                nameof(SampleClass.InstanceField));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                a :PropertyOrField ;
                :memberAccessExpression [
                    :parameterType [
                        :typeName "GraphEngine.Tests.SampleClass, GraphEngine.Tests" ;
                    ] ;
                ] ;
                :memberAccessName "InstanceField" ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
