using UnityEngine;

// Shared behaviour of Deer and Fox: Idle -> Wander loop, and "notice the wolf, then flee".
public abstract class Prey : Animal
{
    protected virtual void Start()
    {
        ChangeState(new IdleState());
    }

    // Called when the wolf appears: look at it (Alert), then run away (Flee).
    public void Alert(Transform predator)
    {
        Threat = predator;
        ChangeState(new AlertState());
    }
}
