// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class BinaryOperation(GraphWrapperNode node) : Binder(node, Vocabulary.BinaryOperation)
{
    internal override CallSiteBinder SystemBinder => this switch
    {
        BinaryOperation { ExpressionType: { } expressionType } => Microsoft.CSharp.RuntimeBinder.Binder.BinaryOperation(
            CSharpBinderFlags.None,
            expressionType.LinqExpressionType,
            null,
            from a in Arguments select a.Info),

        _ => throw new InvalidOperationException($"{this} needs an {nameof(ExpressionType)}.")
    };
}
