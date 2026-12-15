
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class AbilityButtonHover : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("ホバー設定")]
    [SerializeField] private float scaleMultiplier = 1.5f;


    private RectTransform rectTransform;
    private Graphic buttonGraphic;
    private Button button;

    private Vector3 originalScale;
    private Color originalColor;

    private bool isHovered = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        buttonGraphic = GetComponent<Graphic>();
        button = GetComponent<Button>();

        originalScale = rectTransform.localScale;

        if (buttonGraphic != null)
            originalColor = buttonGraphic.color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // 操作できないボタンには反応しない
        if (button == null || !button.interactable)
            return;

        isHovered = true;
        ApplyHover();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        ResetButton();
    }

    private void Update()
    {
        // ターンが切り替わって操作できなくなった場合も元に戻す
        if (isHovered && (button == null || !button.interactable))
        {
            isHovered = false;
            ResetButton();
        }
    }

    private void ApplyHover()
    {
        rectTransform.localScale = originalScale * scaleMultiplier;

  
    }

    private void ResetButton()
    {
        rectTransform.localScale = originalScale;

        if (buttonGraphic != null)
            buttonGraphic.color = originalColor;
    }

    private void OnDisable()
    {
        isHovered = false;

        if (rectTransform != null)
            ResetButton();
    }
}
