using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Outline))]
public class CharacterCardHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    private Outline cardOutline;

    private Color normalColor =
        new Color32(69, 75, 75, 255);

    private Color hoverColor =
        new Color32(145, 60, 60, 255);

    private void Awake()
    {
        cardOutline = GetComponent<Outline>();
        ResetBorder();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        cardOutline.effectColor = hoverColor;
        cardOutline.effectDistance = new Vector2(3, -3);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetBorder();
    }

    private void OnDisable()
    {
        ResetBorder();
    }

    private void ResetBorder()
    {
        if (cardOutline == null)
            return;

        cardOutline.effectColor = normalColor;
        cardOutline.effectDistance = new Vector2(2, -2);
    }
}