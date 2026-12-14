using UnityEngine;
using UnityEngine.UI;

// Fills the two empty bars next to the health orb in the winter level:
// blue = how cold she is, yellow = how long her sword still burns.
// PlayerCold adds this to the player.
public class ColdBars : MonoBehaviour
{
    private PlayerCold cold;
    private Image coldBar;
    private Image fireBar;

    void Start()
    {
        cold = GetComponent<PlayerCold>();

        HUD hud = FindAnyObjectByType<HUD>();
        if (hud == null)
        {
            enabled = false;
            return;
        }

        // the health frame is drawn 3 times bigger than its picture, so the bars are too
        Transform orb = hud.healthFill.transform.parent;
        coldBar = MakeBar(orb, "ColdBar", new Vector2(189, -162), new Vector2(147, 18));
        fireBar = MakeBar(orb, "FireBar", new Vector2(195, -141), new Vector2(96, 12));
    }

    Image MakeBar(Transform orb, string picture, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(picture);
        go.transform.SetParent(orb, false);
        go.transform.SetAsFirstSibling(); // behind the frame

        Image bar = go.AddComponent<Image>();
        bar.sprite = Resources.Load<Sprite>(picture);
        bar.type = Image.Type.Filled;
        bar.fillMethod = Image.FillMethod.Horizontal;

        RectTransform rect = bar.rectTransform;
        rect.anchorMin = new Vector2(0, 1); // top left corner
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return bar;
    }

    void Update()
    {
        coldBar.fillAmount = cold.GetCold();
        fireBar.fillAmount = cold.GetFire();

        // the cold bar blinks when she is freezing
        bool blink = cold.GetCold() >= 1 && Mathf.Sin(Time.time * 10f) > 0;
        coldBar.color = blink ? new Color(1f, 1f, 1f, 0.4f) : Color.white;
    }
}
