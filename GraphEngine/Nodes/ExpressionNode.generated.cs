// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class ExpressionNode
{
    private static ExpressionNode ChooseResource(GraphWrapperNode node) => node.Singular(Vocabulary.RdfType, ValueMappings.AsIs) switch
    {
        INode t when t.Equals(Vocabulary.ArrayAccess) => ArrayAccessNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ArrayIndex) => ArrayIndexNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Block) => BlockNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Binary) => BinaryNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Break) => BreakNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Call) => CallNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ClearDebugInfo) => ClearDebugInfoNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Condition) => ConditionNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Constant) => ConstantNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Continue) => ContinueNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.DebugInfo) => DebugInfoNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Default) => DefaultNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Dynamic) => DynamicNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Empty) => EmptyNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Field) => FieldNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Goto) => GotoNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.IfThen) => IfThenNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.IfThenElse) => IfThenElseNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Invoke) => InvokeNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Label) => LabelNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Lambda) => LambdaNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ListInit) => ListInitNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Loop) => LoopNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.MemberInit) => MemberInitNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.New) => NewNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.NewArrayBounds) => NewArrayBoundsNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.NewArrayInit) => NewArrayInitNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Parameter) => ParameterNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Property) => PropertyNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.PropertyOrField) => PropertyOrFieldNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ReferenceEqual) => ReferenceEqualNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.ReferenceNotEqual) => ReferenceNotEqualNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Rethrow) => RethrowNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Return) => ReturnNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.RuntimeVariables) => RuntimeVariablesNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Switch) => SwitchNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Throw) => ThrowNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Try) => TryNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.TypeBinary) => TypeBinaryNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Unary) => UnaryNode.Wrap(node, node.Graph),
        INode t when t.Equals(Vocabulary.Variable) => VariableNode.Wrap(node, node.Graph),

        _ => throw new GraphEngineException($"unknown type {node.Singular(Vocabulary.RdfType, ValueMappings.AsIs)} on node {node}")
    };
}
