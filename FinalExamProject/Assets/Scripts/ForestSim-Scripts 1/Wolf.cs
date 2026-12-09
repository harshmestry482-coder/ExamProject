using UnityEngine;

// The wolf hunts automatically as soon as it is spawned:
//   Appear (pop in, stare at the deer) -> Chase (accelerate) -> Pounce (leap) -> Still.
// It never deactivates itself: it stays in the forest after the hunt.
public class Wolf : Animal
{
    [Header("Hunting")]
    public float chaseSpeed = 5.5f;
    public float chaseAcceleration = 9f;
    [Tooltip("Distance at which the wolf stops running and leaps.")]
    public float pounceDistance = 2.2f;
    public float pounceDuration = 0.35f;
    [Tooltip("How long the wolf stands and stares before it starts running.")]
    public float appearPause = 1f;

    public Deer Target { get; set; }

    void Start()
    {
        ChangeState(new AppearState());
    }
}
