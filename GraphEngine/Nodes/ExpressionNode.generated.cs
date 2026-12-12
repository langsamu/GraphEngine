// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public abstract partial class ExpressionNode
{
    private static ExpressionNode ChooseResource(GraphWrapperNode node) => Wrap(node, node.Graph).RdfType switch
    {
        var t when t.Contains(ArrayAccess) => ArrayAccessNode.Wrap(node, node.Graph),
        var t when t.Contains(ArrayIndex) => ArrayIndexNode.Wrap(node, node.Graph),
        var t when t.Contains(Block) => BlockNode.Wrap(node, node.Graph),
        var t when t.Contains(Break) => BreakNode.Wrap(node, node.Graph),
        var t when t.Contains(Call) => CallNode.Wrap(node, node.Graph),
        var t when t.Contains(Constant) => ConstantNode.Wrap(node, node.Graph),
        var t when t.Contains(Continue) => ContinueNode.Wrap(node, node.Graph),
        var t when t.Contains(Default) => DefaultNode.Wrap(node, node.Graph),
        var t when t.Contains(Dynamic) => DynamicNode.Wrap(node, node.Graph),
        var t when t.Contains(Empty) => EmptyNode.Wrap(node, node.Graph),
        var t when t.Contains(Field) => FieldNode.Wrap(node, node.Graph),
        var t when t.Contains(Goto) => GotoNode.Wrap(node, node.Graph),
        var t when t.Contains(Invoke) => InvokeNode.Wrap(node, node.Graph),
        var t when t.Contains(Label) => LabelNode.Wrap(node, node.Graph),
        var t when t.Contains(Lambda) => LambdaNode.Wrap(node, node.Graph),
        var t when t.Contains(ListInit) => ListInitNode.Wrap(node, node.Graph),
        var t when t.Contains(Loop) => LoopNode.Wrap(node, node.Graph),
        var t when t.Contains(MemberInit) => MemberInitNode.Wrap(node, node.Graph),
        var t when t.Contains(New) => NewNode.Wrap(node, node.Graph),
        var t when t.Contains(NewArrayBounds) => NewArrayBoundsNode.Wrap(node, node.Graph),
        var t when t.Contains(NewArrayInit) => NewArrayInitNode.Wrap(node, node.Graph),
        var t when t.Contains(Property) => PropertyNode.Wrap(node, node.Graph),
        var t when t.Contains(PropertyOrField) => PropertyOrFieldNode.Wrap(node, node.Graph),
        var t when t.Contains(Return) => ReturnNode.Wrap(node, node.Graph),
        var t when t.Contains(RuntimeVariables) => RuntimeVariablesNode.Wrap(node, node.Graph),
        var t when t.Contains(Switch) => SwitchNode.Wrap(node, node.Graph),
        var t when t.Contains(Try) => TryNode.Wrap(node, node.Graph),
        var t when t.Contains(TypeBinary) => TypeBinaryNode.Wrap(node, node.Graph),
        var t when t.Contains(Unary) => UnaryNode.Wrap(node, node.Graph),

        // Order matters: Last is superclass
        var t when t.Contains(IfThen) => IfThenNode.Wrap(node, node.Graph),
        var t when t.Contains(IfThenElse) => IfThenElseNode.Wrap(node, node.Graph),
        var t when t.Contains(Condition) => ConditionNode.Wrap(node, node.Graph),

        // Order matters: Last is superclass
        var t when t.Contains(ClearDebugInfo) => ClearDebugInfoNode.Wrap(node, node.Graph),
        var t when t.Contains(DebugInfo) => DebugInfoNode.Wrap(node, node.Graph),

        // Order matters: Last is superclass
        var t when t.Contains(ReferenceEqual) => ReferenceEqualNode.Wrap(node, node.Graph),
        var t when t.Contains(ReferenceNotEqual) => ReferenceNotEqualNode.Wrap(node, node.Graph),
        var t when t.Contains(Binary) => BinaryNode.Wrap(node, node.Graph),

        // Order matters: Last is superclass
        var t when t.Contains(Rethrow) => RethrowNode.Wrap(node, node.Graph),
        var t when t.Contains(Throw) => ThrowNode.Wrap(node, node.Graph),

        // Order matters: Last is superclass
        var t when t.Contains(Variable) => VariableNode.Wrap(node, node.Graph),
        var t when t.Contains(Parameter) => ParameterNode.Wrap(node, node.Graph),

        _ => throw new GraphEngineException($"unknown type {string.Join(", ", Wrap(node, node.Graph).RdfType)} on node {node}")
    };
}
