using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuitConfirmation : MonoBehaviour
{
    [SerializeField] private TMP_Text fontSource;
    [SerializeField] private Sprite sourceImage;
    [SerializeField] private Sprite buttonSourceImage;
    [SerializeField] private Vector2 position = Vector2.zero;
    [SerializeField] private Vector2 buttonPosition = new Vector2(0f, -90f);
    [SerializeField] private Vector2 size = new Vector2(700f, 360f);
    [SerializeField] private Vector2 buttonSize = new Vector2(220f, 80f);
    [SerializeField] private float fontSize = 44f;
    [SerializeField] private Vector2 fontPosition = new Vector2(0f, 65f);

    private Button quitButton;
    private GameObject confirmationOverlay;

    private void Awake()
    {
        quitButton = GetComponent<Button>();
        if (quitButton == null || fontSource == null || fontSource.canvas == null)
        {
            Debug.LogError("QuitConfirmation requires a Button and a TMP font source on a Canvas.", this);
            enabled = false;
            return;
        }

        quitButton.onClick.AddListener(ShowConfirmation);
    }

    private void OnDestroy()
    {
        if (quitButton != null)
        {
            quitButton.onClick.RemoveListener(ShowConfirmation);
        }
    }

    private void ShowConfirmation()
    {
        if (confirmationOverlay != null)
        {
            return;
        }

        Canvas parentCanvas = fontSource.canvas.rootCanvas;
        confirmationOverlay = new GameObject(
            "Quit Confirmation",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(GraphicRaycaster),
            typeof(CanvasRenderer),
            typeof(Image));
        Canvas overlayCanvas = confirmationOverlay.GetComponent<Canvas>();
        overlayCanvas.overrideSorting = true;
        overlayCanvas.sortingOrder = 30;

        RectTransform overlayRect = confirmationOverlay.GetComponent<RectTransform>();
        overlayRect.SetParent(parentCanvas.transform, false);
        StretchToParent(overlayRect);

        Image overlayImage = confirmationOverlay.GetComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.7f);
        overlayImage.raycastTarget = true;

        GameObject panel = new GameObject(
            "Quit Confirmation Panel",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.SetParent(overlayRect, false);
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = position;
        panelRect.sizeDelta = size;

        Image panelImage = panel.GetComponent<Image>();
        panelImage.sprite = sourceImage;
        panelImage.color = sourceImage == null
            ? new Color(0.08f, 0.15f, 0.28f, 1f)
            : Color.white;

        CreateMessage(panelRect);
        CreateOptionButton(panelRect, "Yes", "Confirm Quit", -1f, ConfirmQuit);
        CreateOptionButton(panelRect, "No", "Cancel Quit", 1f, CancelQuit);
    }

    private void CreateMessage(RectTransform parent)
    {
        GameObject messageObject = new GameObject(
            "Quit Confirmation Message",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        RectTransform messageRect = messageObject.GetComponent<RectTransform>();
        messageRect.SetParent(parent, false);
        messageRect.anchorMin = new Vector2(0.5f, 0.5f);
        messageRect.anchorMax = new Vector2(0.5f, 0.5f);
        messageRect.anchoredPosition = fontPosition;
        messageRect.sizeDelta = new Vector2(size.x - 64f, size.y * 0.45f);

        TextMeshProUGUI message = messageObject.GetComponent<TextMeshProUGUI>();
        message.font = fontSource.font;
        message.fontSize = fontSize;
        message.enableAutoSizing = true;
        message.fontSizeMin = Mathf.Min(20f, fontSize);
        message.fontSizeMax = fontSize;
        message.alignment = TextAlignmentOptions.Center;
        message.color = Color.white;
        message.raycastTarget = false;
        message.text = "Are you sure you want to quit?";
    }

    private void CreateOptionButton(
        RectTransform parent,
        string labelText,
        string objectName,
        float horizontalDirection,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.SetParent(parent, false);
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = buttonPosition +
            new Vector2(horizontalDirection * (buttonSize.x * 0.5f + 12f), 0f);
        buttonRect.sizeDelta = buttonSize;

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.sprite = buttonSourceImage;
        buttonImage.color = buttonSourceImage != null
            ? Color.white
            : horizontalDirection < 0f
                ? new Color(0.75f, 0.12f, 0.16f, 1f)
                : new Color(0.25f, 0.35f, 0.5f, 1f);

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.onClick.AddListener(onClick);

        GameObject labelObject = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.SetParent(buttonRect, false);
        StretchToParent(labelRect);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = fontSource.font;
        label.fontSize = 30f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;
        label.text = labelText;
    }

    private void ConfirmQuit()
    {
        Application.Quit();
    }

    private void CancelQuit()
    {
        if (confirmationOverlay != null)
        {
            Destroy(confirmationOverlay);
            confirmationOverlay = null;
        }
    }

    private static void StretchToParent(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
