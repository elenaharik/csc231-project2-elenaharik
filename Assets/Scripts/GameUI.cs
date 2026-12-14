using TMPro;
using UnityEngine;

// The whole UI of a level (health, herbs, lives, pause, win and game over screens) as one prefab:
// Resources/GameUI. If a level has no UI in its scene, the GameManager makes it from this prefab.
public class GameUI : MonoBehaviour
{
    public GameObject winScreen;
    public GameObject gameOverScreen;
    public TMP_Text winHerbsText;
    public GameObject nextLevelButton;

    // ----- buttons -----
    // a prefab can't point to the GameManager of a scene, so the buttons call these

    public void NextLevel()
    {
        GameManager.instance.NextLevel();
    }

    public void RestartLevel()
    {
        GameManager.instance.RestartLevel();
    }

    public void LoadMainMenu()
    {
        GameManager.instance.LoadMainMenu();
    }
}
