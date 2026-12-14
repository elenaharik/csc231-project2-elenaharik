using UnityEngine;

// Small visual effects that any script can make with one line:
//   Effects.Dust(position, 6);     a puff of dust
//   Effects.Glint(position);       a sword sparkle
//   Effects.Leaves(position, 1.5f, 10);  leaves falling off something
//   Effects.PoisonSplash(position, 8);  green drops flying out
//   Effects.PoisonBubble(position);     one green bubble floating up
// The tiny pixel-art pictures are drawn here in code, so nothing needs to be set up in Unity.
public static class Effects
{
    public static float wind; // ForestAmbience changes this, leaves use it

    // sorting order: drawn in front of the ground and characters
    const int EffectsOrder = 5;
    const int PoisonOrder = 12; // also in front of the tall grass, so poison is always easy to see

    static readonly Color dustColor = new Color(0.85f, 0.78f, 0.65f, 0.8f);
    static readonly Color glintColor = new Color(1f, 0.97f, 0.8f, 1f);

    static readonly Color poisonColor = new Color(0.72f, 0.94f, 0.29f, 1f);
    static readonly Color[] fireColors =
    {
        new Color(1f, 0.95f, 0.6f),    // light yellow
        new Color(1f, 0.75f, 0.2f),    // yellow
        new Color(1f, 0.5f, 0.1f),     // orange
        new Color(0.85f, 0.25f, 0.05f) // red
    };
    static readonly Color[] corruptColors =
    {
        new Color(0.91f, 0.61f, 1f),
        new Color(0.65f, 0.25f, 0.88f),
        new Color(0.36f, 0.1f, 0.55f)
    };
    static readonly Color[] corruptStarColors =
    {
        new Color(0.55f, 0.3f, 0.75f, 0.95f), // purple
        new Color(0.4f, 0.25f, 0.6f, 0.95f),
        new Color(0.23f, 0.18f, 0.33f, 0.95f) // almost black
    };
    static readonly Color[] iceColors =
    {
        new Color(1f, 1f, 1f),
        new Color(0.8f, 0.94f, 1f),
        new Color(0.6f, 0.84f, 1f)
    };
    static readonly Color herbColor = new Color(1f, 0.88f, 0.45f, 1f);

    static readonly Color[] autumnColors =
    {
        new Color(0.93f, 0.63f, 0.2f),  // yellow
        new Color(0.87f, 0.42f, 0.14f), // orange
        new Color(0.73f, 0.2f, 0.13f)   // red
    };

    static Sprite dotSprite;
    static Sprite starSprite;
    static Sprite dropSprite;
    static Sprite bubbleSprite;
    static Sprite leafSprite;
    static Sprite puffSprite;
    static Sprite plusSprite;
    static Sprite bigPlusSprite;
    static Sprite lineSprite;

    // ---------------------------------------------------------------
    // effects
    // ---------------------------------------------------------------

    // puffs of dust that spread sideways and float up a little
    public static void Dust(Vector2 position, int count, float spread = 0.3f, float speed = 1f, float size = 1f)
    {
        for (int i = 0; i < count; i++)
        {
            float side = Random.value < 0.5f ? -1f : 1f;
            Vector2 velocity = new Vector2(side * Random.Range(0.4f, 1f) * speed, Random.Range(0.2f, 0.7f) * speed);
            Vector2 start = position + new Vector2(Random.Range(-spread, spread), 0.05f);

            SimpleParticle p = Spawn(DotSprite, start, velocity, dustColor, EffectsOrder);
            p.life = Random.Range(0.3f, 0.5f);
            p.startSize = size * Random.Range(0.8f, 1.2f);
            p.endSize = p.startSize * 1.8f;
            p.gravity = -0.4f;
            p.drag = 4f;
        }
    }

    // a quick star sparkle with two tiny sparks
    public static void Glint(Vector2 position, float size = 1f)
    {
        SimpleParticle star = Spawn(StarSprite, position, Vector2.zero, glintColor, EffectsOrder + 1);
        star.life = 0.18f;
        star.startSize = size * 1.2f;
        star.endSize = size * 0.2f;
        star.spin = 300f;
        star.fadeSpeed = 3f;

        for (int i = 0; i < 2; i++)
        {
            Vector2 velocity = Random.insideUnitCircle.normalized * 2.5f;
            SimpleParticle spark = Spawn(DotSprite, position, velocity, glintColor, EffectsOrder + 1);
            spark.life = 0.2f;
            spark.startSize = size * 0.5f;
            spark.endSize = 0.1f;
            spark.drag = 6f;
        }
    }

    // autumn leaves falling off something (halfWidth = how far left and right they start)
    public static void Leaves(Vector2 position, float halfWidth, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 start = position + new Vector2(Random.Range(-halfWidth, halfWidth), Random.Range(-0.2f, 0.2f));
            Vector2 velocity = new Vector2(Random.Range(-1.2f, 1.2f), Random.Range(-0.5f, 1.5f));
            Color color = autumnColors[Random.Range(0, autumnColors.Length)];

            SimpleParticle leaf = Spawn(LeafSprite, start, velocity, color, EffectsOrder + 1);
            leaf.life = Random.Range(0.8f, 1.3f);
            leaf.startSize = Random.Range(0.7f, 1.1f);
            leaf.endSize = leaf.startSize;
            leaf.gravity = 3.5f;
            leaf.spin = Random.Range(-200f, 200f);
            leaf.flutter = Random.Range(3f, 7f);
            leaf.fadeSpeed = 3f;
        }
    }

    // poison drops that jump out and fall down
    public static void PoisonSplash(Vector2 position, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 velocity = new Vector2(Random.Range(-3f, 3f), Random.Range(1.5f, 4.5f));
            SimpleParticle drop = Spawn(DropSprite, position, velocity, poisonColor, PoisonOrder);
            drop.life = Random.Range(0.35f, 0.55f);
            drop.gravity = 14f;
            drop.startSize = Random.Range(0.8f, 1.2f);
            drop.endSize = 0.5f;
            drop.fadeSpeed = 5f;
        }
    }

    // one small bubble that floats up and pops
    public static void PoisonBubble(Vector2 position)
    {
        Vector2 velocity = Vector2.up * Random.Range(0.5f, 0.9f);
        SimpleParticle bubble = Spawn(BubbleSprite, position, velocity, poisonColor, PoisonOrder);
        bubble.life = Random.Range(0.6f, 0.9f);
        bubble.startSize = 0.5f;
        bubble.endSize = Random.Range(0.9f, 1.2f);
        bubble.sway = 0.25f;
        bubble.fadeSpeed = 6f;
    }

    // little flames that fly up (burning sword, fireball). Many at once = a burst.
    // isCorrupt = the purple fire of the masked men
    public static void Flames(Vector2 position, int count, bool isCorrupt = false)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 velocity = new Vector2(Random.Range(-1f, 1f), Random.Range(0.8f, 2.2f));
            if (count > 1)
            {
                velocity *= 1.6f;
            }
            Color[] colors = isCorrupt ? corruptColors : fireColors;
            Color color = colors[Random.Range(0, colors.Length)];
            SimpleParticle flame = Spawn(DotSprite, position, velocity, color, PoisonOrder + 1);
            flame.life = Random.Range(0.3f, 0.6f);
            flame.startSize = Random.Range(0.6f, 1.1f);
            flame.endSize = 0.1f;
            flame.gravity = -2f; // fire goes up
            flame.fadeSpeed = 3f;
        }
    }

    // small pieces of ice that fly away and fall
    public static void IceSplash(Vector2 position, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 velocity = new Vector2(Random.Range(-3f, 3f), Random.Range(1f, 4f));
            if (count == 1)
            {
                velocity *= 0.4f;
            }
            Color color = iceColors[Random.Range(0, iceColors.Length)];
            SimpleParticle piece = Spawn(DotSprite, position, velocity, color, PoisonOrder);
            piece.life = Random.Range(0.3f, 0.6f);
            piece.startSize = Random.Range(0.5f, 1f);
            piece.endSize = 0.3f;
            piece.gravity = 10f;
            piece.spin = Random.Range(-300f, 300f);
            piece.fadeSpeed = 4f;
        }
    }

    // one puff of icy smoke (cold cloud)
    public static void ColdPuff(Vector2 position)
    {
        Vector2 velocity = new Vector2(Random.Range(-0.3f, 0.3f), Random.Range(0f, 0.5f));
        Color color = iceColors[Random.Range(0, iceColors.Length)];
        color.a = 0.75f;
        SimpleParticle puff = Spawn(PuffSprite, position, velocity, color, PoisonOrder);
        puff.life = Random.Range(0.4f, 0.7f);
        puff.startSize = Random.Range(0.6f, 1f);
        puff.endSize = Random.Range(1.2f, 1.7f);
        puff.fadeSpeed = 2f;
    }

    // one dark purple star that rises from the masked men
    public static void CorruptStar(Vector2 position, float speed)
    {
        Vector2 velocity = new Vector2(Random.Range(-0.2f, 0.2f), Random.Range(0.6f, 1.1f) * speed);
        bool isBig = Random.value < 0.2f;
        Color color = corruptStarColors[Random.Range(0, corruptStarColors.Length)];
        int order = Random.value < 0.6f ? -1 : PoisonOrder; // some are behind him, some in front
        SimpleParticle star = Spawn(isBig ? BigPlusSprite : PlusSprite, position, velocity, color, order);
        star.life = Random.Range(0.9f, 1.5f);
        star.startSize = 1f;
        star.endSize = 1f;
        star.sway = 0.2f;
        star.fadeSpeed = 3f;
    }

    // a small gold bubble that floats up from her while a herb protects her
    public static void HerbBubble(Vector2 position)
    {
        Vector2 velocity = Vector2.up * Random.Range(0.9f, 1.4f);
        SimpleParticle bubble = Spawn(BubbleSprite, position, velocity, herbColor, PoisonOrder);
        bubble.life = Random.Range(0.6f, 0.9f);
        bubble.startSize = 0.4f;
        bubble.endSize = Random.Range(0.7f, 1f);
        bubble.sway = 0.25f;
        bubble.fadeSpeed = 4f;
    }

    // ---------------------------------------------------------------
    // helpers
    // ---------------------------------------------------------------

    public static SimpleParticle Spawn(Sprite sprite, Vector2 position, Vector2 velocity, Color color, int order)
    {
        GameObject go = new GameObject("Effect");
        go.transform.position = position;
        go.transform.localScale = Vector3.zero; // hidden until it starts moving next frame

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;

        SimpleParticle p = go.AddComponent<SimpleParticle>();
        p.velocity = velocity;
        return p;
    }

    // tiny pixel pictures: '#' = solid, '+' = half see-through, '.' = empty
    public static Sprite PuffSprite
    {
        get
        {
            if (puffSprite == null)
            {
                puffSprite = MakeSprite(new string[] {
                    "....######....",
                    "..##########..",
                    ".############.",
                    ".############.",
                    "##############",
                    "##############",
                    "##############",
                    "#############m",
                    "############mm",
                    "###########mmm",
                    ".########mmmm.",
                    ".mmmmmmmmmmmm.",
                    "..mmmmmmmmmm..",
                    "....mmmmmm...." }, 24);
            }
            return puffSprite;
        }
    }

    // the small star of the corruption
    public static Sprite PlusSprite
    {
        get
        {
            if (plusSprite == null)
            {
                plusSprite = MakeSprite(new string[] {
                    ".#.",
                    "###",
                    ".#." }, 22);
            }
            return plusSprite;
        }
    }

    public static Sprite BigPlusSprite
    {
        get
        {
            if (bigPlusSprite == null)
            {
                bigPlusSprite = MakeSprite(new string[] {
                    "..#..",
                    ".###.",
                    "#####",
                    ".###.",
                    "..#.." }, 22);
            }
            return bigPlusSprite;
        }
    }

    public static Sprite DotSprite
    {
        get
        {
            if (dotSprite == null)
            {
                dotSprite = MakeSprite(new string[] {
                    ".##.",
                    "####",
                    "####",
                    ".##." });
            }
            return dotSprite;
        }
    }

    public static Sprite StarSprite
    {
        get
        {
            if (starSprite == null)
            {
                starSprite = MakeSprite(new string[] {
                    "...#...",
                    "...#...",
                    "..+#+..",
                    "#######",
                    "..+#+..",
                    "...#...",
                    "...#..." });
            }
            return starSprite;
        }
    }

    // a round poison drop with a dark outline
    public static Sprite DropSprite
    {
        get
        {
            if (dropSprite == null)
            {
                dropSprite = MakeSprite(new string[] {
                    ".kkk.",
                    "k##mk",
                    "k#mdk",
                    "kmddk",
                    ".kkk." }, 32);
            }
            return dropSprite;
        }
    }

    // a poison bubble: you can see through the middle
    public static Sprite BubbleSprite
    {
        get
        {
            if (bubbleSprite == null)
            {
                bubbleSprite = MakeSprite(new string[] {
                    "..kkk..",
                    ".kmmmk.",
                    "km##+mk",
                    "km#++mk",
                    "km+++dk",
                    ".kmddk.",
                    "..kkk.." }, 32);
            }
            return bubbleSprite;
        }
    }

    // a leaf: pointed tip on the right, little stem on the left,
    // darker middle vein (d) and a slightly darker bottom half (m)
    public static Sprite LeafSprite
    {
        get
        {
            if (leafSprite == null)
            {
                leafSprite = MakeSprite(new string[] {
                    "....####....",
                    "..########..",
                    ".##########.",
                    "sdddddddddd#",
                    ".mmmmmmmmmm.",
                    "..mmmmmmmm..",
                    "....mmmm...." }, 32);
            }
            return leafSprite;
        }
    }

    // a thin wind streak that is faint at both ends
    public static Sprite LineSprite
    {
        get
        {
            if (lineSprite == null)
            {
                lineSprite = MakeSprite(new string[] {
                    "..++++++############++++++....++++######++++.." }, 32);
            }
            return lineSprite;
        }
    }

    // turns the text picture into a sprite
    //   '#' = solid   '+' = half see-through   '.' = empty
    //   'm' = a bit darker   'd' = darker (vein)   's' = darkest (stem)   'k' = black outline
    // the color of the sprite renderer tints it (green leaf, white wind...)
    static Sprite MakeSprite(string[] rows, int pixelsPerUnit = 16)
    {
        int height = rows.Length;
        int width = rows[0].Length;
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < height; y++)
        {
            string row = rows[height - 1 - y]; // textures start at the bottom
            for (int x = 0; x < width; x++)
            {
                Color pixel = new Color(1f, 1f, 1f, 0f);
                switch (row[x])
                {
                    case '#': pixel = new Color(1f, 1f, 1f, 1f); break;
                    case '+': pixel = new Color(1f, 1f, 1f, 0.5f); break;
                    case 'm': pixel = new Color(0.82f, 0.82f, 0.82f, 1f); break;
                    case 'd': pixel = new Color(0.6f, 0.6f, 0.6f, 1f); break;
                    case 'k': pixel = new Color(0.05f, 0.1f, 0.1f, 1f); break;
                    case 's': pixel = new Color(0.45f, 0.4f, 0.35f, 1f); break;
                }
                texture.SetPixel(x, y, pixel);
            }
        }
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
    }
}
