using UnityEngine;

// Idle: the animal stands still (breathing) for a short random time, then starts wandering.
public class IdleState : IAnimalState
{
    float timer;

    public void Enter(Animal a)
    {
        timer = Random.Range(1f, 3f);
        a.SetMotion(Animal.Motion.Auto);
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
        a.SetMotion(Animal.Motion.Auto);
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

// Alert: the animal has just noticed the wolf. It freezes, looks at it and trembles for a
// split second (a natural reaction time), then bolts.
public class AlertState : IAnimalState
{
    float timer;

    public void Enter(Animal a)
    {
        timer = Random.Range(0.25f, 0.6f);
        a.SetMotion(Animal.Motion.Alert);
        a.SetMoving(false);
        if (a.Threat != null) a.Face(a.Threat.position.x - a.transform.position.x);
    }

    public void Tick(Animal a)
    {
        timer -= Time.deltaTime;
        if (timer <= 0f) a.ChangeState(new FleeState());
    }

    public void Exit(Animal a) { a.SetMotion(Animal.Motion.Auto); }
}

// Fleeing: speed up and run away (along X) from the wolf for a while, then calm down.
public class FleeState : IAnimalState
{
    float timer;
    float dir;
    float speed;

    public void Enter(Animal a)
    {
        timer = a.fleeDuration;
        speed = a.walkSpeed;                       // start at walking pace and accelerate
        a.SetMotion(Animal.Motion.Auto);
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
        speed = Mathf.MoveTowards(speed, a.fleeSpeed, a.acceleration * Time.deltaTime);
        a.MoveX(dir, speed);

        timer -= Time.deltaTime;
        if (timer <= 0f || a.Threat == null) a.ChangeState(new IdleState());
    }

    public void Exit(Animal a) { }
}

// Dying: play the death animation, then deactivate the GameObject.
// With a real Animator that has a "Die" trigger it uses that clip; otherwise the code
// animation topples the animal over and fades it out.
public class DyingState : IAnimalState
{
    float elapsed;

    public void Enter(Animal a)
    {
        elapsed = 0f;
        a.SetMoving(false);
        a.SetMotion(a.HasDeathAnimation ? Animal.Motion.Auto : Animal.Motion.Dead);
        a.PlayDeathAnimation();
    }

    public void Tick(Animal a)
    {
        elapsed += Time.deltaTime;
        a.MotionT = Mathf.Clamp01(elapsed / a.deathDuration);

        if (elapsed >= a.deathDuration)
            a.gameObject.SetActive(false);        // "subsequently deactivated"
    }

    public void Exit(Animal a) { }
}

// Still: does nothing. Used by the hunted deer (frozen with fear until caught)
// and by the wolf once the hunt is over (it just stands and breathes).
public class StillState : IAnimalState
{
    readonly Animal.Motion motion;

    public StillState(Animal.Motion motion = Animal.Motion.Auto)
    {
        this.motion = motion;
    }

    public void Enter(Animal a)
    {
        a.SetMoving(false);
        a.SetMotion(motion);
    }

    public void Tick(Animal a) { }
    public void Exit(Animal a) { }
}
