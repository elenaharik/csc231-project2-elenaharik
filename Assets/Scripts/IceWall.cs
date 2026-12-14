using TMPro;
using UnityEngine;

// A wall of ice that blocks the way. Only the burning sword can melt it.
// The wall itself is on the "ground" layer. Its child is on the "Enemy" layer, so the sword can hit it.
public class IceWall : MonoBehaviour
{
    public int hitsToMelt = 3;

    private int hits;
    private float shakeTimer;
    private float hintTimer;
    private Vector3 startPosition;
    private TextMeshPro hint;

    void Start()
    {
        startPosition = transform.position;

        // a sign that only shows when she hits the wall without fire
        hint = TutorialSign.MakeWorldText(transform, new Vector3(-2f, 3.2f, 0), "Only fire can melt this ice!", 3.5f);
        TutorialSign.MakeBox(hint);
        hint.gameObject.SetActive(false);
    }

    // the player's sword calls this
    public void Hit(bool withFire, Vector2 point)
    {
        shakeTimer = 0.2f;
        AudioManager.Play(Sound.IceBreak);
        Effects.IceSplash(point, 10);

        if (!withFire)
        {
            hintTimer = 2f;
            return;
        }

        hits++;
        hintTimer = 0;
        Effects.Flames(point, 12);

        // it gets smaller with every hit
        float left = 1f - (float)hits / hitsToMelt;
        transform.localScale = new Vector3(1, 0.4f + 0.6f * left, 1);

        if (hits >= hitsToMelt)
        {
            for (int i = 0; i < 5; i++)
            {
                Effects.IceSplash(startPosition + Vector3.up * i, 8);
            }
            Destroy(gameObject);
        }
    }

    void Update()
    {
        shakeTimer -= Time.deltaTime;
        float shake = shakeTimer > 0 ? Mathf.Sin(Time.time * 80f) * 0.05f : 0;
        transform.position = startPosition + Vector3.right * shake;

        hintTimer -= Time.deltaTime;
        hint.gameObject.SetActive(hintTimer > 0);
    }
}
