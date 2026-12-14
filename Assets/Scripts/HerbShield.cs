using UnityEngine;

// What she looks like while a herb protects her from poison:
// a gold line around her body, leaves that fly in a circle around her, and little bubbles going up.
// PlayerPoison adds this script to the player and calls Show().
public class HerbShield : MonoBehaviour
{
    const int LeafCount = 3;

    static readonly Color gold = new Color(1f, 0.82f, 0.3f);

    private SpriteRenderer player;
    private SpriteRenderer[] outline;
    private SpriteRenderer[] leaves;
    private float bubbleTimer;
    private bool isShown;

    void Awake()
    {
        player = GetComponent<SpriteRenderer>();
        MakeOutline();
        MakeLeaves();
        Show(false);
    }

    // The line is 8 gold copies of her picture behind her, each moved a tiny bit in another direction.
    // Only the edges stick out, so it looks like a line around her.
    void MakeOutline()
    {
        // this material paints the whole picture in one color
        Material oneColor = Resources.Load<Material>("OneColor");

        outline = new SpriteRenderer[8];
        for (int i = 0; i < outline.Length; i++)
        {
            float angle = i * 45f * Mathf.Deg2Rad;
            Vector3 direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);

            outline[i] = MakePicture("Outline");
            outline[i].material = oneColor;
            outline[i].transform.localPosition = direction * 0.05f;
        }
    }

    void MakeLeaves()
    {
        leaves = new SpriteRenderer[LeafCount];
        for (int i = 0; i < leaves.Length; i++)
        {
            leaves[i] = MakePicture("Leaf");
            leaves[i].sprite = Resources.Load<Sprite>("HerbLeaf");
        }
    }

    SpriteRenderer MakePicture(string objectName)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(transform, false);
        SpriteRenderer picture = go.AddComponent<SpriteRenderer>();
        picture.sortingLayerID = player.sortingLayerID;
        picture.sortingOrder = player.sortingOrder - 1; // behind her
        return picture;
    }

    public void Show(bool show)
    {
        isShown = show;
        foreach (SpriteRenderer picture in outline)
        {
            picture.enabled = show;
        }
        foreach (SpriteRenderer leaf in leaves)
        {
            leaf.enabled = show;
        }
    }

    // LateUpdate runs after the animation, so the outline always copies the newest picture
    void LateUpdate()
    {
        if (!isShown)
        {
            return;
        }

        // the gold slowly gets stronger and weaker
        Color color = gold;
        color.a = 0.75f + 0.25f * Mathf.Sin(Time.time * 6f);
        foreach (SpriteRenderer picture in outline)
        {
            picture.sprite = player.sprite;
            picture.flipX = player.flipX;
            picture.color = color;
        }

        for (int i = 0; i < leaves.Length; i++)
        {
            MoveLeaf(leaves[i], Time.time * 3.2f + i * 2f * Mathf.PI / leaves.Length);
        }

        bubbleTimer -= Time.deltaTime;
        if (bubbleTimer <= 0)
        {
            bubbleTimer = 0.15f;
            Vector2 offset = new Vector2(Random.Range(-0.5f, 0.5f), Random.Range(-0.8f, 0.3f));
            Effects.HerbBubble((Vector2)transform.position + offset);
        }
    }

    // angle = where the leaf is on its circle. The circle is flat, so it looks like it goes around her.
    void MoveLeaf(SpriteRenderer leaf, float angle)
    {
        bool isInFront = Mathf.Sin(angle) < 0;
        Vector3 offset = new Vector3(Mathf.Cos(angle) * 0.85f, Mathf.Sin(angle) * 0.22f, 0);
        leaf.transform.position = transform.position + offset;

        // smaller and darker when it is behind her
        leaf.sortingOrder = player.sortingOrder + (isInFront ? 13 : -2);
        leaf.transform.localScale = Vector3.one * (isInFront ? 1.3f : 1.05f);
        leaf.color = isInFront ? Color.white : new Color(0.8f, 0.8f, 0.8f);
        leaf.flipX = !isInFront;
    }
}
