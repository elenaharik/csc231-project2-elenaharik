using UnityEngine;

// The purple fire that the masked men throw. She can parry it (see Parry):
// then the corruption is gone, so the fire turns orange and flies back to them.
// The collider on this object must have "Is Trigger" ticked.
public class MaskFire : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 6f;
    public LayerMask groundLayer;

    private Parry parry;
    private bool hasBurst; // it can touch two things at once, but it must only burst one time

    void Awake()
    {
        parry = GetComponent<Parry>();
        Destroy(gameObject, lifeTime); // in case it falls off the level
    }

    // makes a fire and throws it
    public static void Throw(GameObject firePrefab, EnemyHealth thrower, Vector2 from, Vector2 target, float flightTime)
    {
        GameObject fire = Instantiate(firePrefab, from, Quaternion.identity);
        fire.GetComponent<Parry>().Throw(thrower, target, flightTime);
        Effects.Flames(from, 6, true);
    }

    void FixedUpdate()
    {
        if (!parry.WasParried())
        {
            Effects.Flames(transform.position, 1, true); // a trail of purple fire
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasBurst || parry.WasParried())
        {
            return; // after a parry the Parry script does the rest
        }

        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerHealth>().TakeDamage(damage, transform.position);
            Burst();
        }
        else if (((1 << other.gameObject.layer) & groundLayer) != 0) // is it on the ground layer?
        {
            Burst();
        }
    }

    void Burst()
    {
        hasBurst = true;
        Effects.Flames(transform.position, 16, true);
        Destroy(gameObject);
    }
}
