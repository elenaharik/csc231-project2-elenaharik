using UnityEngine;

// The poison spore that the autumn mushroom throws.
// It bursts when it touches the player or the ground.
// She can also parry it with her sword (see Parry).
// The collider on this object must have "Is Trigger" ticked.
public class Spore : MonoBehaviour
{
    public float lifeTime = 4f;
    public LayerMask groundLayer;

    private static readonly Color sporeColor = new Color(0.6f, 0.9f, 0.25f, 0.9f);

    private Parry parry;

    void Awake()
    {
        parry = GetComponent<Parry>();
        Destroy(gameObject, lifeTime); // in case it falls off the level
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (parry.WasParried())
        {
            return; // now it belongs to her, the Parry script does the rest
        }

        if (other.CompareTag("Player"))
        {
            // the spore itself doesn't hurt, the poison does
            PlayerPoison poison = other.GetComponent<PlayerPoison>();
            if (poison != null)
            {
                poison.StartPoison();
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
        Effects.Dust(transform.position, 8, 0.2f, 1.5f, 1f, sporeColor);
        Destroy(gameObject);
    }
}
