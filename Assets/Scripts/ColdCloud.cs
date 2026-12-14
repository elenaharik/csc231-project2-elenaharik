using UnityEngine;

// A cloud of icy air. The ice bomb leaves it.
// If she touches it, the fire on her sword goes out. Without fire, she freezes for a moment.
// The collider on this object must have "Is Trigger" ticked.
public class ColdCloud : MonoBehaviour
{
    public float lifeTime = 3f;
    public float freezeTime = 1f;
    public float radius = 1.3f;     // only for the picture, the collider decides where it works

    private float age;
    private float puffTimer;
    private bool hasTouchedHer;     // one cloud works one time

    void Update()
    {
        age += Time.deltaTime;
        if (age >= lifeTime)
        {
            Destroy(gameObject);
            return;
        }

        // stop making smoke a bit earlier, so the last smoke is gone when the cloud is gone
        puffTimer -= Time.deltaTime;
        if (puffTimer <= 0 && age < lifeTime - 0.5f)
        {
            puffTimer = 0.03f;
            Effects.ColdPuff((Vector2)transform.position + Random.insideUnitCircle * radius * 0.8f);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTouchedHer || !other.CompareTag("Player"))
        {
            return;
        }

        PlayerCold cold = other.GetComponent<PlayerCold>();
        if (cold != null)
        {
            hasTouchedHer = true;
            cold.ColdHit(freezeTime);
        }
    }
}
