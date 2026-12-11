// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class Expression
{
    private static Expression ChooseResource(GraphWrapperNode node) => node.Singular(Vocabulary.RdfType, ValueMappings.AsIs) switch
    {
        INode t when t.Equals(Vocabulary.ArrayAccess) => ArrayAccess.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ArrayIndex) => ArrayIndex.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Block) => Block.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Binary) => Binary.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Break) => Break.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Call) => Call.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ClearDebugInfo) => ClearDebugInfo.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Condition) => Condition.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Constant) => Constant.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Continue) => Continue.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.DebugInfo) => DebugInfo.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Default) => Default.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Dynamic) => Dynamic.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Empty) => Empty.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Field) => Field.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Goto) => Goto.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.IfThen) => IfThen.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.IfThenElse) => IfThenElse.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Invoke) => Invoke.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Label) => Label.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Lambda) => Lambda.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ListInit) => ListInit.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Loop) => Loop.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.MemberInit) => MemberInit.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.New) => New.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.NewArrayBounds) => NewArrayBounds.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.NewArrayInit) => NewArrayInit.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Parameter) => Parameter.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Property) => Property.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.PropertyOrField) => PropertyOrField.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ReferenceEqual) => ReferenceEqual.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ReferenceNotEqual) => ReferenceNotEqual.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Rethrow) => Rethrow.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Return) => Return.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.RuntimeVariables) => RuntimeVariables.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Switch) => Switch.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Throw) => Throw.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Try) => Try.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.TypeBinary) => TypeBinary.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Unary) => Unary.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Variable) => Variable.Wrap(node, node.Graph),

        _ => throw new GraphEngineException($"unknown type {node.Singular(Vocabulary.RdfType, ValueMappings.AsIs)} on node {node}")
    };
}
