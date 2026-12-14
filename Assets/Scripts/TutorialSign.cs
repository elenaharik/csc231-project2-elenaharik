using TMPro;
using UnityEngine;

// A wooden sign with a hint in the level, like "SPACE to jump".
// It fades in when the player comes close and fades out when she walks away.
// Make an empty object, put this script on it, and type the message.
public class TutorialSign : MonoBehaviour
{
    [TextArea] public string message = "SPACE to jump";
    public bool alwaysVisible = true;                  // ticked = permanent sign, unticked = only shows when she is close
    public float showDistance = 4f;                    // how close she must be to see it (when not always visible)
    public float textSize = 3.5f;
    public Vector3 offset = new Vector3(0, 1.5f, 0);   // where the text floats

    private TextMeshPro text;
    private SpriteRenderer box;
    private Transform player;
    private float alpha;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        text = MakeWorldText(transform, offset + Vector3.up * 0.5f, message, textSize); // a bit higher, so the board is above her head
        box = MakeBox(text);
        SetAlpha(0);
    }

    void Update()
    {
        float target = 0;
        if (alwaysVisible)
        {
            target = 1;
        }
        else if (player != null && Vector2.Distance(player.position, transform.position) < showDistance)
        {
            target = 1;
        }

        alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * 3f);
        SetAlpha(alpha);
    }

    void SetAlpha(float a)
    {
        text.alpha = a;
        box.color = new Color(1f, 1f, 1f, a);
    }

    // ---------- helpers (the portal uses these too) ----------

    public static readonly Color darkBrown = new Color(0.25f, 0.13f, 0.07f);

    // text that lives in the level (not on the screen UI)
    public static TextMeshPro MakeWorldText(Transform parent, Vector3 localPosition, string message, float size)
    {
        GameObject go = new GameObject("HintText");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;

        // cancel the parent's scale so the text always has the same size
        Vector3 parentScale = parent.lossyScale;
        go.transform.localScale = new Vector3(1f / Mathf.Abs(parentScale.x), 1f / Mathf.Abs(parentScale.y), 1f);

        TextMeshPro t = go.AddComponent<TextMeshPro>();
        t.text = message;
        t.fontSize = size;
        t.alignment = TextAlignmentOptions.Center;
        t.color = darkBrown;
        t.rectTransform.sizeDelta = new Vector2(6f, 2f); // longer messages go on a second line
        t.sortingOrder = 20; // in front of everything in the level
        return t;
    }

    // wooden board behind the text, the same one as in the menus
    public static SpriteRenderer MakeBox(TextMeshPro t)
    {
        GameObject go = new GameObject("HintBoard");
        go.transform.SetParent(t.transform, false);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Resources.Load<Sprite>("SignBoard"); // the picture in Assets/Resources
        sr.drawMode = SpriteDrawMode.Sliced;             // only the middle stretches, the corners keep their shape
        sr.sortingOrder = 19;                            // just behind the text

        FitBox(t, sr);
        return sr;
    }

    // makes the board big enough for the text (call again when the text changes)
    public static void FitBox(TextMeshPro t, SpriteRenderer box)
    {
        t.ForceMeshUpdate();
        Bounds bounds = t.textBounds;
        box.transform.localPosition = bounds.center;
        box.size = new Vector2(bounds.size.x + 0.9f, bounds.size.y + 0.75f);
    }

    // shows where the sign is in the Scene view
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + offset, 0.3f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 1f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, showDistance);
    }
}
