using UnityEngine;

// Dark purple stars that fly up from the masked men, because they are corrupted.
// When one of them is defeated, the corruption leaves his body and flies away.
public class Corruption : MonoBehaviour
{
    public float timeBetweenStars = 0.04f;
    public float height = 2.2f;      // how tall he is
    public float leaveTime = 1.2f;   // how long the stars pour out after he is defeated

    private float starTimer;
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

        starTimer -= Time.deltaTime;
        if (starTimer <= 0)
        {
            starTimer = isLeaving ? timeBetweenStars / 3f : timeBetweenStars;

            // somewhere on his body
            Vector2 position = (Vector2)transform.position + new Vector2(Random.Range(-0.9f, 0.9f), Random.Range(0.2f, height));
            Effects.CorruptStar(position, isLeaving ? 3f : 1f);
        }
    }
}
