using UnityEngine;

// The bomb that the ice flyer throws. It bursts into a cold cloud (see ColdCloud).
// Parry (see Parry): a normal sword breaks it in the air, a burning sword sends it back as a fireball.
// The collider on this object must have "Is Trigger" ticked.
public class IceBomb : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 6f;
    public LayerMask groundLayer;
    public GameObject cloudPrefab;

    private Parry parry;
    private bool hasBurst; // it can touch two things at once, but it must only burst one time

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
        Instantiate(cloudPrefab, transform.position, Quaternion.identity);
        Effects.IceSplash(transform.position, 12);
        AudioManager.Play(Sound.IceBreak);
        Destroy(gameObject);
    }
}
