using System.Collections.Generic;
using TMPro;
using UnityEngine;

// The portal at the end of the level.
// When she walks into it, the level is complete.
// Before it opens she needs:
// - the herbs
// - to beat every enemy on the last platform (enemies before it can be skipped)
// A message above the portal tells the player what is missing.
// The collider on this object must have "Is Trigger" ticked.
public class Goal : MonoBehaviour
{
    public int herbsNeeded = 0;                         // 0 = she can finish without herbs
    public float lastPlatformLength = 26f;              // enemies that start this close to the portal must be beaten
    public Vector3 messageOffset = new Vector3(0, 2.2f, 0); // where the message floats above the portal

    private List<EnemyHealth> guards = new List<EnemyHealth>(); // the enemies on the last platform
    private bool reached;
    private TextMeshPro message;
    private SpriteRenderer box;
    private string lastText;
    private float warningTimer; // the message turns red for a moment when she isn't ready

    void Start()
    {
        // remember which enemies start close to the portal
        foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (Mathf.Abs(enemy.transform.position.x - transform.position.x) < lastPlatformLength)
            {
                guards.Add(enemy);
            }
        }

        if (herbsNeeded > 0 || guards.Count > 0)
        {
            message = TutorialSign.MakeWorldText(transform, messageOffset, "", 3.5f);
            box = TutorialSign.MakeBox(message);
        }
    }

    void Update()
    {
        if (message == null || GameManager.instance == null)
        {
            return;
        }

        int herbs = GameManager.instance.GetHerbs();
        int enemies = GuardsLeft();
        bool isOpen = herbs >= herbsNeeded && enemies == 0;
        string newText = "";

        if (herbs < herbsNeeded)
        {
            // there can be more herbs in the level than she needs
            string all = GameManager.instance.GetTotalHerbs() > herbsNeeded ? "" : "all ";
            newText = "Find " + all + herbsNeeded + " herbs!  (" + herbs + " / " + herbsNeeded + ")";
        }
        if (enemies > 0)
        {
            if (newText != "")
            {
                newText += "\n"; // second line
            }
            newText += "Defeat the enemies!  (" + enemies + " left)";
        }
        if (isOpen)
        {
            newText = "The portal is open!";
        }

        // only rebuild the box when the words change
        if (newText != lastText)
        {
            message.text = newText;
            TutorialSign.FitBox(message, box);
            lastText = newText;
        }

        // color: red warning, green when open, brown otherwise
        if (warningTimer > 0)
        {
            warningTimer -= Time.deltaTime;
            message.color = new Color(0.8f, 0.1f, 0.05f);
        }
        else if (isOpen)
        {
            message.color = new Color(0.15f, 0.45f, 0.1f);
        }
        else
        {
            message.color = TutorialSign.darkBrown;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (reached || !other.CompareTag("Player"))
        {
            return;
        }

        if (GameManager.instance.GetHerbs() < herbsNeeded || GuardsLeft() > 0)
        {
            warningTimer = 1f; // something is missing: flash the message red
            return;
        }

        reached = true;
        GameManager.instance.LevelComplete();
    }

    // how many enemies on the last platform are still alive
    int GuardsLeft()
    {
        int count = 0;
        foreach (EnemyHealth enemy in guards)
        {
            bool isBeaten = enemy == null || enemy.IsDead()
                         || enemy.transform.position.y < transform.position.y - 20f; // fell off the level
            if (!isBeaten)
            {
                count++;
            }
        }
        return count;
    }

    // Scene view: the red line shows which enemies must be beaten (left and right of the portal)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position + Vector3.left * lastPlatformLength, transform.position + Vector3.right * lastPlatformLength);
    }
}
