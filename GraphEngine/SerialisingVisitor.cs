// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class SerialisingVisitor(GraphWrapperNode node) : Linq.ExpressionVisitor()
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

    public override Linq.Expression? Visit(Linq.Expression? node)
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

    protected override Linq.Expression VisitBinary(Linq.BinaryExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node.NodeType == Linq.ExpressionType.ArrayIndex)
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
                if (node.NodeType == Linq.ExpressionType.Equal)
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

                if (node.Conversion is Linq.LambdaExpression lambda)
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

    protected override Linq.Expression VisitBlock(Linq.BlockExpression node)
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

    protected override Linq.Expression VisitConditional(Linq.ConditionalExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        ConditionNode condition;

        if (node.Type == typeof(void))
        {
            if (node.IfFalse is Linq.DefaultExpression defaultExpression && defaultExpression.Type == typeof(void))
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

    protected override Linq.Expression VisitConstant(Linq.ConstantExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var constant = ConstantNode.Wrap(Current, Current.Graph);

        constant.Value = node.Value;

        if (node.Value is null)
        {
            throw new NotSupportedException("Null constants are not supported.");
        }

        if (node.Type != node.Value.GetType())
        {
            constant.Type = VisitType(node.Type);
        }

        return node;
    }

    protected override Linq.Expression VisitDebugInfo(Linq.DebugInfoExpression node)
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

    protected override Linq.Expression VisitDefault(Linq.DefaultExpression node)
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

    protected override Linq.Expression VisitDynamic(Linq.DynamicExpression node)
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

    protected override Linq.ElementInit VisitElementInit(Linq.ElementInit node)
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

    protected override Linq.Expression VisitExtension(Linq.Expression node)
    {
        if (node is Linq.DynamicExpression dynamicExpression)
        {
            return VisitDynamic(dynamicExpression);
        }

        throw new InvalidOperationException($"unknown extension {node}");
    }

    protected override Linq.Expression VisitGoto(Linq.GotoExpression node)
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

    protected override Linq.Expression VisitIndex(Linq.IndexExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node.Indexer is not null)
        {
            var property = PropertyNode.Wrap(Current, Current.Graph);

            property.Expression = node.Object is null ? null : VisitCacheParse(node.Object);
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

    protected override Linq.LabelTarget? VisitLabelTarget(Linq.LabelTarget? node)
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

    protected override Linq.Expression VisitListInit(Linq.ListInitExpression node)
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

    protected override Linq.Expression VisitLambda<T>(Linq.Expression<T> node)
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

    protected override Linq.Expression VisitLoop(Linq.LoopExpression node)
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

    protected override Linq.Expression VisitMember(Linq.MemberExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var memberAccess = node.Member.MemberType switch
        {
            MemberTypes.Field => FieldNode.Wrap(Current, Current.Graph) as MemberAccessNode,
            MemberTypes.Property => PropertyNode.Wrap(Current, Current.Graph) as MemberAccessNode,
            var mt => throw new GraphEngineException($"unknown member type {mt}")
        };

        memberAccess.Name = node.Member.Name;

        if (node.Expression is not null)
        {
            memberAccess.Expression = VisitCacheParse(node.Expression);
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

    protected override Linq.MemberAssignment VisitMemberAssignment(Linq.MemberAssignment node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var bind = BindNode.Wrap(Current, Current.Graph);

        bind.Member = VisitMember(node.Member);
        bind.Expression = VisitCacheParse(node.Expression);

        return node;
    }

    protected override Linq.MemberBinding VisitMemberBinding(Linq.MemberBinding node)
    {
        using (Wrap(node))
        {
            return node switch
            {
                Linq.MemberAssignment binding => VisitMemberAssignment(binding),
                Linq.MemberMemberBinding binding => VisitMemberMemberBinding(binding),
                Linq.MemberListBinding binding => VisitMemberListBinding(binding),
                var n => throw new GraphEngineException($"unknown member binding {n}")
            };
        }
    }

    protected override Linq.Expression VisitMemberInit(Linq.MemberInitExpression node)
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

    protected override Linq.MemberListBinding VisitMemberListBinding(Linq.MemberListBinding node)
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

    protected override Linq.MemberMemberBinding VisitMemberMemberBinding(Linq.MemberMemberBinding node)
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

    protected override Linq.Expression VisitMethodCall(Linq.MethodCallExpression node)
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

    protected override Linq.Expression VisitNew(Linq.NewExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var newExpression = NewNode.Wrap(Current, Current.Graph);

        newExpression.Type = VisitType(node.Type);

        return node;
    }

    protected override Linq.Expression VisitNewArray(Linq.NewArrayExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        NewArrayNode newArray;
        if (node.NodeType == Linq.ExpressionType.NewArrayBounds)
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

    protected override Linq.Expression VisitParameter(Linq.ParameterExpression node)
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

    protected override Linq.Expression VisitRuntimeVariables(Linq.RuntimeVariablesExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var runtimeVariables = RuntimeVariablesNode.Wrap(Current, Current.Graph);

        foreach (var variable in node.Variables)
        {
            runtimeVariables.Variables.Add(ParameterNode.Wrap(VisitCache(variable), Current.Graph));
        }

        return node;
    }

    protected override Linq.Expression VisitTypeBinary(Linq.TypeBinaryExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        var typeBinary = TypeBinaryNode.Wrap(Current, Current.Graph);

        typeBinary.ExpressionType = VisitExpressionType(node.NodeType);
        typeBinary.Expression = VisitCacheParse(node.Expression);
        typeBinary.Type = VisitType(node.TypeOperand);

        return node;
    }

    protected override Linq.Expression VisitUnary(Linq.UnaryExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node.NodeType == Linq.ExpressionType.Throw)
        {
            if (node.Operand is null && node.Type == typeof(void))
            {
                _ = RethrowNode.Wrap(Current, Current.Graph);
            }

            var @throw = ThrowNode.Wrap(Current, Current.Graph);

            if (node.Operand is Linq.Expression value)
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

    private ExpressionNode VisitCacheParse(Linq.Expression node) => ExpressionNode.Choose(VisitCache(node))!;

    private GraphWrapperNode VisitCache(Linq.Expression node) => this[Visit(node)!];

    private ArgumentInfoNode VisitArgumentInfo(string argument)
    {
        using (Wrap(argument))
        {
            return ArgumentInfoNode.Wrap(Current, Current.Graph);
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

                    binaryOperationBinder.ExpressionType = VisitExpressionType(binaryOperation.Operation);

                    // Left operand
                    binaryOperationBinder.Arguments.Add(ArgumentInfoNode.Wrap(this[VisitArgumentInfo(string.Empty)], Current.Graph));

                    // Right operand
                    binaryOperationBinder.Arguments.Add(ArgumentInfoNode.Wrap(this[VisitArgumentInfo(string.Empty)], Current.Graph));

                    return binaryOperationBinder;

                case var unknown:
                    throw new GraphEngineException($"Unkown binder {unknown}");
            }
        }
    }

    private ExpressionTypeNode VisitExpressionType(Linq.ExpressionType expressionType)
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

    private SymbolDocumentNode VisitSymbolDocument(Linq.SymbolDocumentInfo document)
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
