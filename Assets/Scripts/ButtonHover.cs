using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Put this on a button: it grows a little when the mouse is over it.
public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float hoverSize = 1.06f;

    private float targetSize = 1f;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // locked buttons don't react
        if (GetComponent<Button>().interactable)
        {
            targetSize = hoverSize;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetSize = 1f;
    }

    void OnDisable()
    {
        // back to normal when its menu closes
        targetSize = 1f;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        // unscaledDeltaTime also works while the game is paused
        float size = Mathf.Lerp(transform.localScale.x, targetSize, 15f * Time.unscaledDeltaTime);
        transform.localScale = new Vector3(size, size, 1f);
    }
}
