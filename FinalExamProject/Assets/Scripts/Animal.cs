using UnityEngine;

public abstract class Animal : MonoBehaviour
{
    public float walkSpeed = 1.5f;
    public float fleeSpeed = 4f;
    protected IAnimalState currentState;
    [HideInInspector] public Transform threat;

    public void ChangeState(IAnimalState newState)
    {
        currentState?.Exit(this);
        currentState = newState;
        currentState.Enter(this);
    }

    protected virtual void Update() => currentState?.Tick(this);

    public void Move(Vector2 dir, float speed)
    {
        transform.Translate(dir * speed * Time.deltaTime);
        if (dir.x != 0)
            transform.localScale = new Vector3(Mathf.Sign(dir.x) * Mathf.Abs(transform.localScale.x),
                                               transform.localScale.y, 1);
    }
}