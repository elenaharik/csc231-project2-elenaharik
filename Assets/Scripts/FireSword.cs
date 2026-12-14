using System.Collections.Generic;
using UnityEngine;

// Draws the burning sword. PlayerCold adds this to the player.
// FireSword1 and FireSword2 are pictures of only the flames, with the same layout as her own picture.
// We show the same piece of that picture on top of her, so the flames always fit the sword.
public class FireSword : MonoBehaviour
{
    private SpriteRenderer player;
    private SpriteRenderer flames;
    private PlayerCold cold;
    private Texture2D[] pictures;
    private float emberTimer;

    // every piece is cut out only once and then remembered
    private Dictionary<string, Sprite> pieces = new Dictionary<string, Sprite>();

    void Start()
    {
        player = GetComponent<SpriteRenderer>();
        cold = GetComponent<PlayerCold>();
        pictures = new Texture2D[] { Resources.Load<Texture2D>("FireSword1"), Resources.Load<Texture2D>("FireSword2") };

        GameObject go = new GameObject("Flames");
        go.transform.SetParent(transform, false);
        flames = go.AddComponent<SpriteRenderer>();
        flames.sortingOrder = player.sortingOrder + 1;
    }

    // LateUpdate runs after the animation
    void LateUpdate()
    {
        // it blinks when the fire is almost gone
        bool almostGone = cold.GetFire() < 0.2f;
        bool blinkedOff = almostGone && Mathf.Sin(Time.time * 20f) > 0.3f;
        flames.enabled = cold.IsOnFire() && player.enabled && !blinkedOff;
        if (!flames.enabled)
        {
            return;
        }

        int picture = (int)(Time.time * 10f) % 2; // change between the two pictures, so it flickers
        flames.sprite = GetPiece(picture);
        flames.flipX = player.flipX;

        emberTimer -= Time.deltaTime;
        if (emberTimer <= 0)
        {
            emberTimer = 0.12f;
            Vector2 offset = new Vector2(Random.Range(-0.6f, 0.6f), Random.Range(-0.4f, 0.4f));
            Effects.Flames((Vector2)transform.position + offset, 1);
        }
    }

    Sprite GetPiece(int picture)
    {
        string key = player.sprite.name + "-" + picture;
        if (!pieces.ContainsKey(key))
        {
            pieces[key] = Sprite.Create(pictures[picture], player.sprite.rect, new Vector2(0.5f, 0.5f),
                player.sprite.pixelsPerUnit, 0, SpriteMeshType.FullRect);
        }
        return pieces[key];
    }
}
