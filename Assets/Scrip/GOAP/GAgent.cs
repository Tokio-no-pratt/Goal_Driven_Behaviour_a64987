


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SubGoal
{
    public Dictionary<string, int> sgoals;
    public bool remove;

    public SubGoal(string s, int i, bool r)
    {
        sgoals = new Dictionary<string, int>();
        sgoals.Add(s, i);
        remove = r;
    }
}

public class GAgent : MonoBehaviour
{
    public List<GAction> actions = new List<GAction>();

    [System.NonSerialized]
    public Dictionary<SubGoal, int> goals =
        new Dictionary<SubGoal, int>();

    GPlanner planner;
    Queue<GAction> actionQueue;

    public GAction currentAction;
    SubGoal currentGoal;

    bool invoked = false;

    protected virtual void Start()
    {
        GAction[] acts = GetComponents<GAction>();

        foreach (GAction a in acts)
        {
            if (!actions.Contains(a))
                actions.Add(a);
        }
    }

    void CompleteAction()
    {
        if (currentAction == null)
            return;

        currentAction.running = false;
        currentAction.PostPerform();
        invoked = false;
    }

    void LateUpdate()
    {
        if (currentAction != null && currentAction.running)
        {
            if (currentAction.target != null &&
                currentAction.agent != null)
            {
                if (currentAction.agent.hasPath &&
                    currentAction.agent.remainingDistance < 2f)
                {
                    Debug.Log("Distance to Goal: " +
                        currentAction.agent.remainingDistance);

                    if (!invoked)
                    {
                        Invoke("CompleteAction",
                            currentAction.duration);

                        invoked = true;
                    }
                }
            }
        }

        if (planner == null || actionQueue == null)
        {
            planner = new GPlanner();

            var sortedGoals =
                from entry in goals
                orderby entry.Value descending
                select entry;

            foreach (KeyValuePair<SubGoal, int> sg in sortedGoals)
            {
                actionQueue = planner.plan(
                    actions,
                    sg.Key.sgoals,
                    null
                );

                if (actionQueue != null)
                {
                    currentGoal = sg.Key;
                    break;
                }
            }
        }

        if (actionQueue != null && actionQueue.Count == 0)
        {
            if (currentGoal != null && currentGoal.remove)
            {
                goals.Remove(currentGoal);
            }

            planner = null;
            actionQueue = null;
            currentAction = null;
        }

        if (actionQueue != null && actionQueue.Count > 0)
        {
            currentAction = actionQueue.Dequeue();

            if (currentAction.PrePerform())
            {
                if (currentAction.target == null &&
                    currentAction.targetTag != "")
                {
                    currentAction.target =
                        GameObject.FindWithTag(
                            currentAction.targetTag
                        );
                }

                if (currentAction.target != null &&
                    currentAction.agent != null)
                {
                    currentAction.running = true;

                    currentAction.agent.SetDestination(
                        currentAction.target.transform.position
                    );
                }
                else
                {
                    Debug.LogWarning(
                        "Action sem target ou NavMeshAgent!"
                    );

                    actionQueue = null;
                    currentAction = null;
                }
            }
            else
            {
                actionQueue = null;
                currentAction = null;
            }
        }
    }
}

