using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class TitleMenuButtonVisual : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [Header("References")]
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text label;
    [SerializeField] private GameObject accentMarker;

    [Header("Theme Colors")]
    [SerializeField] private Color normalBg = new Color32(247, 235, 207, 240);
    [SerializeField] private Color hoverBg = new Color32(255, 248, 224, 255);
    [SerializeField] private Color normalText = new Color32(49, 67, 55, 255);
    [SerializeField] private Color hoverText = new Color32(30, 44, 35, 255);

    [Header("Hover Motion")]
    [SerializeField] private float hoverScale = 1.04f;
    [SerializeField] private float transitionSpeed = 14f;

    public event Action OnHovered;

    private Button button;
    private bool isHighlighted;
    private Vector3 targetScale = Vector3.one;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (background == null) background = GetComponent<Image>();
        if (label == null) label = GetComponentInChildren<TMP_Text>(true);
        ApplyVisual(false);
    }

    private void OnEnable()
    {
        isHighlighted = false;
        targetScale = Vector3.one;
        transform.localScale = Vector3.one;
        ApplyVisual(false);
    }

    private void Update()
    {
        if (isHighlighted && button != null && !button.interactable)
            SetHighlighted(false);
        if ((transform.localScale - targetScale).sqrMagnitude > 0.00001f)
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, transitionSpeed * Time.unscaledDeltaTime);
    }

    public void OnPointerEnter(PointerEventData eventData) => SetHighlighted(true);
    public void OnPointerExit(PointerEventData eventData) => SetHighlighted(false);
    public void OnSelect(BaseEventData eventData) => SetHighlighted(true);
    public void OnDeselect(BaseEventData eventData) => SetHighlighted(false);

    private void SetHighlighted(bool highlighted)
    {
        if (highlighted && button != null && !button.interactable)
            highlighted = false;
        if (isHighlighted == highlighted) return;
        isHighlighted = highlighted;
        targetScale = highlighted ? Vector3.one * hoverScale : Vector3.one;
        ApplyVisual(highlighted);
        if (highlighted)
            OnHovered?.Invoke();
    }

    private void ApplyVisual(bool highlighted)
    {
        if (background != null)
            background.color = highlighted ? hoverBg : normalBg;
        if (label != null)
            label.color = highlighted ? hoverText : normalText;
        if (accentMarker != null)
            accentMarker.SetActive(highlighted);
    }
}
