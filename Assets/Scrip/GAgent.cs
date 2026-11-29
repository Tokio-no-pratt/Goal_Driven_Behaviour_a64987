
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public abstract class GAgent : MonoBehaviour
{
    public string actionName = "Action";
    public float cost = 1.0f;

    public GameObject target;
    public GameObject targetTag;

    public float duration = 0;

    public WorldState[] preCondition;
    public WorldState[] afterEffects;

    public NavMeshAgent agent;

    [System.NonSerialized]
    public Dictionary<string, int> preconditions =
        new Dictionary<string, int>();

    [System.NonSerialized]
    public Dictionary<string, int> effects =
        new Dictionary<string, int>();

    public WorldStates agentBeliefs;

    public bool running = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        preconditions.Clear();
        effects.Clear();

        if (preCondition != null)
        {
            foreach (WorldState w in preCondition)
            {
                preconditions.Add(w.key, w.value);
            }
        }

        if (afterEffects != null)
        {
            foreach (WorldState w in afterEffects)
            {
                effects.Add(w.key, w.value);
            }
        }
    }

    public bool Achievable()
    {
        return true;
    }

    public bool IsAchievableGiven(
        Dictionary<string, int> conditions)
    {
        foreach (KeyValuePair<string, int> p in preconditions)
        {
            if (!conditions.ContainsKey(p.Key))
                return false;
        }

        return true;
    }

    public abstract bool PrePerform();

    public abstract bool PostPerform();
}


