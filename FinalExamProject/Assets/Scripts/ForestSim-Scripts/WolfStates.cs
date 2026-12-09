using UnityEngine;

// Chase: on entering, pick the nearest deer, freeze it, make everyone else flee,
// then run at the deer and kill it when close enough.
public class ChaseState : IAnimalState
{
    Wolf wolf;

    public void Enter(Animal a)
    {
        wolf = (Wolf)a;
        wolf.Target = FindNearestDeer(wolf.transform.position);

        if (wolf.Target == null)
        {
            wolf.ChangeState(new StillState());   // nothing to hunt
            return;
        }

        wolf.Target.MarkAsHunted();

        // Every other surviving deer and fox runs away from the wolf.
        foreach (Animal animal in Animal.All)
        {
            if (animal is Prey prey && prey != wolf.Target)
                prey.Flee(wolf.transform);
        }

        wolf.SetMoving(true);
    }

    public void Tick(Animal a)
    {
        if (wolf.Target == null || !wolf.Target.gameObject.activeInHierarchy)
        {
            wolf.ChangeState(new StillState());
            return;
        }

        wolf.MoveToward(wolf.Target.transform.position, wolf.chaseSpeed);

        float dist = Vector2.Distance(wolf.transform.position, wolf.Target.transform.position);
        if (dist <= wolf.catchDistance)
        {
            wolf.Target.Die();
            wolf.ChangeState(new StillState());
        }
    }

    public void Exit(Animal a) { }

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
