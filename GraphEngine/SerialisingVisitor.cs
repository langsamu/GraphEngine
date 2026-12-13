// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class SerialisingVisitor(GraphWrapperNode node) : ExpressionVisitor()
{
    private readonly Dictionary<object, GraphWrapperNode> mapping = [];
    private readonly GraphWrapperNode node = node ?? throw new ArgumentNullException(nameof(node));
    private readonly Stack<GraphWrapperNode> path = new();
    private bool initialised;

    private GraphWrapperNode Current => path.Peek();

    private GraphWrapperNode this[object index]
    {
        get
        {
            if (!initialised)
            {
                mapping[index] = node;
                initialised = true;

                return node;
            }

            if (!mapping.TryGetValue(index, out var current))
            {
                current = mapping[index] = node.Graph.CreateBlankNode().In(node.Graph);
            }

            return current;
        }
    }

    public override Expression? Visit(Expression? node)
    {
        if (node is null)
        {
            return null;
        }

        using (Wrap(node))
        {
            return base.Visit(node);
        }
    }

    protected override Expression VisitBinary(BinaryExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node.NodeType == ExpressionType.ArrayIndex)
        {
            var arrayIndex = ArrayIndexNode.Wrap(Current, Current.Graph);

            arrayIndex.Array = VisitCacheParse(node.Left);
            arrayIndex.Index = VisitCacheParse(node.Right);
        }
        else
        {
            BinaryNode binary;

            if (node.IsReferenceComparison())
            {
                if (node.NodeType == ExpressionType.Equal)
                {
                    binary = ReferenceEqualNode.Wrap(Current, Current.Graph);
                }
                else
                {
                    binary = ReferenceNotEqualNode.Wrap(Current, Current.Graph);
                }
            }
            else
            {
                binary = BinaryNode.Create(Current, node.NodeType);

                if (node.Method is MethodInfo method)
                {
                    binary.Method = VisitMethod(method);
                }

                if (node.Conversion is LambdaExpression lambda)
                {
                    binary.Conversion = LambdaNode.Wrap(VisitCache(lambda), Current.Graph);
                }

                if (node.IsLiftedToNull)
                {
                    binary.LiftToNull = true;
                }
            }

            binary.Left = VisitCacheParse(node.Left);
            binary.Right = VisitCacheParse(node.Right);
        }

        return node;
    }

    protected override Expression VisitBlock(BlockExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var block = BlockNode.Wrap(Current, Current.Graph);

        if (!Extensions.AreEquivalent(node.Type, node.Expressions.Last().Type))
        {
            block.Type = VisitType(node.Type);
        }

        foreach (var variable in node.Variables)
        {
            block.Variables.Add(ParameterNode.Wrap(VisitCache(variable), Current.Graph));
        }

        foreach (var blockExpression in node.Expressions)
        {
            block.Expressions.Add(VisitCacheParse(blockExpression));
        }

        return node;
    }

    protected override Expression VisitConditional(ConditionalExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        ConditionNode condition;

        if (node.Type == typeof(void))
        {
            if (node.IfFalse is DefaultExpression defaultExpression && defaultExpression.Type == typeof(void))
            {
                condition = IfThenNode.Wrap(Current, Current.Graph);
            }
            else
            {
                condition = IfThenElseNode.Wrap(Current, Current.Graph);

                condition.IfFalse = VisitCacheParse(node.IfFalse);
            }
        }
        else
        {
            condition = ConditionNode.Wrap(Current, Current.Graph);

            condition.IfFalse = VisitCacheParse(node.IfFalse);

            if (node.Type != node.IfTrue.Type)
            {
                condition.Type = VisitType(node.Type);
            }
        }

        condition.Test = VisitCacheParse(node.Test);
        condition.IfTrue = VisitCacheParse(node.IfTrue);

        return node;
    }

    protected override Expression VisitConstant(ConstantExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var constant = ConstantNode.Wrap(Current, Current.Graph);

        constant.Value = node.Value;

        if (node.Type != node.Value?.GetType())
        {
            constant.Type = VisitType(node.Type);
        }

        return node;
    }

    protected override Expression VisitDebugInfo(DebugInfoExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var debugInfo = node.IsClear switch
        {
            true => ClearDebugInfoNode.Wrap(Current, Current.Graph),
            false => DebugInfoNode.Wrap(Current, Current.Graph),
        };

        debugInfo.Document = VisitSymbolDocument(node.Document);
        debugInfo.StartLine = node.StartLine;
        debugInfo.StartColumn = node.StartLine;
        debugInfo.EndLine = node.EndLine;
        debugInfo.EndColumn = node.EndLine;

        return node;
    }

    protected override Expression VisitDefault(DefaultExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node.Type == typeof(void))
        {
            _ = EmptyNode.Wrap(Current, Current.Graph);
        }
        else
        {
            var defaultExpression = DefaultNode.Wrap(Current, Current.Graph);

            defaultExpression.Type = VisitType(node.Type);
        }

        return node;
    }

    protected override Expression VisitDynamic(DynamicExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var dynamicNode = DynamicNode.Wrap(Current, Current.Graph);

        dynamicNode.Binder = VisitBinder(node.Binder);
        dynamicNode.ReturnType = VisitType(node.Type);

        foreach (var argument in node.Arguments)
        {
            dynamicNode.Arguments.Add(VisitCacheParse(argument));
        }

        return node;
    }

    protected override ElementInit VisitElementInit(ElementInit node)
    {
        ArgumentNullException.ThrowIfNull(node);

        using (Wrap(node))
        {
            var elementInit = ElementInitNode.Wrap(Current, Current.Graph);

            elementInit.AddMethod = VisitMethod(node.AddMethod);

            foreach (var argument in node.Arguments)
            {
                elementInit.Arguments.Add(VisitCacheParse(argument));
            }

            return node;
        }
    }

    protected override Expression VisitExtension(Expression node)
    {
        if (node is DynamicExpression dynamicExpression)
        {
            return VisitDynamic(dynamicExpression);
        }

        throw new InvalidOperationException($"Unknown extension {node}");
    }

    protected override Expression VisitGoto(GotoExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var @goto = BaseGotoNode.Create(Current, node.Kind);

        @goto.Target = TargetNode.Wrap(this[VisitLabelTarget(node.Target)!], Current.Graph);

        if (node.Value is not null)
        {
            @goto.Value = VisitCacheParse(node.Value);
        }

        if (node.Type != typeof(void))
        {
            @goto.Type = VisitType(node.Type);
        }

        return node;
    }

    protected override Expression VisitIndex(IndexExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node.Indexer is not null)
        {
            var property = PropertyNode.Wrap(Current, Current.Graph);

            property.ExpressionNode = node.Object is null ? null : VisitCacheParse(node.Object);
            property.Name = node.Indexer.Name;

            foreach (var index in node.Arguments)
            {
                property.Arguments.Add(VisitCacheParse(index));
            }
        }
        else
        {
            if (node.Object is null)
            {
                throw new NotSupportedException("Array access without an array is not supported.");
            }

            var arrayAccess = ArrayAccessNode.Wrap(Current, Current.Graph);

            arrayAccess.Array = VisitCacheParse(node.Object);

            foreach (var index in node.Arguments)
            {
                arrayAccess.Indexes.Add(VisitCacheParse(index));
            }
        }

        return node;
    }

    protected override LabelTarget? VisitLabelTarget(LabelTarget? node)
    {
        if (node is null)
        {
            return null;
        }

        using (Wrap(node))
        {
            var target = TargetNode.Wrap(Current, Current.Graph);

            if (node.Type != typeof(void))
            {
                target.Type = VisitType(node.Type);
            }

            if (node.Name is not null)
            {
                target.Name = node.Name;
            }

            return node;
        }
    }

    protected override Expression VisitListInit(ListInitExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var listInit = ListInitNode.Wrap(Current, Current.Graph);

        listInit.NewExpression = NewNode.Wrap(VisitCache(node.NewExpression), Current.Graph);

        foreach (var initializer in node.Initializers)
        {
            listInit.Initializers.Add(ElementInitNode.Wrap(this[VisitElementInit(initializer)], Current.Graph));
        }

        return node;
    }

    protected override Expression VisitLambda<T>(Expression<T> node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var lambda = LambdaNode.Wrap(Current, Current.Graph);

        lambda.Body = VisitCacheParse(node.Body);

        foreach (var parameter in node.Parameters)
        {
            lambda.Parameters.Add(ParameterNode.Wrap(VisitCache(parameter), Current.Graph));
        }

        return node;
    }

    protected override Expression VisitLoop(LoopExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var loop = LoopNode.Wrap(Current, Current.Graph);

        loop.Body = VisitCacheParse(node.Body);

        if (node.ContinueLabel is not null)
        {
            loop.Continue = TargetNode.Wrap(this[VisitLabelTarget(node.ContinueLabel)!], Current.Graph);
        }

        if (node.BreakLabel is not null)
        {
            loop.Break = TargetNode.Wrap(this[VisitLabelTarget(node.BreakLabel)!], Current.Graph);
        }

        return node;
    }

    protected override Expression VisitMember(MemberExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var memberAccess = node.Member.MemberType switch
        {
            MemberTypes.Field => FieldNode.Wrap(Current, Current.Graph) as MemberAccessNode,
            MemberTypes.Property => PropertyNode.Wrap(Current, Current.Graph) as MemberAccessNode,
            var unknown => throw new GraphEngineException($"Unknown member type {unknown}")
        };

        memberAccess.Name = node.Member.Name;

        if (node.Expression is not null)
        {
            memberAccess.ExpressionNode = VisitCacheParse(node.Expression);
        }

        if (node.Expression is null || node.Expression.Type != node.Member.DeclaringType)
        {
            if (node.Member.DeclaringType is null)
            {
                throw new NotSupportedException("Global members are not supported.");
            }

            memberAccess.Type = VisitType(node.Member.DeclaringType);
        }

        return node;
    }

    protected override MemberAssignment VisitMemberAssignment(MemberAssignment node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var bind = BindNode.Wrap(Current, Current.Graph);

        bind.Member = VisitMember(node.Member);
        bind.ExpressionNode = VisitCacheParse(node.Expression);

        return node;
    }

    protected override MemberBinding VisitMemberBinding(MemberBinding node)
    {
        using (Wrap(node))
        {
            return node switch
            {
                MemberAssignment binding => VisitMemberAssignment(binding),
                MemberMemberBinding binding => VisitMemberMemberBinding(binding),
                MemberListBinding binding => VisitMemberListBinding(binding),
                var unknown => throw new GraphEngineException($"Unknown member binding {unknown}")
            };
        }
    }

    protected override Expression VisitMemberInit(MemberInitExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var memberInit = MemberInitNode.Wrap(Current, Current.Graph);

        memberInit.NewExpression = NewNode.Wrap(VisitCache(node.NewExpression), Current.Graph);

        foreach (var binding in node.Bindings)
        {
            memberInit.Bindings.Add(BaseBindNode.Create(this[VisitMemberBinding(binding)], binding.BindingType));
        }

        return node;
    }

    protected override MemberListBinding VisitMemberListBinding(MemberListBinding node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var listBinding = ListBindNode.Wrap(Current, Current.Graph);

        listBinding.Member = VisitMember(node.Member);

        foreach (var item in node.Initializers)
        {
            listBinding.Initializers.Add(ElementInitNode.Wrap(this[VisitElementInit(item)], Current.Graph));
        }

        return node;
    }

    protected override MemberMemberBinding VisitMemberMemberBinding(MemberMemberBinding node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var memberBinding = MemberBindNode.Wrap(Current, Current.Graph);

        memberBinding.Member = VisitMember(node.Member);

        foreach (var binding in node.Bindings)
        {
            memberBinding.Bindings.Add(BaseBindNode.Create(this[VisitMemberBinding(binding)], binding.BindingType));
        }

        return node;
    }

    protected override Expression VisitMethodCall(MethodCallExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var call = CallNode.Wrap(Current, Current.Graph);

        call.Method = VisitMethod(node.Method);

        if (node.Object is not null)
        {
            call.Instance = VisitCacheParse(node.Object);
        }

        foreach (var argument in node.Arguments)
        {
            call.Arguments.Add(VisitCacheParse(argument));
        }

        return node;
    }

    protected override Expression VisitNew(NewExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var newExpression = NewNode.Wrap(Current, Current.Graph);

        newExpression.Type = VisitType(node.Type);

        return node;
    }

    protected override Expression VisitNewArray(NewArrayExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        NewArrayNode newArray;
        if (node.NodeType == ExpressionType.NewArrayBounds)
        {
            newArray = NewArrayBoundsNode.Wrap(Current, Current.Graph);
        }
        else
        {
            newArray = NewArrayInitNode.Wrap(Current, Current.Graph);
        }

        var elementType = node.Type.GetElementType();
        if (elementType is null)
        {
            throw new NotSupportedException("Arrays without an element type are not supported.");
        }

        newArray.Type = VisitType(elementType);

        foreach (var expression in node.Expressions)
        {
            newArray.Expressions.Add(VisitCacheParse(expression));
        }

        return node;
    }

    protected override Expression VisitParameter(ParameterExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var parameter = ParameterNode.Wrap(Current, Current.Graph);

        parameter.Type = VisitType(node.Type);

        if (node.Name is not null)
        {
            parameter.Name = node.Name;
        }

        return node;
    }

    protected override Expression VisitRuntimeVariables(RuntimeVariablesExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var runtimeVariables = RuntimeVariablesNode.Wrap(Current, Current.Graph);

        foreach (var variable in node.Variables)
        {
            runtimeVariables.Variables.Add(ParameterNode.Wrap(VisitCache(variable), Current.Graph));
        }

        return node;
    }

    protected override Expression VisitTypeBinary(TypeBinaryExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var typeBinary = TypeBinaryNode.Wrap(Current, Current.Graph);

        typeBinary.ExpressionTypeNode = VisitExpressionType(node.NodeType);
        typeBinary.ExpressionNode = VisitCacheParse(node.Expression);
        typeBinary.Type = VisitType(node.TypeOperand);

        return node;
    }

    protected override Expression VisitUnary(UnaryExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node.NodeType == ExpressionType.Throw)
        {
            if (node.Operand is null && node.Type == typeof(void))
            {
                _ = RethrowNode.Wrap(Current, Current.Graph);
            }

            var @throw = ThrowNode.Wrap(Current, Current.Graph);

            if (node.Operand is Expression value)
            {
                @throw.Value = VisitCacheParse(value);
            }

            if (node.Type is Type type)
            {
                @throw.Type = VisitType(type);
            }
        }
        else
        {
            var unary = UnaryNode.Create(Current, node.NodeType);

            unary.Type = VisitType(node.Type);

            unary.Operand = VisitCacheParse(node.Operand);

            if (node.Method is MethodInfo method)
            {
                unary.Method = VisitMethod(method);
            }
        }

        return node;
    }

    private ExpressionNode VisitCacheParse(Expression node) => ExpressionNode.Choose(VisitCache(node))!;

    private GraphWrapperNode VisitCache(Expression node) => this[Visit(node)!];

    private ArgumentInfoNode VisitArgumentInfo(string argument)
    {
        using (Wrap(argument))
        {
            var argumentInfo = ArgumentInfoNode.Wrap(Current, Current.Graph);

            if (argument.Length > 0)
            {
                argumentInfo.Name = argument;
            }

            return argumentInfo;
        }
    }

    private BinderNode VisitBinder(CallSiteBinder callSiteBinder)
    {
        using (Wrap(callSiteBinder))
        {
            switch (callSiteBinder)
            {
                case InvokeMemberBinder invokeMember:
                    var invokeMemberBinder = InvokeMemberNode.Wrap(Current, Current.Graph);

                    invokeMemberBinder.Name = invokeMember.Name;

                    // Object member is invoked on
                    invokeMemberBinder.Arguments.Add(ArgumentInfoNode.Wrap(this[VisitArgumentInfo(string.Empty)], Current.Graph));

                    foreach (var argument in invokeMember.CallInfo.ArgumentNames)
                    {
                        invokeMemberBinder.Arguments.Add(ArgumentInfoNode.Wrap(this[VisitArgumentInfo(argument)], Current.Graph));
                    }

                    return invokeMemberBinder;

                case BinaryOperationBinder binaryOperation:
                    var binaryOperationBinder = BinaryOperationNode.Wrap(Current, Current.Graph);

                    binaryOperationBinder.ExpressionTypeNode = VisitExpressionType(binaryOperation.Operation);

                    // Left operand
                    binaryOperationBinder.Arguments.Add(ArgumentInfoNode.Wrap(this[VisitArgumentInfo(string.Empty)], Current.Graph));

                    // Right operand
                    binaryOperationBinder.Arguments.Add(ArgumentInfoNode.Wrap(this[VisitArgumentInfo(string.Empty)], Current.Graph));

                    return binaryOperationBinder;

                case var unknown:
                    throw new GraphEngineException($"Unknown binder {unknown}");
            }
        }
    }

    private ExpressionTypeNode VisitExpressionType(ExpressionType expressionType)
    {
        using (Wrap(expressionType))
        {
            return ExpressionTypeNode.Create(expressionType, node.Graph);
        }
    }

    private MemberNode VisitMember(MemberInfo member)
    {
        if (member.DeclaringType is null)
        {
            throw new NotSupportedException("Global members are not supported.");
        }

        using (Wrap(member))
        {
            var memberNode = MemberNode.Wrap(Current, Current.Graph);

            memberNode.Type = VisitType(member.DeclaringType);
            memberNode.Name = member.Name;

            return memberNode;
        }
    }

    private MethodNode VisitMethod(MethodInfo method)
    {
        if (method.DeclaringType is null)
        {
            throw new NotSupportedException("Global methods are not supported.");
        }

        using (Wrap(method))
        {
            var methodNode = MethodNode.Wrap(Current, Current.Graph);

            methodNode.Type = VisitType(method.DeclaringType);
            methodNode.Name = method.Name;

            foreach (var type in method.GetGenericArguments())
            {
                methodNode.TypeArguments.Add(VisitType(type));
            }

            return methodNode;
        }
    }

    private SymbolDocumentNode VisitSymbolDocument(SymbolDocumentInfo document)
    {
        using (Wrap(document))
        {
            var symbolDocument = SymbolDocumentNode.Wrap(Current, Current.Graph);

            symbolDocument.FileName = document.FileName;
            symbolDocument.Language = NullIfEmpty(document.Language);
            symbolDocument.LanguageVendor = NullIfEmpty(document.LanguageVendor);
            symbolDocument.DocumentType = NullIfEmpty(document.DocumentType);

            return symbolDocument;
        }

        static Guid? NullIfEmpty(Guid guid) => guid == Guid.Empty ? (Guid?)null : guid;
    }

    private TypeNode VisitType(Type type)
    {
        using (Wrap(type))
        {
            var t = TypeNode.Wrap(Current, Current.Graph);

            t.Name = $"{type}, {type.Assembly}";

            foreach (var argument in type.GenericTypeArguments)
            {
                t.Arguments.Add(VisitType(argument));
            }

            return t;
        }
    }

    private Wrapper Wrap(object node) => new(this, this[node]);

    private readonly struct Wrapper : IDisposable
    {
        private readonly SerialisingVisitor visitor;

        internal Wrapper(SerialisingVisitor visitor, GraphWrapperNode node)
        {
            this.visitor = visitor;
            this.visitor.path.Push(node);
        }

        void IDisposable.Dispose() => visitor.path.Pop();
    }
}
