using UnityEngine;

// A small poison drop. The autumn flyer throws many of these when it explodes.
// It poisons her if it lands on her. It leaves a puddle on the ground. It is too small to parry.
// The collider on this object must have "Is Trigger" ticked.
public class PoisonDrop : MonoBehaviour
{
    public float lifeTime = 6f;
    public LayerMask groundLayer;
    public GameObject puddlePrefab;    // left on the floor when it misses her

    private bool hasBurst; // it can touch two pieces of ground at once, but it must only burst one time

    void Start()
    {
        Destroy(gameObject, lifeTime); // in case it falls off the level
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasBurst)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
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
        hasBurst = true;
        Effects.PoisonSplash(transform.position, 4);
        Destroy(gameObject);
    }
}
