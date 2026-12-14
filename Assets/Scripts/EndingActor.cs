using System.Collections;
using UnityEngine;

// A person in the ending. He or she can stand, walk to a place and look left or right.
// The Ending script tells the actors what to do.
public class EndingActor : MonoBehaviour
{
    public Sprite[] standPictures;
    public Sprite[] walkPictures;
    public float picturesPerSecond = 7f;

    private SpriteRenderer sr;
    private Sprite[] pictures;   // the ones that play now
    private float timer;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        pictures = standPictures;
    }

    // a simple animation: shows the pictures one after the other, again and again
    void Update()
    {
        timer += Time.deltaTime * picturesPerSecond;
        sr.sprite = pictures[(int)timer % pictures.Length];
    }

    public void Show(params Sprite[] newPictures)
    {
        pictures = newPictures;
        timer = 0;
    }

    public void LookRight(bool right)
    {
        sr.flipX = right; // the pictures look left
    }

    public IEnumerator WalkTo(float x, float speed)
    {
        LookRight(x > transform.position.x);
        Show(walkPictures);

        while (Mathf.Abs(transform.position.x - x) > 0.01f)
        {
            Vector3 position = transform.position;
            position.x = Mathf.MoveTowards(position.x, x, speed * Time.deltaTime);
            transform.position = position;
            yield return null;
        }

        Show(standPictures);
    }
}
