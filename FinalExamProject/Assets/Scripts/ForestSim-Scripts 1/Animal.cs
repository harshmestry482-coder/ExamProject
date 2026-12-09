using System.Collections.Generic;
using UnityEngine;

// Base class for every animal. Owns the current state, the shared movement helpers and
// a code-driven ("procedural") animation: idle breathing, walk/run hop and lean, alert
// trembling, wolf pounce and the death fall. No animation clips needed.
public abstract class Animal : MonoBehaviour
{
    // Extra "poses" a state can request. Auto = idle when standing, walk/run when moving.
    public enum Motion { Auto, Alert, Pounce, Dead }

    // All active animals. They add/remove themselves in OnEnable/OnDisable, so a
    // deactivated (dead) deer disappears from this list automatically.
    public static readonly List<Animal> All = new List<Animal>();

    [Header("Movement")]
    public float walkSpeed = 1.5f;
    public float fleeSpeed = 4.5f;
    [Tooltip("How quickly the animal speeds up when it starts running.")]
    public float acceleration = 10f;
    [Tooltip("Tick this if the sprite artwork faces LEFT by default.")]
    public bool spriteFacesLeft = false;

    [Header("Timings")]
    public float fleeDuration = 4f;
    public float deathDuration = 1.6f;

    // Walkable range on the X axis. Set by AnimalFactory when the animal is spawned.
    public float MinX { get; private set; } = -9f;
    public float MaxX { get; private set; } = 9f;

    // The predator this animal is running from.
    public Transform Threat { get; protected set; }

    // 0..1 progress of the current Motion (Pounce / Dead). Set by the states.
    public float MotionT { get; set; }

    // +1 = looking right, -1 = looking left.
    public float Facing { get; private set; } = 1f;

    static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    static readonly int DieHash = Animator.StringToHash("Die");

    IAnimalState currentState;
    Animator animator;
    readonly HashSet<int> animatorParams = new HashSet<int>();

    // The picture. The sprite is moved onto a child called "Visual" so the code animation
    // can squash, hop and rotate it without touching the animal's real position.
    SpriteRenderer bodyRenderer;
    Transform visual;
    Vector3 visualBasePos;
    Vector3 visualBaseScale;
    bool animateVisual;
    Color originalColor = Color.white;

    Motion motion = Motion.Auto;
    float speedThisFrame;
    float smoothSpeed;
    float phase;
    float idlePhase;
    float popDuration;
    float popElapsed;

    protected virtual void Awake()
    {
        // Physics is not needed: movement is done by code. If a Rigidbody2D was added to the
        // prefab, make it kinematic so gravity can't drop the animal through the world.
        if (TryGetComponent(out Rigidbody2D rb))
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
        }

        animator = GetComponent<Animator>();
        if (animator != null && animator.runtimeAnimatorController != null)
            foreach (var p in animator.parameters) animatorParams.Add(p.nameHash);

        SetupVisual();
        Face(1f);
    }

    void SetupVisual()
    {
        SpriteRenderer rootRenderer = GetComponent<SpriteRenderer>();
        bool hasAnimatorController = animator != null && animator.runtimeAnimatorController != null;

        if (rootRenderer != null && !hasAnimatorController)
        {
            GameObject go = new GameObject("Visual");
            visual = go.transform;
            visual.SetParent(transform, false);

            bodyRenderer = go.AddComponent<SpriteRenderer>();
            bodyRenderer.sprite = rootRenderer.sprite;
            bodyRenderer.color = rootRenderer.color;
            bodyRenderer.flipX = rootRenderer.flipX;
            bodyRenderer.flipY = rootRenderer.flipY;
            bodyRenderer.sharedMaterial = rootRenderer.sharedMaterial;
            bodyRenderer.sortingLayerID = rootRenderer.sortingLayerID;
            rootRenderer.enabled = false;
            animateVisual = true;
        }
        else
        {
            // Sprite already lives on a child, or a real Animator drives it: leave it alone.
            bodyRenderer = GetComponentInChildren<SpriteRenderer>();
            visual = bodyRenderer != null ? bodyRenderer.transform : transform;
            animateVisual = false;
        }

        visualBasePos = visual.localPosition;
        visualBaseScale = visual.localScale;
        if (bodyRenderer != null) originalColor = bodyRenderer.color;
    }

    protected virtual void OnEnable() { All.Add(this); }
    protected virtual void OnDisable() { All.Remove(this); }

    protected virtual void Update()
    {
        currentState?.Tick(this);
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
        speedThisFrame = Mathf.Max(speedThisFrame, speed);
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
        speedThisFrame = Mathf.Max(speedThisFrame, speed);
        Face(target.x - transform.position.x);
    }

    // Look left or right.
    public void Face(float dirX)
    {
        if (Mathf.Abs(dirX) < 0.001f) return;
        Facing = dirX > 0f ? 1f : -1f;
        if (bodyRenderer != null)
            bodyRenderer.flipX = spriteFacesLeft ? Facing > 0f : Facing < 0f;
    }

    // ---------- animation helpers ----------

    public void SetMotion(Motion m)
    {
        motion = m;
        MotionT = 0f;
    }

    // Grow from small to full size (used when the wolf appears).
    public void PopIn(float duration)
    {
        popDuration = duration;
        popElapsed = 0f;
    }

    // Optional hooks for a real Animator (bool "IsMoving", trigger "Die"). Safe if missing.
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

    // Runs after all states have moved the animal this frame.
    void LateUpdate()
    {
        if (bodyRenderer == null) return;

        // Depth sorting: lower on the screen = drawn in front, always in front of the scenery.
        bodyRenderer.sortingOrder = 10 + Mathf.RoundToInt(-transform.position.y * 100f);

        if (!animateVisual) { speedThisFrame = 0f; return; }

        float dt = Time.deltaTime;
        smoothSpeed = Mathf.Lerp(smoothSpeed, speedThisFrame, 1f - Mathf.Exp(-12f * dt));
        speedThisFrame = 0f;

        float move = Mathf.Clamp01(smoothSpeed / 0.6f);   // 0 = standing still, 1 = moving
        float run  = Mathf.Clamp01(smoothSpeed / 5f);     // 0 = slow walk,  1 = full sprint
        phase     += dt * Mathf.Lerp(7f, 16f, run);       // faster steps when running
        idlePhase += dt * 2f;

        float hop = 0f, lift = 0f, rot = 0f, sx = 1f, sy = 1f, alpha = 1f;

        // IDLE: slow breathing (tiny stretch up and down).
        float breath = Mathf.Sin(idlePhase) * 0.015f * (1f - move);
        sy += breath;
        sx -= breath * 0.6f;

        // WALK / RUN: hop on every step, sway, lean forward, squash on landing.
        float bounce = Mathf.Abs(Mathf.Sin(phase));
        hop += bounce * Mathf.Lerp(0.03f, 0.13f, run) * move;
        rot += Mathf.Sin(phase) * Mathf.Lerp(2f, 4f, run) * move;
        rot -= Facing * Mathf.Lerp(0f, 9f, run) * move;
        sy  += (bounce - 0.5f) * 0.06f * move;
        sx  -= (bounce - 0.5f) * 0.04f * move;

        switch (motion)
        {
            case Motion.Alert:      // head up, trembling
                sy += 0.05f;
                rot += Mathf.Sin(Time.time * 45f) * 1.2f;
                break;

            case Motion.Pounce:     // leap in an arc
            {
                float arc = Mathf.Sin(MotionT * Mathf.PI);
                hop += arc * 0.9f;
                rot -= Facing * arc * 22f;
                sx += arc * 0.08f;
                sy -= arc * 0.05f;
                break;
            }

            case Motion.Dead:       // topple over, lie on the ground, then fade out
            {
                float fall = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(MotionT / 0.5f));
                float width = bodyRenderer.sprite != null ? bodyRenderer.sprite.bounds.size.x * visualBaseScale.x : 1f;
                hop = 0f;
                sx = 1f; sy = 1f;
                rot = Facing * 90f * fall;
                lift = width * 0.5f * fall;
                alpha = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((MotionT - 0.6f) / 0.4f));
                break;
            }
        }

        // POP-IN: grow from small to full size.
        if (popElapsed < popDuration)
        {
            popElapsed += dt;
            float k = Mathf.SmoothStep(0.2f, 1f, Mathf.Clamp01(popElapsed / popDuration));
            sx *= k;
            sy *= k;
        }

        visual.localPosition = visualBasePos + new Vector3(0f, hop + lift, 0f);
        visual.localRotation = Quaternion.Euler(0f, 0f, rot);
        visual.localScale = new Vector3(visualBaseScale.x * sx, visualBaseScale.y * sy, visualBaseScale.z);

        Color c = originalColor;
        c.a = originalColor.a * alpha;
        bodyRenderer.color = c;
    }
}
