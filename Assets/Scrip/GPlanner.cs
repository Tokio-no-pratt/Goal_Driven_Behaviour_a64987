

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Node
{
    public Node parent;
    public float cost;
    public Dictionary<string, int> state;
    public GAction action;

    public Node(Node parent, float cost,
        Dictionary<string, int> allstates, GAction action)
    {
        this.parent = parent;
        this.cost = cost;
        this.state = new Dictionary<string, int>(allstates);
        this.action = action;
    }
}

public class GPlanner
{
    public Queue<GAction> plan(
        List<GAction> actions,
        Dictionary<SubGoal, int> goal,
        WorldStates states)
    {
        List<GAction> usableActions = new List<GAction>();

        foreach (GAction a in actions)
        {
            if (a.IsAchievable())
            {
                usableActions.Add(a);
            }
        }

        List<Node> leaves = new List<Node>();

        Node start = new Node(
            null,
            0,
            GWorld.Instance.GetWorld().GetStates(),
            null
        );

        bool success = BuildGraph(
            start,
            leaves,
            usableActions,
            goal
        );

        if (!success)
        {
            Debug.Log("No Plan");
            return null;
        }

        Node cheapest = null;

        foreach (Node leaf in leaves)
        {
            if (cheapest == null)
            {
                cheapest = leaf;
            }
            else
            {
                if (leaf.cost < cheapest.cost)
                {
                    cheapest = leaf;
                }
            }
        }

        List<GAction> result = new List<GAction>();

        Node n = cheapest;

        while (n != null)
        {
            if (n.action != null)
            {
                result.Insert(0, n.action);
            }

            n = n.parent;
        }

        Queue<GAction> queue = new Queue<GAction>();

        foreach (GAction a in result)
        {
            queue.Enqueue(a);
        }

        Debug.Log("The Plan is:");

        foreach (GAction a in queue)
        {
            Debug.Log("Q: " + a.actionName);
        }

        return queue;
    }

    private bool BuildGraph(
        Node parent,
        List<Node> leaves,
        List<GAction> usableActions,
        Dictionary<SubGoal, int> goal)
    {
        bool foundPath = false;

        foreach (GAction action in usableActions)
        {
            if (InState(action.preconditions, parent.state))
            {
                Dictionary<string, int> currentState =
                    new Dictionary<string, int>(parent.state);

                foreach (KeyValuePair<string, int> effect in action.effects)
                {
                    currentState[effect.Key] = effect.Value;
                }

                Node node = new Node(
                    parent,
                    parent.cost + action.cost,
                    currentState,
                    action
                );

                if (GoalAchieved(goal, currentState))
                {
                    leaves.Add(node);
                    foundPath = true;
                }
                else
                {
                    List<GAction> subset =
                        new List<GAction>(usableActions);

                    subset.Remove(action);

                    if (BuildGraph(node, leaves, subset, goal))
                    {
                        foundPath = true;
                    }
                }
            }
        }

        return foundPath;
    }

    private bool InState(
        Dictionary<string, int> test,
        Dictionary<string, int> state)
    {
        foreach (KeyValuePair<string, int> condition in test)
        {
            if (!state.ContainsKey(condition.Key))
            {
                return false;
            }

            if (state[condition.Key] != condition.Value)
            {
                return false;
            }
        }

        return true;
    }

    private bool GoalAchieved(
        Dictionary<SubGoal, int> goal,
        Dictionary<string, int> state)
    {
        foreach (SubGoal subGoal in goal.Keys)
        {
            if (InState(subGoal.sgoals, state))
            {
                return true;
            }
        }

        return false;
    }
}



