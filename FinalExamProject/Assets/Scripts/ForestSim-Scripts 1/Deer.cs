using UnityEngine;

// Deer can be hunted: the wolf freezes it, then kills it (death animation, then deactivated).
public class Deer : Prey
{
    // Chosen by the wolf: frozen in fear, staring at the wolf.
    public void MarkAsHunted(Transform wolf)
    {
        Threat = wolf;
        Face(wolf.position.x - transform.position.x);
        ChangeState(new StillState(Motion.Alert));
    }

    public void Die()
    {
        ChangeState(new DyingState());
    }
}
