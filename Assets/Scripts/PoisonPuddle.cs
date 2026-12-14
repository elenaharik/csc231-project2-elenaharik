using UnityEngine;

// A poison puddle on the ground. Spores and bombs leave one when they hit the floor.
// Touching it poisons her. It disappears by itself.
// The collider on this object must have "Is Trigger" ticked.
public class PoisonPuddle : MonoBehaviour
{
    public float lifeTime = 5f;
    public float fadeTime = 1f;         // it fades out during the last second

    private float age;
    private float bubbleTimer;
    private SpriteRenderer sr;
    private Collider2D floor;           // what it lies on
    private PlayerPoison playerInside;  // empty when she isn't standing in it

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Makes a puddle on the floor under this position.
    // Does nothing if there is no floor right below (for example on a wall).
    public static void Leave(GameObject puddlePrefab, Vector2 position, LayerMask groundLayer)
    {
        Vector2 start = position + Vector2.up * 0.6f;
        RaycastHit2D floor = Physics2D.Raycast(start, Vector2.down, 1.2f, groundLayer);

        // distance 0 = we started inside a wall
        if (puddlePrefab != null && floor && floor.distance > 0)
        {
            GameObject puddle = Instantiate(puddlePrefab, floor.point, Quaternion.identity);
            puddle.GetComponent<PoisonPuddle>().floor = floor.collider;
        }
    }

    void Update()
    {
        age += Time.deltaTime;
        bool floorIsGone = floor == null || !floor.enabled; // a leaf platform broke under it
        if (age >= lifeTime || floorIsGone)
        {
            Destroy(gameObject);
            return;
        }

        // spreads out quickly at the start
        float width = Mathf.Clamp01(0.4f + age * 4f);
        transform.localScale = new Vector3(width, 1, 1);

        // fades at the end, so she can see it is almost gone
        float alpha = Mathf.Clamp01((lifeTime - age) / fadeTime);
        sr.color = new Color(1, 1, 1, alpha);

        bubbleTimer -= Time.deltaTime;
        if (bubbleTimer <= 0 && alpha == 1)
        {
            bubbleTimer = 0.4f;
            Effects.PoisonBubble((Vector2)transform.position + Vector2.right * Random.Range(-0.5f, 0.5f));
        }

        // poison her again if she stays in it
        if (playerInside != null && !playerInside.IsPoisoned())
        {
            playerInside.StartPoison();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = other.GetComponent<PlayerPoison>();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = null;
        }
    }
}
