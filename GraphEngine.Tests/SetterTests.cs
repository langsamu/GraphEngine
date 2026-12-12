// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class SetterTests
{
    [TestMethod]
    public void All()
    {
        using var g = new GraphEngine.Graph();
        g.LoadFromString("""
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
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
                    [
                        :parameterType [
                            :typeName "System.Int64" ;
                        ] ;
                    ]
                ) ;
            .
            """);
        var s = g.GetUriNode(":s").In(g);

        var aa = s.List(Vocabulary.ArrayIndexIndexes, (ExpressionNode e, IGraph _) => e, ExpressionNode.Choose)!;
        foreach (ParameterNode index in aa.Cast<ParameterNode>())
        {
            Console.WriteLine(index.Type.Name);
        }

        var item = ParameterNode.Wrap(s.Graph.CreateBlankNode(), g);
        var type = TypeNode.Wrap(s.Graph.CreateBlankNode(), g);
        type.Name = "X";
        var typeA = TypeNode.Wrap(s.Graph.CreateBlankNode(), g);
        typeA.Name = "Y";
        type.Arguments.Add(typeA);
        item.Type = type;

        aa.Add(item);

        foreach (var index in aa.Cast<ParameterNode>())
        {
            Console.WriteLine(index.Type.Name);
        }
    }
}
