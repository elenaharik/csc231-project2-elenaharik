using UnityEngine;
using UnityEngine.InputSystem;

// Sword attack. Press J or left mouse click.
// Hits every enemy inside a small circle in front of the player.
public class PlayerSword : MonoBehaviour
{
    public Transform attackPoint;      // empty child in front of her
    public float attackRange = 0.6f;
    public LayerMask enemyLayer;
    public int damage = 1;
    public int fireDamage = 2;         // against ice enemies, while her sword burns (winter level)

    [Header("Parry")]
    public float parryDistance = 1.3f;    // how close a projectile must be
    public float parryWindow = 0.15f;     // the parry works for this long after she presses attack
    public float missedParryDelay = 0.8f; // after a miss she can't parry for this long (stops button spamming)

    [Header("Timing")]
    public float attackDuration = 0.4f; // how long the attack animation lasts
    public float hitDelay = 0.15f;      // the sword hits a bit after the swing starts
    public float cooldown = 0.45f;      // time before she can attack again

    private PlayerAnimation playerAnim;
    private PlayerMovement movement;
    private float cooldownTimer;
    private float parryTimer;       // above 0 = she is parrying right now
    private float parryDelayTimer;  // above 0 = she missed and has to wait

    void Start()
    {
        playerAnim = GetComponent<PlayerAnimation>();
        movement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        // no attacking while paused or on the win/game over screen
        if (Time.timeScale == 0f)
        {
            return;
        }

        cooldownTimer -= Time.deltaTime;

        bool attackPressed = Keyboard.current.jKey.wasPressedThisFrame
                          || Mouse.current.leftButton.wasPressedThisFrame;

        if (attackPressed && cooldownTimer <= 0 && !movement.isFrozen)
        {
            Swing();
        }

        parryDelayTimer -= Time.deltaTime;
        if (parryTimer > 0)
        {
            parryTimer -= Time.deltaTime;
            ParryProjectiles();
        }
    }

    void Swing()
    {
        cooldownTimer = cooldown;

        // the sword always works, but the parry only if she didn't just miss one
        if (parryDelayTimer <= 0)
        {
            parryTimer = parryWindow;
            parryDelayTimer = missedParryDelay; // a good parry removes this again
        }

        playerAnim.PlayAction("Attack", attackDuration);
        AudioManager.Play(Sound.Swing);
        Invoke("DealDamage", hitDelay);
    }

    void DealDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        // the sword blade glints at the end of the swing
        Effects.Glint(attackPoint.position, 0.8f);

        bool onFire = IsOnFire();
        IceWall lastWall = null;

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                bool burnsIt = onFire && enemy.isIce;
                enemy.TakeDamage(burnsIt ? fireDamage : damage, transform.position);
                if (burnsIt)
                {
                    Effects.Flames(hit.transform.position, 10);
                }

                // a bigger sparkle where the sword hit the enemy
                Effects.Glint(hit.ClosestPoint(attackPoint.position), 1.3f);
            }

            IceWall wall = hit.GetComponentInParent<IceWall>();
            if (wall != null && wall != lastWall) // one swing = one hit
            {
                wall.Hit(onFire, attackPoint.position);
                lastWall = wall;
            }
        }
    }

    // only in the winter level, after touching a campfire
    bool IsOnFire()
    {
        PlayerCold cold = GetComponent<PlayerCold>();
        return cold != null && cold.IsOnFire();
    }

    // a projectile close to her, in front or above, is sent back to its enemy
    void ParryProjectiles()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, parryDistance, enemyLayer);
        foreach (Collider2D hit in hits)
        {
            Parry projectile = hit.GetComponent<Parry>();
            if (projectile != null && !projectile.WasParried() && !IsBehind(projectile.transform.position))
            {
                projectile.SendBack(IsOnFire());

                // hitting the masked men's fire lights her sword (winter level)
                PlayerCold cold = GetComponent<PlayerCold>();
                if (projectile.isFire && cold != null)
                {
                    cold.LightFire();
                }

                parryDelayTimer = 0; // good timing: she can parry again right away
                Effects.Glint(projectile.transform.position, 1.3f);
            }
        }
    }

    // behind her back, and not above her head
    bool IsBehind(Vector2 point)
    {
        float facing = movement.IsFacingRight() ? 1 : -1;
        float inFront = (point.x - transform.position.x) * facing;
        float above = point.y - transform.position.y;
        return inFront < -0.2f && above < Mathf.Abs(inFront);
    }

    // red circle in the Scene view shows how far the sword reaches
    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}
