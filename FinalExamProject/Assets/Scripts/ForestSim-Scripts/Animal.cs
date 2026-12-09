using System.Collections.Generic;
using UnityEngine;

// Base class for every animal. Owns the current state and the shared movement helpers.
public abstract class Animal : MonoBehaviour
{
    // All active animals. Animals add/remove themselves in OnEnable/OnDisable,
    // so a deactivated (dead) deer is automatically gone from this list.
    public static readonly List<Animal> All = new List<Animal>();

    [Header("Movement")]
    public float walkSpeed = 1.5f;
    public float fleeSpeed = 4f;
    [Tooltip("Tick this if the sprite artwork faces LEFT by default.")]
    public bool spriteFacesLeft = false;

    [Header("Timings")]
    public float fleeDuration = 4f;
    public float deathDuration = 1.5f;

    // Walkable range on the X axis. Set by AnimalFactory when the animal is spawned.
    public float MinX { get; private set; } = -9f;
    public float MaxX { get; private set; } = 9f;

    // The predator this animal is running from (set by Prey.Flee).
    public Transform Threat { get; protected set; }

    public SpriteRenderer Sprite { get; private set; }

    static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    static readonly int DieHash = Animator.StringToHash("Die");

    IAnimalState currentState;
    Animator animator;
    readonly HashSet<int> animatorParams = new HashSet<int>();
    Color originalColor = Color.white;

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
        Sprite = GetComponentInChildren<SpriteRenderer>();
        if (Sprite != null) originalColor = Sprite.color;

        // Remember which Animator parameters exist so missing ones never cause errors.
        if (animator != null && animator.runtimeAnimatorController != null)
            foreach (var p in animator.parameters) animatorParams.Add(p.nameHash);
    }

    protected virtual void OnEnable() { All.Add(this); }
    protected virtual void OnDisable() { All.Remove(this); }

    protected virtual void Update()
    {
        currentState?.Tick(this);
    }

    // Depth sorting: animals lower on the screen draw in front, and always in front of the
    // scenery (which all sits at sorting order 0). No manual "Order in Layer" needed.
    void LateUpdate()
    {
        if (Sprite != null)
            Sprite.sortingOrder = 10 + Mathf.RoundToInt(-transform.position.y * 100f);
    }

    public void SetBounds(float minX, float maxX)
    {
        MinX = minX;
        MaxX = maxX;
    }

    public void ChangeState(IAnimalState newState)
    {
        currentState?.Exit(this);
        currentState = newState;
        currentState.Enter(this);
    }

    // ---------- movement helpers ----------

    // Walk along X (dir = -1 left, +1 right), staying inside the forest bounds.
    public void MoveX(float dir, float speed)
    {
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x + dir * speed * Time.deltaTime, MinX, MaxX);
        transform.position = p;
        Face(dir);
    }

    public bool AtEdge(float dir)
    {
        float x = transform.position.x;
        return (dir > 0f && x >= MaxX - 0.01f) || (dir < 0f && x <= MinX + 0.01f);
    }

    // Move in 2D towards a point (used by the wolf).
    public void MoveToward(Vector3 target, float speed)
    {
        target.z = transform.position.z;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        Face(target.x - transform.position.x);
    }

    void Face(float dirX)
    {
        if (Mathf.Abs(dirX) < 0.001f) return;
        float sign = dirX > 0f ? 1f : -1f;
        if (spriteFacesLeft) sign = -sign;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * sign;
        transform.localScale = s;
    }

    // ---------- animation helpers (all optional: work even with no Animator) ----------

    public void SetMoving(bool moving)
    {
        if (animator != null && animatorParams.Contains(IsMovingHash))
            animator.SetBool(IsMovingHash, moving);
    }

    public bool HasDeathAnimation => animator != null && animatorParams.Contains(DieHash);

    public void PlayDeathAnimation()
    {
        if (HasDeathAnimation) animator.SetTrigger(DieHash);
    }

    // Used only when there is no "Die" trigger: tip over and fade out so the death is still visible.
    public void FallbackDeathVisual(float t01)
    {
        t01 = Mathf.Clamp01(t01);
        transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, 90f, t01));
        if (Sprite != null)
        {
            Color c = originalColor;
            c.a = 1f - t01;
            Sprite.color = c;
        }
    }
}
