using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The HUD shown during the game: health orb, herb counter and lives.
// Put this on the Canvas.
public class HUD : MonoBehaviour
{
    public PlayerHealth player;
    public Image healthFill;    // the red orb. Image Type must be "Filled"
    public TMP_Text herbText;   // next to the herb picture, e.g. "3 / 6"
    public TMP_Text livesText;  // next to her face, e.g. "x 3"
    public float popSize = 1.2f; // the number jumps to this size when it changes

    void Start()
    {
        // the UI prefab doesn't know the player, so it looks for her
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        if (player != null && healthFill != null)
        {
            // fillAmount goes from 0 (empty) to 1 (full)
            healthFill.fillAmount = (float)player.GetHealth() / player.GetMaxHealth();
        }

        if (herbText != null && GameManager.instance != null)
        {
            ShowText(herbText, GameManager.instance.GetHerbs() + " / " + GameManager.instance.GetTotalHerbs());
        }

        if (livesText != null && player != null)
        {
            ShowText(livesText, "x " + player.GetLives());
        }
    }

    // changes the text and makes it pop, then shrinks it back to normal
    void ShowText(TMP_Text label, string newText)
    {
        if (label.text != newText)
        {
            label.text = newText;
            label.transform.localScale = Vector3.one * popSize;
        }
        label.transform.localScale = Vector3.MoveTowards(label.transform.localScale, Vector3.one, Time.unscaledDeltaTime);
    }
}
