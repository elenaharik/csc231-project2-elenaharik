using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// A wooden note that explains what is new in a level, before the player starts.
// The game waits until she presses Enter, Space or the button.
// To change the words, open the WinterNote prefab and click on the texts.
public class LevelNote : MonoBehaviour
{
    public GameObject panel;

    // static = it stays true when the level restarts, so the player reads the note only one time
    private static bool wasRead;

    private bool isOpen;

    void Start()
    {
        isOpen = !wasRead;
        panel.SetActive(isOpen);
    }

    void Update()
    {
        if (!isOpen)
        {
            return;
        }

        Time.timeScale = 0f; // the game waits
        panel.SetActive(!PauseMenu.isPaused); // the pause screen must not be hidden behind the note

        bool startPressed = Keyboard.current.enterKey.wasPressedThisFrame
                         || Keyboard.current.spaceKey.wasPressedThisFrame;

        if (startPressed && !PauseMenu.isPaused)
        {
            Close();
        }
    }

    // the button calls this too
    public void Close()
    {
        if (!isOpen)
        {
            return;
        }
        isOpen = false;
        wasRead = true;
        panel.SetActive(false);
        StartCoroutine(StartGame());
    }

    // one frame later, so the Space key doesn't make her jump right away
    IEnumerator StartGame()
    {
        yield return null;
        Time.timeScale = 1f;
    }
}
