using UnityEngine;

// Shared behaviour of Deer and Fox: Idle -> Wander loop, and Flee when the wolf appears.
public abstract class Prey : Animal
{
    protected virtual void Start()
    {
        ChangeState(new IdleState());
    }

    public void Flee(Transform predator)
    {
        Threat = predator;
        ChangeState(new FleeState());
    }
}
