using UnityEngine;

// Idle: the animal stands still for a short random time, then starts wandering.
public class IdleState : IAnimalState
{
    float timer;

    public void Enter(Animal a)
    {
        timer = Random.Range(1f, 3f);
        a.SetMoving(false);
    }

    public void Tick(Animal a)
    {
        timer -= Time.deltaTime;
        if (timer <= 0f) a.ChangeState(new WanderState());
    }

    public void Exit(Animal a) { }
}

// Wandering: walk randomly LEFT or RIGHT for a short time, then go back to Idle.
public class WanderState : IAnimalState
{
    float timer;
    float dir;

    public void Enter(Animal a)
    {
        timer = Random.Range(1.5f, 3.5f);
        dir = Random.value < 0.5f ? -1f : 1f;
        a.SetMoving(true);
    }

    public void Tick(Animal a)
    {
        if (a.AtEdge(dir)) dir = -dir;            // turn around at the edge of the forest
        a.MoveX(dir, a.walkSpeed);

        timer -= Time.deltaTime;
        if (timer <= 0f) a.ChangeState(new IdleState());
    }

    public void Exit(Animal a) { }
}

// Fleeing: run away (along X) from the wolf for a while, then calm down.
public class FleeState : IAnimalState
{
    float timer;
    float dir;

    public void Enter(Animal a)
    {
        timer = a.fleeDuration;
        a.SetMoving(true);

        if (a.Threat != null)
        {
            float diff = a.transform.position.x - a.Threat.position.x;
            dir = Mathf.Abs(diff) < 0.01f ? (Random.value < 0.5f ? -1f : 1f) : Mathf.Sign(diff);
        }
        else
        {
            dir = Random.value < 0.5f ? -1f : 1f;
        }
    }

    public void Tick(Animal a)
    {
        a.MoveX(dir, a.fleeSpeed);

        timer -= Time.deltaTime;
        if (timer <= 0f || a.Threat == null) a.ChangeState(new IdleState());
    }

    public void Exit(Animal a) { }
}

// Dying: play the death animation, then deactivate the GameObject.
public class DyingState : IAnimalState
{
    float elapsed;

    public void Enter(Animal a)
    {
        elapsed = 0f;
        a.SetMoving(false);
        a.PlayDeathAnimation();
    }

    public void Tick(Animal a)
    {
        elapsed += Time.deltaTime;

        if (!a.HasDeathAnimation)
            a.FallbackDeathVisual(elapsed / a.deathDuration);

        if (elapsed >= a.deathDuration)
            a.gameObject.SetActive(false);        // "subsequently deactivated"
    }

    public void Exit(Animal a) { }
}

// Still: does nothing. Used by the hunted deer (frozen with fear until caught)
// and by the wolf once the hunt is over.
public class StillState : IAnimalState
{
    public void Enter(Animal a) { a.SetMoving(false); }
    public void Tick(Animal a) { }
    public void Exit(Animal a) { }
}
