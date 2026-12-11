// MIT License, Copyright 2020 Samu Lang

using VDS.RDF.Wrapping;

namespace GraphEngine.Tests;

[TestClass]
public class SetterTests
{
    [TestMethod]
    public void All()
    {
        using var g = new GraphEngine.Graph();
        g.LoadFromString(@"
@prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
@prefix : <http://example.com/> .

:s
    :arrayIndexArray [
        :parameterType [
            :typeName ""System.Int32[]"" ;
        ] ;
    ] ;
    :arrayIndexIndexes (
        [
            :parameterType [
                :typeName ""System.Int32"" ;
            ] ;
        ]
        [
            :parameterType [
                :typeName ""System.Int64"" ;
            ] ;
        ]
    ) ;
.
");
        var s = g.GetUriNode(":s").In(g);

        var aa = s.List(Vocabulary.ArrayIndexIndexes, (Expression e, IGraph _) => e, node => node is null ? null : Expression.Parse(node.In(g)))!;
        foreach (Parameter index in aa.Cast<Parameter>())
        {
            Console.WriteLine(index.Type.Name);
        }

        var item = new Parameter(s.Graph.CreateBlankNode().In(g));
        var type = new Type(s.Graph.CreateBlankNode().In(g))
        {
            Name = "X"
        };
        var typeA = new Type(s.Graph.CreateBlankNode().In(g))
        {
            Name = "Y"
        };
        type.Arguments.Add(typeA);
        item.Type = type;

        aa.Add(item);

        foreach (var index in aa.Cast<Parameter>())
        {
            Console.WriteLine(index.Type.Name);
        }
    }
}
