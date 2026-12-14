using UnityEngine;

// Poison on the player: she glows green, bubbles come off her, and she slowly loses health.
// - getting poisoned again only restarts the timer, it doesn't get stronger
// - picking up a herb cures it
// - it stops at 1 health, so poison alone never kills her
public class PlayerPoison : MonoBehaviour
{
    public int ticks = 2;               // how many times it takes health
    public float timeBetweenTicks = 1.5f;
    public Color poisonTint = new Color(0.75f, 1f, 0.6f);

    private int ticksLeft;
    private float tickTimer;
    private float bubbleTimer;
    private PlayerHealth health;
    private SpriteRenderer sr;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        sr = GetComponent<SpriteRenderer>();
    }

    // the mushroom, its spores, the bombs and the puddles call this
    public void StartPoison()
    {
        if (health.IsDead())
        {
            return;
        }
        ticksLeft = ticks;
        tickTimer = timeBetweenTicks;
    }

    // a herb calls this
    public void Cure()
    {
        if (ticksLeft > 0)
        {
            ticksLeft = 0;
            sr.color = Color.white;
        }
    }

    public bool IsPoisoned()
    {
        return ticksLeft > 0;
    }

    void Update()
    {
        if (ticksLeft <= 0)
        {
            return;
        }

        if (health.IsDead())
        {
            Cure();
            return;
        }

        // little green bubbles around her body
        bubbleTimer -= Time.deltaTime;
        if (bubbleTimer <= 0)
        {
            bubbleTimer = 0.2f;
            Vector2 offset = new Vector2(Random.Range(-0.4f, 0.4f), Random.Range(-0.5f, 0.6f));
            Effects.PoisonBubble((Vector2)transform.position + offset);
        }

        tickTimer -= Time.deltaTime;
        if (tickTimer <= 0)
        {
            tickTimer = timeBetweenTicks;
            health.TakePoisonDamage(1);
            ticksLeft--;

            if (ticksLeft <= 0)
            {
                sr.color = Color.white;
            }
        }
    }

    // LateUpdate runs after the red hurt flash, so the two colors don't fight
    void LateUpdate()
    {
        if (ticksLeft > 0 && sr.color != Color.red)
        {
            // the green slowly gets stronger and weaker
            float strength = 0.65f + 0.35f * Mathf.Sin(Time.time * 5f);
            sr.color = Color.Lerp(Color.white, poisonTint, strength);
        }
    }
}
