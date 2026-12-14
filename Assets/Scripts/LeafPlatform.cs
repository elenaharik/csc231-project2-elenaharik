using System.Collections;
using UnityEngine;

// A platform made of leaves that can't hold her for long:
// she lands on it -> it shakes -> it breaks -> after a while it grows back.
// Needs: a SpriteRenderer, and a BoxCollider2D on the ground layer.
public class LeafPlatform : MonoBehaviour
{
    public float shakeTime = 0.8f;      // warning before it breaks
    public float respawnTime = 3f;      // seconds until it grows back
    public float shakeAmount = 0.05f;

    private BoxCollider2D box;
    private SpriteRenderer sr;          // the copy of the picture that shakes
    private Transform picture;
    private Collider2D player;
    private Bounds area;                // the space it needs to grow back
    private bool isBreaking;

    void Start()
    {
        box = GetComponent<BoxCollider2D>();
        area = box.bounds;
        MakePicture();
    }

    // Copies the picture to its own object and hides the original.
    // Then only the picture shakes, and she doesn't shake with it.
    void MakePicture()
    {
        SpriteRenderer original = GetComponent<SpriteRenderer>();

        picture = new GameObject("Picture").transform;
        picture.SetParent(transform, false);

        sr = picture.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = original.sprite;
        sr.color = original.color;
        sr.flipX = original.flipX;
        sr.sortingOrder = original.sortingOrder;
        sr.sharedMaterial = original.sharedMaterial;

        original.enabled = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        StartBreaking(collision);
    }

    // also checked while she stays on it, in case she walks onto it from the side
    void OnCollisionStay2D(Collision2D collision)
    {
        StartBreaking(collision);
    }

    void StartBreaking(Collision2D collision)
    {
        if (isBreaking || !collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        // only when she stands on top, not when she bumps her head or touches the side
        bool isOnTop = collision.collider.bounds.min.y > area.max.y - 0.1f;
        if (isOnTop)
        {
            player = collision.collider;
            StartCoroutine(BreakAndGrowBack());
        }
    }

    IEnumerator BreakAndGrowBack()
    {
        isBreaking = true;

        // 1. shake and drop a few leaves as a warning
        float timer = 0;
        float leafTimer = 0;
        while (timer < shakeTime)
        {
            timer += Time.deltaTime;
            leafTimer -= Time.deltaTime;
            if (leafTimer <= 0)
            {
                leafTimer = 0.15f;
                Effects.Leaves(area.center, area.extents.x, 1);
            }
            picture.localPosition = Random.insideUnitCircle * shakeAmount;
            yield return null; // wait for the next frame
        }
        picture.localPosition = Vector3.zero;

        // 2. break
        box.enabled = false;
        sr.enabled = false;
        Effects.Leaves(area.center, area.extents.x, 14);
        AudioManager.Play(Sound.Land);
        yield return new WaitForSeconds(respawnTime);

        // 3. don't grow back on top of her
        while (player != null && player.bounds.Intersects(area))
        {
            yield return null;
        }

        // 4. grow back
        box.enabled = true;
        sr.enabled = true;
        isBreaking = false;
        for (float size = 0.3f; size < 1f; size += Time.deltaTime * 4f)
        {
            picture.localScale = new Vector3(size, size, 1);
            yield return null;
        }
        picture.localScale = Vector3.one;
    }
}
