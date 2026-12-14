using UnityEngine;

// Put this on any projectile (spore, bomb...) so she can parry it:
// swinging the sword when it is close sends it back to the enemy that threw it.
// Ice is special: without a burning sword it only breaks in the air and hurts nobody.
// The projectile needs a Rigidbody2D, a collider with "Is Trigger" ticked, and the Enemy layer.
public class Parry : MonoBehaviour
{
    public int damage = 1;              // damage to the enemy when it is sent back
    public float returnSpeed = 12f;
    public int fireDamage = 2;          // damage when she parries it with a burning sword
    public bool isIce;                  // ticked = ice splash, unticked = poison splash
    public bool isFire;                 // ticked = the masked men's fire: it lights her sword
    public Sprite parriedPicture;       // optional: the picture changes to this after the parry (purple fire -> orange fire)

    private EnemyHealth thrower;        // the enemy that threw it
    private bool wasParried;
    private bool isFireball;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // the enemy calls this to throw it at a target
    // flightTime = seconds until it gets there (bigger = slower and higher)
    public void Throw(EnemyHealth enemy, Vector2 target, float flightTime)
    {
        thrower = enemy;

        // Physics: distance = speed * time + 1/2 * gravity * time^2
        // We know the distance and the time, so we solve for the speed.
        Vector2 distance = target - (Vector2)transform.position;
        Vector2 gravity = Physics2D.gravity * rb.gravityScale;
        rb.linearVelocity = (distance - 0.5f * gravity * flightTime * flightTime) / flightTime;
    }

    // Trick throws: sometimes fast, sometimes slow, so she can't learn one rhythm.
    // chance 0 = never, 1 = always
    public static float TrickTime(float normalTime, float chance)
    {
        if (Random.value >= chance)
        {
            return normalTime;
        }
        return Random.value < 0.5f ? normalTime * 0.75f : normalTime * 1.4f;
    }

    // the projectile scripts check this, so a parried projectile can't hurt her anymore
    public bool WasParried()
    {
        return wasParried;
    }

    // the player's sword calls this
    public void SendBack(bool onFire)
    {
        wasParried = true;
        isFireball = isFire;
        if (parriedPicture != null)
        {
            GetComponent<SpriteRenderer>().sprite = parriedPicture;
        }

        // ice without fire: it just breaks
        if (isIce && !onFire)
        {
            Effects.IceSplash(transform.position, 16);
            AudioManager.Play(Sound.IceBreak);
            Destroy(gameObject);
            return;
        }

        // a burning sword turns an ice bomb into a fireball
        if (isIce)
        {
            isFireball = true;
            damage = fireDamage;
            GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Fireball");
        }

        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.up * returnSpeed; // goes straight up if the enemy is already gone
        AudioManager.Play(Sound.EnemyHit);
    }

    void FixedUpdate()
    {
        // after the parry, it always flies toward the enemy that threw it
        if (wasParried && thrower != null && !thrower.IsDead())
        {
            Vector3 middle = thrower.GetComponent<Collider2D>().bounds.center; // the middle of its body
            Vector2 direction = (middle - transform.position).normalized;
            rb.linearVelocity = direction * returnSpeed;
        }

        if (isFireball)
        {
            Effects.Flames(transform.position, 1); // a trail of fire
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!wasParried)
        {
            return;
        }

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage, transform.position);
            if (isFireball)
            {
                Effects.Flames(transform.position, 16);
            }
            else
            {
                Effects.PoisonSplash(transform.position, 10);
            }
            Destroy(gameObject);
        }
    }
}
