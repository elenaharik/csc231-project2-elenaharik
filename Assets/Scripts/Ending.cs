using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The last cutscene. It plays after the final level.
// The four places are next to each other in this scene. The camera goes from one to the next,
// and the screen turns black in between, so the player doesn't see the jump.
public class Ending : MonoBehaviour
{
    [Header("Screen")]
    public Image black;              // covers the whole screen
    public TMP_Text words;           // at the bottom
    public GameObject skipHint;
    public GameObject theEndScreen;

    [Header("Where the camera goes")]
    public Transform forest;
    public Transform village;
    public Transform shop;
    public Transform forestLater;

    [Header("1 - The forest")]
    public EndingActor[] bodies;     // the two masked men
    public Sprite[] cleanBodies;     // how they look without the corruption
    public EndingActor[] spirits;    // the corruption that flies out of them
    public EndingActor elizabeth;

    [Header("2 - The village")]
    public EndingActor elizabethInVillage;

    [Header("3 - The shop")]
    public EndingActor elizabethInShop;
    public EndingActor man;
    public EndingActor woman;
    public Transform potion;

    [Header("4 - The last masked man")]
    public EndingActor lastMan;
    public Sprite kneeling;
    public Sprite[] cracks;          // the mask breaks, step by step
    public Sprite withoutMask;       // his real face
    public Sprite[] standing;
    public Transform leftHalf;       // the two pieces of the mask
    public Transform rightHalf;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        Time.timeScale = 1f;
        AudioManager.StartMusic();
        theEndScreen.SetActive(false);
        potion.gameObject.SetActive(false);
        leftHalf.gameObject.SetActive(false);
        rightHalf.gameObject.SetActive(false);
        StartCoroutine(Play());
    }

    void Update()
    {
        if (!theEndScreen.activeSelf && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            StopAllCoroutines(); // skip
            TheEnd();
        }
    }

    // the whole story, from top to bottom
    IEnumerator Play()
    {
        yield return Forest();
        yield return Village();
        yield return Shop();
        yield return LastMan();
        TheEnd();
    }

    IEnumerator Forest()
    {
        yield return Open(forest, "The corruption left the forest...");

        yield return new WaitForSeconds(0.5f);

        // the spirits leave the bodies, then they disappear in the sky
        StartCoroutine(FlyAway(spirits[0], bodies[0], cleanBodies[0]));
        yield return new WaitForSeconds(1.2f);
        yield return FlyAway(spirits[1], bodies[1], cleanBodies[1]);

        words.text = "...and Elizabeth could finally go home.";
        yield return new WaitForSeconds(1.5f);
        yield return elizabeth.WalkTo(forest.position.x + 9f, 3f);
        yield return Close();
    }

    IEnumerator Village()
    {
        SetSnow(false);
        StartCoroutine(elizabethInVillage.WalkTo(village.position.x + 11f, 2.6f));
        yield return Open(village, "She came back to her town, with all the herbs she needed.");

        // the camera walks with her
        float time = 0;
        while (time < 6f)
        {
            time += Time.deltaTime;
            MoveCamera(Mathf.Max(village.position.x, Mathf.Min(elizabethInVillage.transform.position.x, village.position.x + 8f)));
            yield return null;
        }
        yield return Close();
    }

    IEnumerator Shop()
    {
        elizabethInShop.LookRight(false);
        yield return Open(shop, "Her little shop opened again.");

        yield return man.WalkTo(elizabethInShop.transform.position.x - 2.5f, 2f);
        yield return new WaitForSeconds(0.5f);
        yield return GivePotion(man);
        StartCoroutine(man.WalkTo(shop.position.x - 11f, 2f));
        yield return new WaitForSeconds(0.6f);

        elizabethInShop.LookRight(true);
        yield return woman.WalkTo(elizabethInShop.transform.position.x + 2.5f, 2f);
        yield return new WaitForSeconds(0.3f);
        yield return GivePotion(woman);
        yield return new WaitForSeconds(1f);
        yield return Close();
    }

    IEnumerator LastMan()
    {
        SetSnow(true);
        yield return Open(forestLater, "And somewhere in the forest...");
        yield return ZoomIn(2.6f, 2.5f);

        lastMan.Show(kneeling);
        yield return new WaitForSeconds(1.2f);

        // the mask cracks...
        foreach (Sprite crack in cracks)
        {
            lastMan.Show(crack);
            AudioManager.Play(Sound.Land);
            yield return new WaitForSeconds(0.7f);
        }

        // ...and falls off
        lastMan.Show(withoutMask);
        AudioManager.Play(Sound.EnemyHit);
        StartCoroutine(FallDown(leftHalf, -1.2f));
        StartCoroutine(FallDown(rightHalf, 1f));
        yield return new WaitForSeconds(1.2f);
        words.text = "...someone woke up.";
        yield return new WaitForSeconds(1.3f);

        // he stands up and looks around
        lastMan.Show(standing);
        yield return new WaitForSeconds(1f);
        lastMan.LookRight(true);
        yield return new WaitForSeconds(1.2f);
        lastMan.LookRight(false);
        yield return new WaitForSeconds(1.5f);
        yield return Close();
    }

    void TheEnd()
    {
        SetAlpha(black, 1f);
        words.text = "";
        skipHint.SetActive(false);
        theEndScreen.SetActive(true);
    }

    // the button calls this
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // ---------- helpers ----------

    // moves the camera to a new place while the screen is black, then shows it
    IEnumerator Open(Transform place, string newWords)
    {
        MoveCamera(place.position.x);
        words.text = newWords;
        yield return FadeBlack(1f, 0f);
    }

    IEnumerator Close()
    {
        yield return FadeBlack(0f, 1f);
    }

    IEnumerator FadeBlack(float from, float to)
    {
        float time = 0;
        while (time < 1f)
        {
            time += Time.deltaTime;
            SetAlpha(black, Mathf.Lerp(from, to, time));
            yield return null;
        }
    }

    // a spirit comes out of a body, slowly floats up and fades away.
    // Purple stars fly up together with it.
    IEnumerator FlyAway(EndingActor spirit, EndingActor body, Sprite cleanBody)
    {
        SpriteRenderer picture = spirit.GetComponent<SpriteRenderer>();
        Vector3 start = spirit.transform.position;

        Stars(start, 25, 1.2f, 0.4f); // a burst of stars when it leaves the body

        float time = 0;
        float starTimer = 0;
        while (time < 4.5f)
        {
            time += Time.deltaTime;
            float progress = time / 4.5f; // 0 -> 1

            // SmoothStep starts slow and ends slow, so nothing jumps
            float up = Mathf.SmoothStep(0, 5f, progress);
            float side = Mathf.Sin(progress * Mathf.PI * 2f) * 0.35f;
            float size = Mathf.SmoothStep(0.5f, 1.4f, progress * 2.5f);
            spirit.transform.position = start + new Vector3(side, up, 0);
            spirit.transform.localScale = Vector3.one * size;

            // it appears in the beginning and fades away at the end
            float appear = Mathf.SmoothStep(0, 1, progress * 5f);
            float fade = Mathf.SmoothStep(1, 0, (progress - 0.7f) / 0.3f);
            SetAlpha(picture, appear * fade);

            // new stars all around it, many times per second
            starTimer -= Time.deltaTime;
            if (starTimer <= 0 && progress < 0.9f)
            {
                starTimer = 0.05f;
                Stars(spirit.transform.position, 3, 1f, 2.4f);
            }

            if (progress > 0.25f)
            {
                body.Show(cleanBody); // the purple is gone
            }
            yield return null;
        }

        spirit.gameObject.SetActive(false);
    }

    // purple stars that fly up, somewhere inside a box (width to both sides, height up)
    void Stars(Vector3 position, int count, float width, float height)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-width, width), Random.Range(0f, height), 0);
            Effects.CorruptStar(position + offset, 2f);
        }
    }

    // snow in the forest, leaves in the town
    void SetSnow(bool isSnowing)
    {
        ForestAmbience ambience = cam.GetComponent<ForestAmbience>();
        ambience.isWinter = isSnowing;
        ambience.maxLeaves = isSnowing ? 90 : 14;
        ambience.leavesPerSecond = isSnowing ? 14f : 1.5f;
    }

    // a piece of the mask jumps to the side, falls and stays on the ground
    IEnumerator FallDown(Transform piece, float sideSpeed)
    {
        piece.gameObject.SetActive(true);
        float ground = lastMan.transform.position.y + 0.15f;
        Vector3 speed = new Vector3(sideSpeed, 2f, 0);

        while (piece.position.y > ground || speed.y > 0)
        {
            speed.y -= 9f * Time.deltaTime; // gravity
            piece.position += speed * Time.deltaTime;
            piece.Rotate(0, 0, -sideSpeed * 120f * Time.deltaTime);
            yield return null;
        }
    }

    // a potion flies from Elizabeth to the customer
    IEnumerator GivePotion(EndingActor customer)
    {
        Vector3 start = elizabethInShop.transform.position + Vector3.up * 0.3f;
        Vector3 end = customer.transform.position;
        potion.gameObject.SetActive(true);

        float time = 0;
        while (time < 0.8f)
        {
            time += Time.deltaTime;
            float progress = time / 0.8f;
            float height = Mathf.Sin(progress * Mathf.PI) * 0.8f; // up and down again
            potion.position = Vector3.Lerp(start, end, progress) + Vector3.up * height;
            yield return null;
        }

        potion.gameObject.SetActive(false);
        AudioManager.Play(Sound.Collect);
        Effects.Glint(end);
    }

    // the camera slowly goes closer. A smaller size = closer
    IEnumerator ZoomIn(float size, float seconds)
    {
        float startSize = cam.orthographicSize;
        Vector3 startPosition = cam.transform.position;
        float down = (startSize - size) * 0.6f; // also go down a bit, so his feet stay on the screen

        float time = 0;
        while (time < seconds)
        {
            time += Time.deltaTime;
            float progress = Mathf.SmoothStep(0, 1, time / seconds);
            cam.orthographicSize = Mathf.Lerp(startSize, size, progress);
            cam.transform.position = startPosition + Vector3.down * down * progress;
            yield return null;
        }
    }

    void MoveCamera(float x)
    {
        cam.transform.position = new Vector3(x, forest.position.y, -10);
    }

    void SetAlpha(Graphic picture, float alpha)
    {
        Color color = picture.color;
        color.a = alpha;
        picture.color = color;
    }

    void SetAlpha(SpriteRenderer picture, float alpha)
    {
        Color color = picture.color;
        color.a = alpha;
        picture.color = color;
    }
}
