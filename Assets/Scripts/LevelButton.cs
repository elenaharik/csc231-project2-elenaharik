using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One button on the level select screen.
// Locked levels are dark and can't be clicked. Unlocked levels show the best herb count.
[RequireComponent(typeof(Button))]
public class LevelButton : MonoBehaviour
{
    public int level;            // 0 = first level
    public TMP_Text statusText;  // the small text under the level name

    // runs every time the level select screen opens
    void OnEnable()
    {
        bool open = SaveData.IsUnlocked(level) && SaveData.LevelExists(level);
        GetComponent<Button>().interactable = open;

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
