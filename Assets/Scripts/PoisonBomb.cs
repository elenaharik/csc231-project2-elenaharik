using UnityEngine;

// The poison bomb that the autumn flyer throws.
// It bursts on the ground or on the player: it hurts and poisons her.
// She can also parry it with her sword (see Parry).
// The collider on this object must have "Is Trigger" ticked.
public class PoisonBomb : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 6f;
    public LayerMask groundLayer;

    private static readonly Color poisonColor = new Color(0.6f, 0.9f, 0.25f, 0.9f);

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
            Burst();
        }
    }

    void Burst()
    {
        Effects.Dust(transform.position, 14, 0.4f, 2.2f, 1.4f, poisonColor);
        AudioManager.Play(Sound.Land);
        Destroy(gameObject);
    }
}
