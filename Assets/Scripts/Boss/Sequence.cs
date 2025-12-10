using System.Collections.Generic;

public class Sequence : BTNode
{
    private List<BTNode> nodes;

    public Sequence(List<BTNode> nodes)
    {
        this.nodes = nodes;
    }

    public override NodeState Evaluate()
    {
        foreach (BTNode node in nodes)
        {
            NodeState state = node.Evaluate();
            if (state == NodeState.Failure)
                return NodeState.Failure;
        }
        return NodeState.Success;
    }
}