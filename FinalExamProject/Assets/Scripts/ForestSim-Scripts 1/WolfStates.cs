using UnityEngine;

// Appear: the wolf pops in, picks the nearest deer, and stares at it for a moment.
// The chosen deer freezes in fear; every other deer and fox notices the wolf and flees.
public class AppearState : IAnimalState
{
    float timer;

    public void Enter(Animal a)
    {
        Wolf wolf = (Wolf)a;
        timer = wolf.appearPause;

        wolf.PopIn(0.4f);
        wolf.SetMotion(Animal.Motion.Alert);
        wolf.SetMoving(false);

        wolf.Target = FindNearestDeer(wolf.transform.position);

        if (wolf.Target != null)
        {
            wolf.Face(wolf.Target.transform.position.x - wolf.transform.position.x);
            wolf.Target.MarkAsHunted(wolf.transform);
        }

        foreach (Animal animal in Animal.All)
        {
            if (animal is Prey prey && prey != wolf.Target)
                prey.Alert(wolf.transform);
        }
    }

    public void Tick(Animal a)
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        Wolf wolf = (Wolf)a;
        if (wolf.Target != null) wolf.ChangeState(new ChaseState());
        else wolf.ChangeState(new StillState());      // nothing to hunt
    }

    public void Exit(Animal a) { a.SetMotion(Animal.Motion.Auto); }

    static Deer FindNearestDeer(Vector3 from)
    {
        Deer best = null;
        float bestDist = float.MaxValue;

        foreach (Animal animal in Animal.All)
        {
            if (animal is Deer deer)
            {
                float d = Vector2.Distance(from, deer.transform.position);
                if (d < bestDist) { bestDist = d; best = deer; }
            }
        }
        return best;
    }
}

// Chase: start slowly and accelerate to full speed, running at the deer.
public class ChaseState : IAnimalState
{
    Wolf wolf;
    float speed;

    public void Enter(Animal a)
    {
        wolf = (Wolf)a;
        speed = 0.5f;
        wolf.SetMotion(Animal.Motion.Auto);
        wolf.SetMoving(true);
    }

    public void Tick(Animal a)
    {
        if (wolf.Target == null || !wolf.Target.gameObject.activeInHierarchy)
        {
            wolf.ChangeState(new StillState());
            return;
        }

        Vector3 targetPos = wolf.Target.transform.position;
        float dist = Vector2.Distance(wolf.transform.position, targetPos);

        if (dist <= wolf.pounceDistance)
        {
            wolf.ChangeState(new PounceState());
            return;
        }

        speed = Mathf.MoveTowards(speed, wolf.chaseSpeed, wolf.chaseAcceleration * Time.deltaTime);
        wolf.MoveToward(targetPos, speed);
    }

    public void Exit(Animal a) { }
}

// Pounce: a short leap in an arc that lands next to the deer. The deer dies on landing.
public class PounceState : IAnimalState
{
    Wolf wolf;
    Vector3 start;
    Vector3 end;
    float t;

    public void Enter(Animal a)
    {
        wolf = (Wolf)a;
        t = 0f;

        start = wolf.transform.position;
        Vector3 prey = wolf.Target.transform.position;
        float side = Mathf.Sign(start.x - prey.x);               // land on the wolf's side of the deer
        end = new Vector3(prey.x + side * 0.9f, prey.y, start.z);

        wolf.Face(prey.x - start.x);
        wolf.SetMotion(Animal.Motion.Pounce);
    }

    public void Tick(Animal a)
    {
        t += Time.deltaTime / wolf.pounceDuration;
        float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));

        wolf.transform.position = Vector3.Lerp(start, end, k);
        wolf.MotionT = Mathf.Clamp01(t);

        if (t >= 1f)
        {
            if (wolf.Target != null) wolf.Target.Die();          // death animation starts here
            wolf.ChangeState(new StillState());                  // wolf stays, breathing
        }
    }

    public void Exit(Animal a) { a.SetMotion(Animal.Motion.Auto); }
}
