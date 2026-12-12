// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class ExpressionNode
{
    private static ExpressionNode ChooseResource(GraphWrapperNode node) => node.Singular(Vocabulary.RdfType, ValueMappings.AsIs) switch
    {
        INode t when t.Equals(ArrayAccess) => ArrayAccessNode.Wrap(node, node.Graph),
        INode t when t.Equals(ArrayIndex) => ArrayIndexNode.Wrap(node, node.Graph),
        INode t when t.Equals(Block) => BlockNode.Wrap(node, node.Graph),
        INode t when t.Equals(Binary) => BinaryNode.Wrap(node, node.Graph),
        INode t when t.Equals(Break) => BreakNode.Wrap(node, node.Graph),
        INode t when t.Equals(Call) => CallNode.Wrap(node, node.Graph),
        INode t when t.Equals(ClearDebugInfo) => ClearDebugInfoNode.Wrap(node, node.Graph),
        INode t when t.Equals(Condition) => ConditionNode.Wrap(node, node.Graph),
        INode t when t.Equals(Constant) => ConstantNode.Wrap(node, node.Graph),
        INode t when t.Equals(Continue) => ContinueNode.Wrap(node, node.Graph),
        INode t when t.Equals(DebugInfo) => DebugInfoNode.Wrap(node, node.Graph),
        INode t when t.Equals(Default) => DefaultNode.Wrap(node, node.Graph),
        INode t when t.Equals(Dynamic) => DynamicNode.Wrap(node, node.Graph),
        INode t when t.Equals(Empty) => EmptyNode.Wrap(node, node.Graph),
        INode t when t.Equals(Field) => FieldNode.Wrap(node, node.Graph),
        INode t when t.Equals(Goto) => GotoNode.Wrap(node, node.Graph),
        INode t when t.Equals(IfThen) => IfThenNode.Wrap(node, node.Graph),
        INode t when t.Equals(IfThenElse) => IfThenElseNode.Wrap(node, node.Graph),
        INode t when t.Equals(Invoke) => InvokeNode.Wrap(node, node.Graph),
        INode t when t.Equals(Label) => LabelNode.Wrap(node, node.Graph),
        INode t when t.Equals(Lambda) => LambdaNode.Wrap(node, node.Graph),
        INode t when t.Equals(ListInit) => ListInitNode.Wrap(node, node.Graph),
        INode t when t.Equals(Loop) => LoopNode.Wrap(node, node.Graph),
        INode t when t.Equals(MemberInit) => MemberInitNode.Wrap(node, node.Graph),
        INode t when t.Equals(New) => NewNode.Wrap(node, node.Graph),
        INode t when t.Equals(NewArrayBounds) => NewArrayBoundsNode.Wrap(node, node.Graph),
        INode t when t.Equals(NewArrayInit) => NewArrayInitNode.Wrap(node, node.Graph),
        INode t when t.Equals(Parameter) => ParameterNode.Wrap(node, node.Graph),
        INode t when t.Equals(Property) => PropertyNode.Wrap(node, node.Graph),
        INode t when t.Equals(PropertyOrField) => PropertyOrFieldNode.Wrap(node, node.Graph),
        INode t when t.Equals(ReferenceEqual) => ReferenceEqualNode.Wrap(node, node.Graph),
        INode t when t.Equals(ReferenceNotEqual) => ReferenceNotEqualNode.Wrap(node, node.Graph),
        INode t when t.Equals(Rethrow) => RethrowNode.Wrap(node, node.Graph),
        INode t when t.Equals(Return) => ReturnNode.Wrap(node, node.Graph),
        INode t when t.Equals(RuntimeVariables) => RuntimeVariablesNode.Wrap(node, node.Graph),
        INode t when t.Equals(Switch) => SwitchNode.Wrap(node, node.Graph),
        INode t when t.Equals(Throw) => ThrowNode.Wrap(node, node.Graph),
        INode t when t.Equals(Try) => TryNode.Wrap(node, node.Graph),
        INode t when t.Equals(TypeBinary) => TypeBinaryNode.Wrap(node, node.Graph),
        INode t when t.Equals(Unary) => UnaryNode.Wrap(node, node.Graph),
        INode t when t.Equals(Variable) => VariableNode.Wrap(node, node.Graph),

        _ => throw new GraphEngineException($"unknown type {node.Singular(Vocabulary.RdfType, ValueMappings.AsIs)} on node {node}")
    };
}
