using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The health bar of the final fight, at the bottom of the screen.
// The masked men call BossBar.Show() while they fight, and it hides itself when nobody calls it anymore.
public class BossBar : MonoBehaviour
{
    private static BossBar instance;

    private GameObject board;
    private Image fill;
    private TextMeshProUGUI label;
    private float hideTimer;

    public static void Show(EnemyHealth enemy, string enemyName)
    {
        if (instance == null)
        {
            HUD hud = FindAnyObjectByType<HUD>();
            if (hud == null)
            {
                return;
            }
            GameObject go = new GameObject("BossBar", typeof(RectTransform));
            go.transform.SetParent(hud.healthFill.canvas.transform, false);
            go.transform.SetAsFirstSibling(); // behind the pause and win screens
            RectTransform area = go.GetComponent<RectTransform>(); // as big as the screen
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.offsetMin = area.offsetMax = Vector2.zero;
            instance = go.AddComponent<BossBar>();
            instance.Build();
        }

        instance.label.text = enemyName;
        float target = (float)enemy.GetHealth() / enemy.maxHealth;
        instance.fill.fillAmount = Mathf.MoveTowards(instance.fill.fillAmount, target, Time.deltaTime * 1.5f);
        instance.hideTimer = 0.5f;
        instance.board.SetActive(true);
    }

    void Update()
    {
        hideTimer -= Time.deltaTime;
        if (hideTimer <= 0)
        {
            board.SetActive(false);
        }
    }

    void Build()
    {
        Image wood = MakeImage("Board", transform, new Vector2(800, 130), Color.white);
        wood.sprite = Resources.Load<Sprite>("SignBoard"); // the same wooden board as the signs
        wood.type = Image.Type.Sliced;
        wood.pixelsPerUnitMultiplier = 0.35f;
        wood.rectTransform.anchorMin = wood.rectTransform.anchorMax = new Vector2(0.5f, 0);
        wood.rectTransform.anchoredPosition = new Vector2(0, 90);
        board = wood.gameObject;

        Image back = MakeImage("Back", board.transform, new Vector2(690, 26), new Color(0.2f, 0.1f, 0.08f));
        back.rectTransform.anchoredPosition = new Vector2(0, -27);

        fill = MakeImage("Fill", back.transform, new Vector2(682, 18), new Color(0.8f, 0.15f, 0.1f));
        fill.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f)); // Filled needs a picture
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;

        GameObject text = new GameObject("Name", typeof(RectTransform));
        text.transform.SetParent(board.transform, false);
        label = text.AddComponent<TextMeshProUGUI>();
        label.fontSize = 42;
        label.alignment = TextAlignmentOptions.Center;
        label.color = TutorialSign.darkBrown;
        label.rectTransform.sizeDelta = new Vector2(690, 60);
        label.rectTransform.anchoredPosition = new Vector2(0, 11);
    }

    Image MakeImage(string objectName, Transform parent, Vector2 size, Color color)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(parent, false);
        Image image = go.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        image.rectTransform.sizeDelta = size;
        return image;
    }
}
