using UnityEngine;

// Ice spikes that shoot out of the ground. The ice mushroom makes them under the player.
// First the ground cracks (warning), then the spikes come up. They hurt her and freeze her.
// The collider on this object must have "Is Trigger" ticked.
public class IceSpikes : MonoBehaviour
{
    public int damage = 1;
    public float freezeTime = 1f;
    public float warningTime = 0.8f;
    public float stayTime = 1f;
    public Sprite cracksPicture;
    public Sprite spikesPicture;

    private float age;
    private float pieceTimer;
    private bool isUp;
    private SpriteRenderer sr;
    private Collider2D area;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        area = GetComponent<Collider2D>();
        area.enabled = false;
        sr.sprite = cracksPicture;
    }

    // Makes spikes on the floor below this position. Does nothing if there is no floor.
    public static void Create(GameObject spikesPrefab, Vector2 position, LayerMask groundLayer)
    {
        RaycastHit2D floor = Physics2D.Raycast(position, Vector2.down, 6f, groundLayer);
        if (floor)
        {
            Instantiate(spikesPrefab, floor.point, Quaternion.identity);
        }
    }

    void Update()
    {
        age += Time.deltaTime;

        if (age < warningTime)
        {
            // the cracks shake and little pieces of ice jump up
            sr.flipX = Mathf.Sin(age * 40f) > 0;
            pieceTimer -= Time.deltaTime;
            if (pieceTimer <= 0)
            {
                pieceTimer = 0.06f;
                Effects.IceSplash((Vector2)transform.position + Vector2.right * Random.Range(-0.8f, 0.8f), 1);
            }
            return;
        }

        if (!isUp)
        {
            isUp = true;
            sr.flipX = false;
            sr.sprite = spikesPicture;
            area.enabled = true;
            Effects.IceSplash(transform.position, 12);
            AudioManager.Play(Sound.Land);
        }

        // they grow very fast, stay, and then go back into the ground
        float time = age - warningTime;
        float height = Mathf.Clamp01(time / 0.1f);
        if (time > stayTime)
        {
            area.enabled = false;
            height = 1 - (time - stayTime) / 0.25f;
            if (height <= 0)
            {
                Destroy(gameObject);
                return;
            }
        }
        transform.localScale = new Vector3(1, height, 1);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player.IsInvincible())
        {
            return;
        }
        player.TakeDamage(damage, transform.position);

        PlayerCold cold = other.GetComponent<PlayerCold>();
        if (cold != null)
        {
            cold.Freeze(freezeTime);
        }
    }
}
