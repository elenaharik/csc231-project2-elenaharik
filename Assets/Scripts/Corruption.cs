using UnityEngine;

// Dark smoke that comes off the masked men, because they are corrupted.
// When one of them is defeated, the corruption leaves his body and flies away.
public class Corruption : MonoBehaviour
{
    public float timeBetweenPuffs = 0.07f;
    public float height = 2.2f;      // how tall he is
    public float leaveTime = 1.2f;   // how long the smoke pours out after he is defeated

    private float puffTimer;
    private EnemyHealth health;
    private SpriteRenderer sr;

    void Start()
    {
        health = GetComponent<EnemyHealth>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!sr.enabled) // the small man is hidden while he rides
        {
            return;
        }

        bool isLeaving = health.IsDead();
        if (isLeaving)
        {
            leaveTime -= Time.deltaTime;
            if (leaveTime <= 0)
            {
                return;
            }
        }

        puffTimer -= Time.deltaTime;
        if (puffTimer <= 0)
        {
            puffTimer = isLeaving ? timeBetweenPuffs / 3f : timeBetweenPuffs;

            // somewhere on his body
            Vector2 position = (Vector2)transform.position + new Vector2(Random.Range(-0.6f, 0.6f), Random.Range(0.2f, height));
            Effects.CorruptSmoke(position, isLeaving ? 4f : 1f);
        }
    }
}
