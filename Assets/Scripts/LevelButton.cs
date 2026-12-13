using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One level card on the level select screen.
// Locked levels are dark, show a padlock and can't be clicked.
// Unlocked levels show the best herb count.
[RequireComponent(typeof(Button))]
public class LevelButton : MonoBehaviour
{
    public int level;            // 0 = first level
    public TMP_Text statusText;  // the small text under the level name
    public GameObject lockIcon;
    public RawImage picture;     // the small picture of the level

    // runs every time the level select screen opens
    void OnEnable()
    {
        bool open = SaveData.IsUnlocked(level) && SaveData.LevelExists(level);
        GetComponent<Button>().interactable = open;
        lockIcon.SetActive(!open);
        picture.color = open ? Color.white : new Color(0.35f, 0.35f, 0.4f);

        if (open)
        {
            statusText.text = "Best herbs: " + SaveData.GetBestHerbs(level);
        }
        else
        {
            statusText.text = "Locked";
        }
    }

    // the button calls this
    public void LoadLevel()
    {
        SceneManager.LoadScene(SaveData.LevelScenes[level]);
    }
}
