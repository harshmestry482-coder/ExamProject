using UnityEngine;

// The wolf hunts automatically as soon as it is spawned (see ChaseState).
public class Wolf : Animal
{
    [Header("Hunting")]
    public float chaseSpeed = 5f;
    public float catchDistance = 0.7f;

    public Deer Target { get; set; }

    void Start()
    {
        ChangeState(new ChaseState());
    }
}
