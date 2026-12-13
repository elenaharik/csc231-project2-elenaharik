using UnityEngine;

// Autumn flyer:
// - stays high in the air, flying left and right around where you place it
// - when the player is close, it follows above her and throws poison bombs
// - the sword can't reach it, so she has to parry its bombs (see Parry)
// Needs: Rigidbody2D (Kinematic), Animator (Fly, SmashStart, Hit, Die), EnemyHealth
public class BomberAI : MonoBehaviour
{
    [Header("Flying")]
    public float flySpeed = 2f;
    public float patrolDistance = 4f;   // never goes further than this from its start
    public float bobHeight = 0.25f;
    public float bobSpeed = 3f;

    [Header("Bombs")]
    public GameObject bombPrefab;
    public float seeRange = 8f;         // how close (left/right) she must be
    public float windUpTime = 0.6f;     // warning before the throw
    public float cooldown = 2f;         // time between bombs
    public float bombFlightTime = 1.3f; // seconds until the bomb reaches her (bigger = easier)

    private Vector2 startPosition;
    private int direction = 1;
    private float cooldownTimer = 1f;
    private float windUpTimer;
    private float bobTimer;
    private bool isWindingUp;
    private string currentState;

    private Rigidbody2D rb;
    private Animator anim;
    private EnemyHealth health;
    private Transform player;
    private PlayerHealth playerHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        health = GetComponent<EnemyHealth>();
        startPosition = transform.position;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }
    }

    void FixedUpdate()
    {
        if (health.IsDead() || health.IsHurt())
        {
            isWindingUp = false;
            currentState = ""; // so the right animation plays again after the Hit
            return;
        }

        float dt = Time.fixedDeltaTime;
        bool seesPlayer = CanSeePlayer();

        // ----- throwing a bomb: stop and wind up first -----
        if (isWindingUp)
        {
            windUpTimer += dt;
            if (windUpTimer >= windUpTime)
            {
                isWindingUp = false;
                cooldownTimer = cooldown;
                ThrowBomb();
            }
            return;
        }

        cooldownTimer -= dt;
        if (seesPlayer && cooldownTimer <= 0)
        {
            isWindingUp = true;
            windUpTimer = 0;
            ChangeState("SmashStart");
            return;
        }

        // ----- flying -----
        Vector2 position = rb.position;
        bobTimer += dt;

        if (seesPlayer)
        {
            // follow her, but stop when almost above her so it doesn't shake left and right
            float distanceX = player.position.x - position.x;
            direction = distanceX > 0 ? 1 : -1;
            if (Mathf.Abs(distanceX) > 1.5f)
            {
                position.x += direction * flySpeed * dt;
            }
        }
        else
        {
            position.x += direction * flySpeed * dt;
            if (position.x >= startPosition.x + patrolDistance)
            {
                direction = -1;
            }
            else if (position.x <= startPosition.x - patrolDistance)
            {
                direction = 1;
            }
        }

        position.x = Mathf.Clamp(position.x, startPosition.x - patrolDistance, startPosition.x + patrolDistance);
        position.y = startPosition.y + Mathf.Sin(bobTimer * bobSpeed) * bobHeight;

        UpdateFacing();
        ChangeState("Fly");
        rb.MovePosition(position);
    }

    bool CanSeePlayer()
    {
        if (player == null || playerHealth.IsDead())
        {
            return false;
        }
        float distanceX = Mathf.Abs(player.position.x - transform.position.x);
        float distanceBelow = transform.position.y - player.position.y;
        return distanceX < seeRange && distanceBelow > 0 && distanceBelow < 10f;
    }

    void ThrowBomb()
    {
        Vector2 start = (Vector2)transform.position + Vector2.down * 0.8f;
        GameObject bomb = Instantiate(bombPrefab, start, Quaternion.identity);

        // Physics: distance = speed * time + 1/2 * gravity * time^2
        // We know the distance and the time, so we solve for the speed.
        Vector2 distance = (Vector2)player.position - start;
        Rigidbody2D bombBody = bomb.GetComponent<Rigidbody2D>();
        Vector2 gravity = Physics2D.gravity * bombBody.gravityScale;
        float t = bombFlightTime;
        bombBody.linearVelocity = (distance - 0.5f * gravity * t * t) / t;

        bomb.GetComponent<Parry>().SetThrower(health); // so a parry sends it back here
    }

    void UpdateFacing()
    {
        // the picture faces left, so flip it when it flies right
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * -direction;
        transform.localScale = scale;
    }

    void ChangeState(string newState)
    {
        if (newState == currentState)
        {
            return;
        }
        anim.Play(newState, 0, 0f);
        currentState = newState;
    }

    // Scene view: green = where it can fly, yellow = how far it sees
    void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? (Vector3)startPosition : transform.position;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(center + Vector3.left * patrolDistance, center + Vector3.right * patrolDistance);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + Vector3.down * 5f, new Vector3(seeRange * 2, 10f, 0));
    }
}
