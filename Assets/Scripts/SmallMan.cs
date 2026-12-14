using UnityEngine;

// Final fight, part 2: the small man alone, angry about his friend.
// He repeats: throw fire a few times -> jump at her -> rest (now she can hit him with the sword).
// While he rides on the big man he is hidden, because the big man's picture already shows both.
// Needs: Rigidbody2D, EnemyHealth, Animator (Idle, Walk, Throw, Jump, Die)
public class SmallMan : MonoBehaviour
{
    public GameObject firePrefab;
    public string barName = "The Last Masked Man";
    public LayerMask groundLayer;

    [Header("Fire")]
    public int throws = 3;               // how many times he throws before he jumps
    public float throwTime = 0.75f;
    public float throwReleaseTime = 0.45f;
    public float fireFlightTime = 0.9f;
    public Vector2 hand = new Vector2(0.6f, 1.2f);

    [Header("Jump")]
    public int damage = 1;
    public float jumpTime = 0.9f;        // seconds in the air
    public float jumpHitDistance = 1.1f; // she gets hurt when he is this close
    public float maxJumpDistance = 8f;

    [Header("Rest")]
    public float restTime = 1.6f;
    public float seeDistance = 14f;

    private string state = "Hidden";     // Hidden, Throw, Jump or Rest
    private float stateTimer;
    private int throwsLeft;
    private bool didThrow;
    private bool hasHitHer;
    private int direction = -1;
    private string currentAnimation;

    private Rigidbody2D rb;
    private Animator anim;
    private EnemyHealth health;
    private SpriteRenderer sr;
    private Collider2D body;
    private Transform player;
    private PlayerHealth playerHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        health = GetComponent<EnemyHealth>();
        sr = GetComponent<SpriteRenderer>();
        body = GetComponent<Collider2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<PlayerHealth>();
        SetHidden(true);
    }

    void SetHidden(bool hidden)
    {
        sr.enabled = !hidden;
        body.enabled = !hidden;
        rb.simulated = !hidden;
    }

    // the big man calls this when he dies
    public void JumpOff(Vector2 bigManPosition, int bigManDirection)
    {
        transform.position = bigManPosition + Vector2.up * 1.2f;
        SetHidden(false);

        // he jumps backwards, away from her
        direction = bigManDirection;
        StartJump(transform.position.x - direction * 4f);
        hasHitHer = true; // this first jump doesn't hurt
    }

    void FixedUpdate()
    {
        if (state == "Hidden" || health.IsDead())
        {
            return;
        }

        BossBar.Show(health, barName);
        stateTimer += Time.fixedDeltaTime;

        if (state == "Jump")
        {
            TryHitHer();
            // landed?
            bool isFalling = rb.linearVelocity.y <= 0.1f;
            bool landed = stateTimer > 0.3f && isFalling && OnGround();
            if (landed || stateTimer > 3f)
            {
                Effects.Dust(transform.position, 10, 0.4f, 1.5f);
                AudioManager.Play(Sound.Land);
                state = "Rest";
                stateTimer = 0;
            }
            return;
        }

        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        bool canFight = !playerHealth.IsDead() && Mathf.Abs(player.position.x - transform.position.x) < seeDistance;
        if (!canFight)
        {
            state = "Rest";
            stateTimer = 0;
            Play("Idle");
            return;
        }

        if (state == "Rest")
        {
            Play("Idle");
            if (stateTimer >= restTime)
            {
                // with less than half health he throws one more time
                bool isAngry = health.GetHealth() <= health.maxHealth / 2;
                throwsLeft = isAngry ? throws + 1 : throws;
                StartThrow();
            }
        }
        else if (state == "Throw")
        {
            if (!didThrow && stateTimer >= throwReleaseTime)
            {
                didThrow = true;
                Vector2 from = (Vector2)transform.position + new Vector2(hand.x * direction, hand.y);
                MaskFire.Throw(firePrefab, health, from, player.position, Parry.TrickTime(fireFlightTime, 0.4f));
            }
            if (stateTimer >= throwTime)
            {
                throwsLeft--;
                if (throwsLeft > 0)
                {
                    StartThrow();
                }
                else
                {
                    TurnToPlayer();
                    StartJump(player.position.x);
                }
            }
        }
    }

    void StartThrow()
    {
        TurnToPlayer();
        state = "Throw";
        stateTimer = 0;
        didThrow = false;
        currentAnimation = ""; // play it from the beginning every time
        Play("Throw");
    }

    void StartJump(float targetX)
    {
        state = "Jump";
        stateTimer = 0;
        hasHitHer = false;
        Play("Jump");

        float distance = Mathf.Clamp(targetX - transform.position.x, -maxJumpDistance, maxJumpDistance);

        // don't jump into a hole: if there is no floor where he would land, he jumps straight up
        Vector2 landing = new Vector2(transform.position.x + distance, transform.position.y + 1f);
        if (!Physics2D.Raycast(landing, Vector2.down, 4f, groundLayer))
        {
            distance = 0;
        }

        // up speed: he must be back on the ground after jumpTime
        float gravity = -Physics2D.gravity.y * rb.gravityScale;
        rb.linearVelocity = new Vector2(distance / jumpTime, gravity * jumpTime / 2f);
    }

    void TryHitHer()
    {
        if (!hasHitHer && Vector2.Distance(player.position, transform.position + Vector3.up * 0.8f) < jumpHitDistance)
        {
            hasHitHer = true;
            playerHealth.TakeDamage(damage, transform.position);
        }
    }

    bool OnGround()
    {
        return Physics2D.Raycast((Vector2)transform.position + Vector2.up * 0.2f, Vector2.down, 0.4f, groundLayer);
    }

    void TurnToPlayer()
    {
        direction = player.position.x > transform.position.x ? 1 : -1;
        // the picture faces left
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * -direction;
        transform.localScale = scale;
    }

    void Play(string animation)
    {
        if (animation != currentAnimation)
        {
            currentAnimation = animation;
            anim.Play(animation, 0, 0f);
        }
    }
}
