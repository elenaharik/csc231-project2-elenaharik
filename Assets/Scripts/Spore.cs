using UnityEngine;

// The poison spore that the autumn mushroom throws.
// It bursts when it touches the player or the ground, and leaves a puddle on the ground.
// She can also parry it with her sword (see Parry).
// The collider on this object must have "Is Trigger" ticked.
public class Spore : MonoBehaviour
{
    public float lifeTime = 4f;
    public LayerMask groundLayer;
    public GameObject puddlePrefab;    // left on the floor when it misses her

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
            PoisonPuddle.Leave(puddlePrefab, transform.position, groundLayer);
            Burst();
        }
    }

    void Burst()
    {
        Effects.PoisonSplash(transform.position, 7);
        Destroy(gameObject);
    }
}
