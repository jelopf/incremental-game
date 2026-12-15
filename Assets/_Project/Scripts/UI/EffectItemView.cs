using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EffectItemView : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image effectIcon;
    [SerializeField] private GameObject tooltip;
    [SerializeField] private TMP_Text tooltipText;

    public void Initialize(ActiveEffect effect)
    {
        if (effect == null || effect.Config == null)
        {
            return;
        }

        effectIcon.sprite = effect.Config.Icon;

        tooltipText.text = effect.Config.Description;

        tooltip.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        tooltip.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tooltip.SetActive(false);
    }
}
