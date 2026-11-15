using UnityEngine;

// The core verbs: swipe left/right to switch lanes, up to jump, down to slide.
// Lane-switch time is the upgrade players buy with coins (Week 6 Lab A).
public class RunnerPlayer : MonoBehaviour
{
    [Header("Lanes")]
    public float laneX = 1.1f;
    public float baseSwitchTime = 0.22f;      // seconds for a full lane change at Level 0
    public float upgradeBonus = 0.35f;        // each level divides the time by (1 + bonus * level)
    public int maxUpgradeEffect = 6;

    [Header("Jump and slide")]
    public float jumpHeight = 1.3f;           // clears a 0.5 m hurdle, not a 1.6 m block
    public float gravity = 30f;
    public float slideTime = 0.65f;
    public float standHeight = 0.8f;
    public float slideHeight = 0.35f;         // fits under a bar 0.55 m off the ground

    public Transform visual;
    public float HalfWidth = 0.35f;
    public float HalfDepth = 0.4f;

    public int Lane { get; private set; } = -1;   // -1 left, +1 right
    public float Z => transform.position.z;
    public float X => transform.position.x;
    public bool Grounded => y <= 0f && vy <= 0f;
    public bool Sliding => slideLeft > 0f;
    public float Bottom => y;
    public float Top => y + (Sliding ? slideHeight : standHeight);

    public event System.Action LaneChanged, Jumped, Slid;

    float laneSpeed;   // metres per second sideways
    float y, vy, slideLeft;
    bool slideOnLanding;

    void OnEnable()  { TapSwipeInput.Swiped += OnSwipe; }
    void OnDisable() { TapSwipeInput.Swiped -= OnSwipe; }

    public void ApplyUpgradeLevel(int level)
    {
        float t = baseSwitchTime / (1f + upgradeBonus * Mathf.Min(level, maxUpgradeEffect));
        laneSpeed = (2f * laneX) / t;
    }

    public void ResetTo(float z)
    {
        Lane = -1;
        y = vy = slideLeft = 0f;
        slideOnLanding = false;
        transform.position = new Vector3(Lane * laneX, 0f, z);
    }

    void OnSwipe(Vector2 dir)
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State != GameManager.GameState.Playing) return;

        if (Mathf.Abs(dir.y) > Mathf.Abs(dir.x))
        {
            if (dir.y > 0f) Jump(); else Slide();
            return;
        }
        int target = dir.x < 0f ? -1 : 1;
        if (target == Lane) return;
        Lane = target;
        LaneChanged?.Invoke();
    }

    void Jump()
    {
        if (!Grounded) return;
        slideLeft = 0f;
        vy = Mathf.Sqrt(2f * gravity * jumpHeight);
        Jumped?.Invoke();
    }

    void Slide()
    {
        if (!Grounded)
        {
            // Swipe down in the air: drop fast, then slide on landing.
            vy = -Mathf.Sqrt(2f * gravity * jumpHeight) * 1.5f;
            slideOnLanding = true;
            return;
        }
        slideLeft = slideTime;
        Slid?.Invoke();
    }

    public void Step(float dt, float forwardSpeed)
    {
        if (y > 0f || vy > 0f)
        {
            vy -= gravity * dt;
            y += vy * dt;
            if (y <= 0f)
            {
                y = 0f; vy = 0f;
                if (slideOnLanding) { slideOnLanding = false; slideLeft = slideTime; Slid?.Invoke(); }
            }
        }
        if (slideLeft > 0f) slideLeft -= dt;

        var p = transform.position;
        p.x = Mathf.MoveTowards(p.x, Lane * laneX, laneSpeed * dt);
        p.y = y;
        p.z += forwardSpeed * dt;
        transform.position = p;

        if (visual)
        {
            float dx = Lane * laneX - p.x;   // lean into the lane change
            visual.localRotation = Quaternion.Euler(0f, 0f, -dx * 18f);
            if (Sliding)
            {
                visual.localScale = new Vector3(0.9f, slideHeight, 0.9f);
                visual.localPosition = new Vector3(0f, slideHeight * 0.5f, 0f);
            }
            else
            {
                float bob = Grounded ? Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 0.08f : 0f;
                visual.localScale = new Vector3(0.8f, standHeight, 0.8f);
                visual.localPosition = new Vector3(0f, standHeight * 0.5f + 0.05f + bob, 0f);
            }
        }
    }
}
