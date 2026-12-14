using UnityEngine;

// Turns a level into a winter level. Drag the Winter prefab into the level, that's all:
// - snow falls instead of leaves
// - she slowly gets cold (see PlayerCold)
// - sometimes a blizzard blows: it pushes her, and jumps become long and floaty
public class Winter : MonoBehaviour
{
    [Header("Cold")]
    public float timeToFreeze = 15f;   // seconds without fire until her feet freeze
    public float fireTime = 15f;       // how long her sword burns after touching a campfire

    [Header("Blizzard")]
    public float calmTime = 8f;        // seconds between two blizzards (about)
    public float warningTime = 1.2f;   // the snow already blows, but doesn't push yet
    public float blowTime = 4f;
    public float groundPush = 2f;      // how hard it pushes her on the ground
    public float airPush = 4f;         // and in the air
    public float fallSpeedInWind = 0.45f; // smaller = she falls slower, so jumps go further
    public SpriteRenderer blizzardPicture;

    // PlayerMovement reads these
    public static float pushOnGround;
    public static float pushInAir;
    public static float fallSpeed = 1f;
    // ForestAmbience reads this: -1 = blowing left, 1 = blowing right, 0 = calm
    public static float windDirection;

    private float timer;
    private float direction = 1;
    private Camera cam;

    void Awake()
    {
        Calm();
        cam = Camera.main;

        ForestAmbience ambience = cam.GetComponent<ForestAmbience>();
        if (ambience != null)
        {
            ambience.isWinter = true;
        }
    }

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerCold cold = player.AddComponent<PlayerCold>();
        cold.timeToFreeze = timeToFreeze;
        cold.fireTime = fireTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            if (windDirection == 0)
            {
                // start the next blizzard: first the warning, then it blows
                direction = Random.value < 0.5f ? -1 : 1;
                windDirection = direction;
                timer = warningTime + blowTime;
            }
            else
            {
                Calm();
            }
        }

        // the warning is over: now it pushes
        if (windDirection != 0 && timer <= blowTime)
        {
            pushOnGround = groundPush * direction;
            pushInAir = airPush * direction;
            fallSpeed = fallSpeedInWind;
        }
    }

    void Calm()
    {
        windDirection = 0;
        pushOnGround = 0;
        pushInAir = 0;
        fallSpeed = 1;
        timer = calmTime * Random.Range(0.8f, 1.3f);
    }

    // true while the wind pushes
    public static bool IsBlowing()
    {
        return pushInAir != 0;
    }

    // the blizzard picture covers the screen and fades in and out
    void LateUpdate()
    {
        Vector3 position = cam.transform.position;
        position.z = 0;
        blizzardPicture.transform.position = position;

        float height = cam.orthographicSize * 2f;
        Vector2 size = blizzardPicture.sprite.bounds.size;
        float scale = Mathf.Max(height / size.y, height * cam.aspect / size.x);
        blizzardPicture.transform.localScale = new Vector3(scale, scale, 1);
        blizzardPicture.flipX = direction < 0;

        float target = 0;
        if (windDirection != 0)
        {
            target = IsBlowing() ? 1f : 0.45f; // weaker during the warning
        }
        Color color = blizzardPicture.color;
        color.a = Mathf.MoveTowards(color.a, target, Time.deltaTime * 1.5f);
        blizzardPicture.color = color;
    }

    // the numbers are static, so the next level must not keep the wind
    void OnDestroy()
    {
        Calm();
    }
}
