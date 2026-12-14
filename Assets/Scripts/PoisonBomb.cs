using UnityEngine;

// The poison bomb that the autumn flyer throws.
// It bursts on the player (it hurts and poisons her) or on the ground (it leaves a puddle).
// She can also parry it with her sword (see Parry).
// The collider on this object must have "Is Trigger" ticked.
public class PoisonBomb : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 6f;
    public LayerMask groundLayer;
    public GameObject puddlePrefab;    // left on the floor when it misses her

    private Parry parry;

    void Awake()
    {
        parry = GetComponent<Parry>();
        Destroy(gameObject, lifeTime); // in case it falls off the level
    }

    void FixedUpdate()
    {
        transform.Rotate(0, 0, 4f); // spins while it flies
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (parry.WasParried())
        {
            return; // now it belongs to her, the Parry script does the rest
        }

        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            PlayerPoison poison = other.GetComponent<PlayerPoison>();

            // no damage or poison during her safe time after a hit
            if (!player.IsInvincible())
            {
                player.TakeDamage(damage, transform.position);
                if (poison != null)
                {
                    poison.StartPoison();
                }
            }
            Burst();
        }
        else if (((1 << other.gameObject.layer) & groundLayer) != 0) // is it on the ground layer?
        {
            PoisonPuddle.Leave(puddlePrefab, transform.position, groundLayer);
            Burst();
        }
    }

    void Burst()
    {
        Effects.PoisonSplash(transform.position, 12);
        AudioManager.Play(Sound.Splash);
        Destroy(gameObject);
    }
}
