using UnityEngine;

// Poison on the player: she glows green, bubbles come off her, and she slowly loses health.
// - getting poisoned again only restarts the timer, it doesn't get stronger
// - picking up a herb cures it, and for a while she can't be poisoned again (see HerbShield)
// - it can kill her
public class PlayerPoison : MonoBehaviour
{
    public int ticks = 2;               // how many times it takes health
    public float timeBetweenTicks = 1.5f;
    public Color poisonTint = new Color(0.75f, 1f, 0.6f);

    private float immunityLeft;         // seconds, 0 = not protected
    private HerbShield shield;
    private bool levelHasPoison;

    private int ticksLeft;
    private float tickTimer;
    private float bubbleTimer;
    private PlayerHealth health;
    private SpriteRenderer sr;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        sr = GetComponent<SpriteRenderer>();

        // only Level 2 has poison, in the other levels the shield would only confuse the player
        levelHasPoison = FindAnyObjectByType<BomberAI>() != null && FindAnyObjectByType<Winter>() == null;
        shield = gameObject.AddComponent<HerbShield>();
    }

    // a herb calls this
    public void StartImmunity(float seconds)
    {
        if (levelHasPoison)
        {
            immunityLeft = seconds;
        }
    }

    public bool IsImmune()
    {
        return immunityLeft > 0;
    }

    void UpdateShield()
    {
        if (health.IsDead())
        {
            immunityLeft = 0;
        }

        immunityLeft = Mathf.Max(0, immunityLeft - Time.deltaTime);

        // it blinks during the last 1.5 seconds, so she knows it is almost over
        bool blinkedOff = immunityLeft < 1.5f && Mathf.Sin(Time.time * 25f) > 0;
        shield.Show(immunityLeft > 0 && !blinkedOff);
    }

    // the mushroom, its spores, the bombs and the puddles call this
    public void StartPoison()
    {
        if (health.IsDead() || IsImmune())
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
        UpdateShield();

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

            if (ticksLeft <= 0 || health.IsDead())
            {
                ticksLeft = 0;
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
