using UnityEngine;

// The cold in the winter level. The Winter script adds this to the player.
// - she slowly gets cold. When the cold bar is full, her feet freeze and she slides on every floor
// - a campfire warms her up and lights her sword. While the sword burns, she doesn't get cold
// - ice spikes and cold clouds can freeze her for a moment, then she can't do anything
public class PlayerCold : MonoBehaviour
{
    public float timeToFreeze = 15f;
    public float fireTime = 15f;
    public float safeTime = 2f;         // after being frozen she can't be frozen again for this long
    public Color coldTint = new Color(0.6f, 0.8f, 1f);

    private float cold;                 // 0 = warm, 1 = freezing
    private float fireLeft;             // seconds
    private float frozenLeft;           // seconds
    private float safeLeft;
    private float effectTimer;
    private bool hasTint;

    private PlayerHealth health;
    private PlayerMovement movement;
    private Animator anim;
    private SpriteRenderer sr;
    private SpriteRenderer iceBlock;

    void Awake()
    {
        health = GetComponent<PlayerHealth>();
        movement = GetComponent<PlayerMovement>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        // the block of ice around her, hidden until she is frozen
        GameObject go = new GameObject("IceBlock");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0, -0.25f, 0);
        iceBlock = go.AddComponent<SpriteRenderer>();
        iceBlock.sprite = Resources.Load<Sprite>("IceBlock");
        iceBlock.sortingOrder = 13;
        iceBlock.enabled = false;

        gameObject.AddComponent<FireSword>();
        gameObject.AddComponent<ColdBars>();
    }

    void Update()
    {
        if (health.IsDead())
        {
            // she comes back warm, but without fire
            cold = 0;
            fireLeft = 0;
            frozenLeft = 0;
        }

        fireLeft = Mathf.Max(0, fireLeft - Time.deltaTime);
        safeLeft -= Time.deltaTime;

        if (!IsOnFire() && !health.IsDead())
        {
            float speed = Winter.IsBlowing() ? 2f : 1f; // the blizzard makes her cold faster
            cold = Mathf.Min(1, cold + speed * Time.deltaTime / timeToFreeze);
        }

        if (frozenLeft > 0)
        {
            frozenLeft -= Time.deltaTime;
            if (frozenLeft <= 0)
            {
                safeLeft = safeTime;
                Effects.IceSplash(transform.position, 12); // the ice breaks
            }
        }

        bool isFrozen = IsFrozen();
        movement.isFrozen = isFrozen;
        movement.isSlippery = cold >= 1;
        iceBlock.enabled = isFrozen;
        anim.speed = isFrozen ? 0 : 1;

        // little pieces of ice at her feet while she is sliding
        effectTimer -= Time.deltaTime;
        if (cold >= 1 && movement.IsGrounded() && effectTimer <= 0)
        {
            effectTimer = 0.12f;
            Effects.IceSplash(movement.groundCheck.position, 1);
        }
    }

    // she slowly turns blue
    void LateUpdate()
    {
        if (sr.color == Color.red)
        {
            return; // don't hide the red hurt flash
        }
        if (cold > 0)
        {
            sr.color = Color.Lerp(Color.white, coldTint, cold);
            hasTint = true;
        }
        else if (hasTint)
        {
            sr.color = Color.white;
            hasTint = false;
        }
    }

    // a campfire calls this
    public void LightFire()
    {
        if (health.IsDead())
        {
            return;
        }
        if (!IsOnFire())
        {
            Effects.Flames(transform.position, 14);
        }
        cold = 0;
        fireLeft = fireTime;
    }

    // ice spikes call this: she can't move for a moment
    public void Freeze(float seconds)
    {
        if (safeLeft > 0 || IsFrozen() || health.IsDead())
        {
            return;
        }
        frozenLeft = seconds;
    }

    // a cold cloud calls this: it puts out the fire. Without fire, it freezes her.
    public void ColdHit(float freezeSeconds)
    {
        if (IsOnFire())
        {
            fireLeft = 0;
            Effects.IceSplash(transform.position, 10);
        }
        else
        {
            Freeze(freezeSeconds);
        }
    }

    public bool IsOnFire()
    {
        return fireLeft > 0;
    }

    public bool IsFrozen()
    {
        return frozenLeft > 0;
    }

    // for the bars, from 0 to 1
    public float GetCold()
    {
        return cold;
    }

    public float GetFire()
    {
        return fireLeft / fireTime;
    }
}
