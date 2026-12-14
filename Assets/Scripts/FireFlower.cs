using UnityEngine;

// A flower of fire that grows in the snow (winter level).
// When she touches it, it warms her and lights her sword, like a campfire, but it doesn't save her progress.
// After that it is only a bud, and it needs some time to grow back.
// The collider on this object must have "Is Trigger" ticked.
public class FireFlower : MonoBehaviour
{
    public Sprite flowerPicture;
    public Sprite budPicture;
    public SpriteRenderer glow;     // the soft light behind the flower
    public float growTime = 20f;    // seconds until it can be used again

    private SpriteRenderer sr;
    private float growTimer;        // above 0 = it is a bud
    private float sparkTimer;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (growTimer > 0)
        {
            growTimer -= Time.deltaTime;
            if (growTimer <= 0)
            {
                sr.sprite = flowerPicture;
                glow.enabled = true;
                Effects.Flames(Head(), 10);
            }
            return;
        }

        // the light gets brighter and darker
        Color color = glow.color;
        color.a = 0.45f + 0.2f * Mathf.Sin(Time.time * 4f);
        glow.color = color;

        // little sparks
        sparkTimer -= Time.deltaTime;
        if (sparkTimer <= 0)
        {
            sparkTimer = 0.35f;
            Effects.Flames(Head(), 1);
        }
    }

    // "Stay" and not "Enter", so it also works when it grows back while she stands here
    void OnTriggerStay2D(Collider2D other)
    {
        if (growTimer > 0 || !other.CompareTag("Player"))
        {
            return;
        }

        PlayerCold cold = other.GetComponent<PlayerCold>();
        if (cold == null || cold.GetFire() > 0.9f) // her fire is still full, so don't waste the flower
        {
            return;
        }

        cold.LightFire();
        AudioManager.Play(Sound.Collect);
        Effects.Flames(Head(), 16);

        growTimer = growTime;
        sr.sprite = budPicture;
        glow.enabled = false;
    }

    // the middle of the flower
    Vector2 Head()
    {
        return (Vector2)transform.position + Vector2.up * 0.65f * transform.localScale.y;
    }
}
