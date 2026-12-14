using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Keeps track of the game: herbs collected, winning and losing.
// There is only one GameManager, and any script can reach it with GameManager.instance
// The buttons on the win and game over screens call NextLevel(), RestartLevel() and LoadMainMenu().
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Screens")]
    public GameObject winScreen;       // "Level Complete" panel
    public GameObject gameOverScreen;  // "Game Over" panel
    public TMP_Text winHerbsText;      // text on the win screen, e.g. "Herbs: 8 / 10"
    public GameObject nextLevelButton; // on the win screen, hidden when there is no next level

    [Header("Scenes")]
    public string mainMenuScene = "MainMenu";
    public string endingScene = "Ending"; // the cutscene after the last level

    private int herbsCollected;
    private int totalHerbs;
    private bool levelDone;
    private int levelNumber;           // 0 = first level

    void Awake()
    {
        instance = this;

        // no UI in this scene? Then make it from the prefab
        if (winScreen == null)
        {
            MakeUI();
        }
    }

    void MakeUI()
    {
        GameUI ui = Instantiate(Resources.Load<GameUI>("GameUI"));
        winScreen = ui.winScreen;
        gameOverScreen = ui.gameOverScreen;
        winHerbsText = ui.winHerbsText;
        nextLevelButton = ui.nextLevelButton;
    }

    void Start()
    {
        Time.timeScale = 1f; // make sure the game is running (after a restart)
        AudioManager.StartMusic();
        levelNumber = SaveData.IndexOf(SceneManager.GetActiveScene().name);

        if (winScreen != null)
        {
            winScreen.SetActive(false);
        }
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false);
        }

        // count every herb placed in the level
        totalHerbs = FindObjectsByType<Herb>(FindObjectsSortMode.None).Length;
    }

    public void AddHerb()
    {
        herbsCollected++;
    }

    // the portal calls this
    public void LevelComplete()
    {
        if (levelDone)
        {
            return;
        }
        levelDone = true;

        AudioManager.StopMusic();
        AudioManager.Play(Sound.Win);
        SaveData.CompleteLevel(levelNumber, herbsCollected); // unlocks the next level

        // the last level has no win screen: the story ends with the cutscene
        bool isLastLevel = levelNumber == SaveData.LevelScenes.Length - 1;
        if (isLastLevel && Application.CanStreamedLevelBeLoaded(endingScene))
        {
            SceneManager.LoadScene(endingScene);
            return;
        }

        if (winHerbsText != null)
        {
            winHerbsText.text = "Herbs: " + herbsCollected + " / " + totalHerbs;
        }
        if (nextLevelButton != null)
        {
            nextLevelButton.SetActive(SaveData.LevelExists(levelNumber + 1));
        }
        if (winScreen != null)
        {
            winScreen.SetActive(true);
        }

        Time.timeScale = 0f; // freeze the game behind the win screen
    }

    // PlayerHealth calls this when she has no lives left
    public void GameOver()
    {
        if (levelDone)
        {
            return;
        }
        levelDone = true;

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    // ----- buttons -----

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SaveData.LevelScenes[levelNumber + 1]);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // ----- other scripts read these -----

    public bool IsLevelDone()
    {
        return levelDone;
    }

    public int GetHerbs()
    {
        return herbsCollected;
    }

    public int GetTotalHerbs()
    {
        return totalHerbs;
    }
}
