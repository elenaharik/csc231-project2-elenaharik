using UnityEngine;

// One group of ice spikes. The ice mushroom hits the ground with its head, and a line of them
// runs from its head to the player. She has to jump over the line. They hurt her and freeze her.
// The collider on this object must have "Is Trigger" ticked.
public class IceSpikes : MonoBehaviour
{
    public int damage = 1;
    public float freezeTime = 1f;
    public float stayTime = 0.3f;

    private float waitTime; // the ones further away come up later
    private float size = 1f;
    private float age;
    private bool isUp;
    private SpriteRenderer sr;
    private Collider2D area;

    const float gap = 0.75f;        // distance between two groups
    const float timeBetween = 0.1f; // seconds between two groups (smaller = the line runs faster)

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        area = GetComponent<Collider2D>();
        area.enabled = false;
        sr.enabled = false;
    }

    // Makes a line of spikes on the floor. It stops at a hole or a wall.
    // direction: 1 = right, -1 = left
    public static void CreateLine(GameObject spikesPrefab, Vector2 start, int direction, float length, LayerMask groundLayer)
    {
        int count = Mathf.CeilToInt(length / gap);
        Vector2 position = start;

        for (int i = 0; i < count; i++)
        {
            // look for the floor, so the line can go over small steps
            RaycastHit2D floor = Physics2D.Raycast(position + Vector2.up * 0.6f, Vector2.down, 1.8f, groundLayer);
            if (!floor || floor.distance == 0) // a hole, or inside a wall
            {
                return;
            }
            position = floor.point;

            IceSpikes spikes = Instantiate(spikesPrefab, position, Quaternion.identity).GetComponent<IceSpikes>();
            spikes.waitTime = i * timeBetween;
            spikes.size = Mathf.Min(0.7f + i * 0.08f, 1.1f);           // they get bigger on the way
            spikes.GetComponent<SpriteRenderer>().flipX = direction < 0; // the picture leans to the right

            position.x += direction * gap;
        }
    }

    void Update()
    {
        age += Time.deltaTime;
        float time = age - waitTime;
        if (time < 0)
        {
            return;
        }

        if (!isUp)
        {
            isUp = true;
            sr.enabled = true;
            area.enabled = true;
            Effects.IceSplash(transform.position, 4);
        }

        // they grow very fast, stay, and then go back into the ground
        float height = Mathf.Clamp01(time / 0.08f);
        if (time > stayTime)
        {
            area.enabled = false;
            height = 1 - (time - stayTime) / 0.2f;
            if (height <= 0)
            {
                Destroy(gameObject);
                return;
            }
        }
        transform.localScale = new Vector3(size, size * height, 1);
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
