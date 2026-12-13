using UnityEngine;

// Title screen. It has three parts and shows one at a time:
// the main buttons, the level select and the settings.
// Put this on the Canvas of the MainMenu scene.
public class MainMenu : MonoBehaviour
{
    public GameObject mainButtons;       // title, Play, Settings, Quit
    public GameObject levelSelectPanel;
    public GameObject settingsPanel;
    public GameObject quitButton;

    void Start()
    {
        Time.timeScale = 1f;
        AudioManager.StartMusic(); // the win screen stops the music

        // a web page can't close itself, so there is no Quit button in the browser
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            quitButton.SetActive(false);
        }

        ShowMain();
    }

    // ----- buttons -----

    public void ShowMain()
    {
        ShowOnly(mainButtons);
    }

    public void ShowLevelSelect()
    {
        ShowOnly(levelSelectPanel);
    }

    public void ShowSettings()
    {
        ShowOnly(settingsPanel);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // turns one part on and the others off
    void ShowOnly(GameObject part)
    {
        mainButtons.SetActive(part == mainButtons);
        levelSelectPanel.SetActive(part == levelSelectPanel);
        settingsPanel.SetActive(part == settingsPanel);
    }
}
