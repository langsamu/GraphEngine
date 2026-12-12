[![Build](https://github.com/langsamu/GraphEngine/workflows/CI/badge.svg)](https://github.com/langsamu/GraphEngine/actions?query=workflow%3ACI)
[![Codecov](https://codecov.io/gh/langsamu/GraphEngine/branch/main/graph/badge.svg)](https://codecov.io/gh/langsamu/GraphEngine)
[![Nuget](https://img.shields.io/nuget/v/ExpressionRDF)](https://www.nuget.org/packages/ExpressionRDF/)

# ExpressionRDF

ExpressionRDF deserializes [LINQ expression trees](https://learn.microsoft.com/dotnet/csharp/advanced-topics/expression-trees/) from RDF graphs and serializes them back. You can store, query and exchange executable code as linked data, and then compile and run it.

## Install

```
dotnet add package ExpressionRDF
```

## Deserialize

Load a graph, select the node that describes the expression, and get the LINQ expression:

```csharp
using GraphEngine;
using GraphEngine.Nodes;
using System.Linq.Expressions;
using VDS.RDF;

using var g = new GraphEngine.Graph();
g.LoadFromString("""
    @prefix : <http://example.com/> .
    @prefix xt: <http://example.com/ExpressionTypes/> .

    :s
        :binaryExpressionType xt:Add ;
        :binaryLeft [ :constantValue 1 ] ;
        :binaryRight [ :constantValue 2 ] ;
    .
    """);

var node = g.GetUriNode(new Uri("http://example.com/s")).In(g);
var expression = ExpressionNode.Choose(node)!.LinqExpression;

var result = Expression.Lambda<Func<long>>(expression).Compile()(); // 3
```

## Serialize

Visit an expression with a `SerialisingVisitor` to write it to a graph:

```csharp
var expression = Expression.Add(Expression.Constant(1L), Expression.Constant(2L));

using var g = new GraphEngine.Graph();
var node = g.CreateBlankNode().In(g);

new SerialisingVisitor(node).Visit(expression);
```
