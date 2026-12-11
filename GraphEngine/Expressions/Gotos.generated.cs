// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Goto(GraphWrapperNode node) : BaseGoto(node, Vocabulary.Goto)
{
    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Goto;
}

public class Return(GraphWrapperNode node) : BaseGoto(node, Vocabulary.Return)
{
    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Return;
}

public class Break(GraphWrapperNode node) : BaseGoto(node, Vocabulary.Break)
{
    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Break;
}

public class Continue(GraphWrapperNode node) : BaseGoto(node, Vocabulary.Continue)
{
    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Continue;
}
