using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [TextArea]
    [SerializeField] private string tooltipText;

    [SerializeField] private CanvasGroup tooltipCanvasGroup;
    [SerializeField] private TMP_Text tooltipLabel;
    [SerializeField] private float fadeSpeed = 10f;

    private float targetAlpha;

    private void Awake()
    {
        if (tooltipCanvasGroup != null)
        {
            tooltipCanvasGroup.alpha = 0f;
            tooltipCanvasGroup.interactable = false;
            tooltipCanvasGroup.blocksRaycasts = false;
        }
    }

    private void Update()
    {
        if (tooltipCanvasGroup == null)
            return;

        tooltipCanvasGroup.alpha = Mathf.Lerp(
            tooltipCanvasGroup.alpha,
            targetAlpha,
            Time.deltaTime * fadeSpeed
        );
        
        
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (tooltipLabel != null)
            tooltipLabel.text = tooltipText;

        targetAlpha = 1f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetAlpha = 0f;
    }
}