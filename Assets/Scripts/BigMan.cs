using UnityEngine;

// Final fight, part 1: the big man walks to her and punches, while the small man on his back throws fire.
// - when she stays far away he charges: he stamps his feet, then runs at her. She must jump over him.
//   After that he is tired for a moment, so she can hit him with the sword.
// - she can parry the fire, then it flies back and hurts them (and lights her sword)
// - when the big man dies, the small man jumps off and fights alone (see SmallMan)
// Needs: Rigidbody2D, EnemyHealth, Animator (RideIdle, RideWalk, RidePunch, RideThrow, Die)
public class BigMan : MonoBehaviour
{
    public SmallMan smallMan;
    public GameObject firePrefab;
    public string barName = "The Masked Men";

    [Header("Moving")]
    public float wakeDistance = 9f;      // the fight starts when she is this close
    public float walkSpeed = 1.6f;
    public LayerMask groundLayer;

    [Header("Punch")]
    public int damage = 1;
    public float punchRange = 1.9f;
    public float punchTime = 0.9f;       // length of the punch animation
    public float punchHitTime = 0.6f;    // when his arm is stretched out
    public float punchRest = 0.8f;

    [Header("Charge")]
    public float chargeEvery = 5f;
    public float readyTime = 0.8f;       // he stamps his feet, this warns her (bigger = easier)
    public float chargeSpeed = 8f;
    public float chargeTime = 1.4f;      // the longest he can run
    public float chargeHitWidth = 0.9f;
    public float chargeHitHeight = 2.6f; // she must be higher than this to jump over him
    public float tiredTime = 1.4f;       // he rests after running (bigger = easier)

    [Header("Fire")]
    public float throwEvery = 2.5f;
    public float throwTime = 0.72f;      // length of the throw animation
    public float throwReleaseTime = 0.48f;
    public float fireFlightTime = 1f;    // seconds until it reaches her (bigger = easier)
    public Vector2 hand = new Vector2(0.6f, 2.4f); // where the fire starts (forward, up)

    private string state = "Wait";       // Wait, Walk, Punch, Throw, Ready, Charge or Tired
    private float stateTimer;
    private float throwTimer = 1f;
    private float restTimer;
    private float chargeTimer = 4f;
    private float dustTimer;
    private bool didAction;              // the punch or the throw already happened
    private int direction = -1;
    private bool isDone;
    private string currentAnimation;

    private Rigidbody2D rb;
    private Animator anim;
    private EnemyHealth health;
    private Collider2D body;
    private Collider2D playerBody;
    private Transform player;
    private PlayerHealth playerHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        health = GetComponent<EnemyHealth>();
        body = GetComponent<Collider2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<PlayerHealth>();
        playerBody = player.GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (isDone)
        {
            return;
        }
        if (health.IsDead())
        {
            isDone = true;
            anim.speed = 1;
            smallMan.JumpOff(transform.position, direction);
            return;
        }

        float distance = Mathf.Abs(player.position.x - transform.position.x);
        bool canFight = !playerHealth.IsDead() && distance < wakeDistance;
        float speed = 0;

        stateTimer += Time.fixedDeltaTime;
        throwTimer -= Time.fixedDeltaTime;
        restTimer -= Time.fixedDeltaTime;
        chargeTimer -= Time.fixedDeltaTime;

        if (state == "Punch")
        {
            if (!didAction && stateTimer >= punchHitTime)
            {
                didAction = true;
                TryPunch();
            }
            if (stateTimer >= punchTime)
            {
                state = "Walk";
                restTimer = punchRest;
            }
        }
        else if (state == "Throw")
        {
            if (!didAction && stateTimer >= throwReleaseTime)
            {
                didAction = true;
                MaskFire.Throw(firePrefab, health, HandPosition(), player.position, fireFlightTime);
            }
            if (stateTimer >= throwTime)
            {
                state = "Walk";
                // with less than half health they throw faster
                bool isAngry = health.GetHealth() <= health.maxHealth / 2;
                throwTimer = isAngry ? throwEvery * 0.5f : throwEvery;
            }
        }
        else if (state == "Ready")
        {
            // he stamps his feet: the walk animation, but faster and without moving
            TurnToPlayer();
            MakeDust();
            if (stateTimer >= readyTime)
            {
                state = "Charge";
                stateTimer = 0;
                AudioManager.Play(Sound.Swing);
                Physics2D.IgnoreCollision(body, playerBody, true); // he runs through her, he doesn't push her
            }
        }
        else if (state == "Charge")
        {
            speed = chargeSpeed; // he can't turn while he runs
            MakeDust();
            TryRunHerOver();

            float passed = (transform.position.x - player.position.x) * direction; // how far he is behind her
            if (stateTimer >= chargeTime || passed > 2.5f || !GroundAhead() || WallAhead())
            {
                speed = 0;
                state = "Tired";
                stateTimer = 0;
                anim.speed = 1;
                Physics2D.IgnoreCollision(body, playerBody, false);
                Play("RideIdle");
            }
        }
        else if (state == "Tired")
        {
            if (stateTimer >= tiredTime)
            {
                state = "Walk";
                bool isAngry = health.GetHealth() <= health.maxHealth / 2;
                chargeTimer = isAngry ? chargeEvery * 0.6f : chargeEvery;
                throwTimer = Mathf.Max(throwTimer, 0.5f); // no surprise throw right after
            }
        }
        else if (!canFight)
        {
            state = "Wait";
            Play("RideIdle");
        }
        else
        {
            state = "Walk";
            BossBar.Show(health, barName);
            TurnToPlayer();

            if (distance < punchRange && restTimer <= 0)
            {
                StartAction("Punch", "RidePunch");
            }
            else if (distance > punchRange * 1.5f && chargeTimer <= 0)
            {
                StartAction("Ready", "RideWalk");
                anim.speed = 2.5f;
            }
            else if (distance > punchRange && throwTimer <= 0)
            {
                StartAction("Throw", "RideThrow");
            }
            else if (distance > punchRange * 0.8f && GroundAhead())
            {
                speed = walkSpeed;
                Play("RideWalk");
            }
            else
            {
                Play("RideIdle");
            }
        }

        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
    }

    void StartAction(string newState, string animation)
    {
        state = newState;
        stateTimer = 0;
        didAction = false;
        Play(animation);
    }

    void TryPunch()
    {
        float forward = (player.position.x - transform.position.x) * direction;
        float up = player.position.y - transform.position.y;
        AudioManager.Play(Sound.Swing);

        // she must be in front of him. Jumping over his arm works too.
        if (forward > -0.3f && forward < punchRange + 0.2f && up < 2.2f)
        {
            playerHealth.TakeDamage(damage, transform.position);
        }
    }

    void TryRunHerOver()
    {
        float sideways = Mathf.Abs(player.position.x - transform.position.x);
        float up = player.position.y - transform.position.y;
        if (!didAction && sideways < chargeHitWidth && up < chargeHitHeight)
        {
            didAction = true;
            playerHealth.TakeDamage(damage, transform.position);
        }
    }

    // dust behind his feet
    void MakeDust()
    {
        dustTimer -= Time.fixedDeltaTime;
        if (dustTimer <= 0)
        {
            dustTimer = 0.12f;
            Effects.Dust(transform.position, 4, 0.5f, 1.2f, 1.2f);
        }
    }

    bool WallAhead()
    {
        return Physics2D.Raycast((Vector2)transform.position + Vector2.up, Vector2.right * direction, 0.9f, groundLayer);
    }

    Vector2 HandPosition()
    {
        return (Vector2)transform.position + new Vector2(hand.x * direction, hand.y);
    }

    bool GroundAhead()
    {
        Vector2 origin = (Vector2)transform.position + new Vector2(direction * 0.9f, 0.5f);
        return Physics2D.Raycast(origin, Vector2.down, 1.5f, groundLayer);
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

    // Scene view: yellow = where the fight starts, red = punch
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + Vector3.up, new Vector3(wakeDistance * 2, 2, 0));
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + Vector3.up, new Vector3(punchRange * 2, 2, 0));
    }
}
