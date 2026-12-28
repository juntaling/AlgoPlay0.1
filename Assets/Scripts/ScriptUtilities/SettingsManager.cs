using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private TMP_Text settingsFontSource;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Sprite settingsPanelSprite;
    [SerializeField] private Vector2 settingsPanelSize = new Vector2(720f, 500f);
    [SerializeField] private Color settingsPanelTint = Color.white;
    [SerializeField] private Vector2 settingsTitlePosition = new Vector2(0f, 190f);
    [SerializeField] private Vector2 settingsTitleSize = new Vector2(440f, 55f);
    [SerializeField] private float settingsTitleFontSize = 34f;
    [SerializeField] private Vector2 brightnessLabelPosition = new Vector2(0f, 125f);
    [SerializeField] private Vector2 brightnessLabelSize = new Vector2(400f, 45f);
    [SerializeField] private float brightnessLabelFontSize = 24f;
    [SerializeField] private Vector2 volumeLabelPosition = new Vector2(0f, 25f);
    [SerializeField] private Vector2 volumeLabelSize = new Vector2(400f, 45f);
    [SerializeField] private float volumeLabelFontSize = 24f;
    [SerializeField] private Sprite settingsButtonSprite;
    [SerializeField] private Vector2 brightnessSliderPosition = new Vector2(0f, 85f);
    [SerializeField] private Vector2 volumeSliderPosition = new Vector2(0f, -15f);
    [SerializeField] private Vector2 volumeSliderSize = new Vector2(360f, 34f);
    [SerializeField] private Color sliderTrackColor = new Color(0.35f, 0.39f, 0.46f, 1f);
    [SerializeField] private Sprite sliderFillSprite;
    [SerializeField] private Color sliderFillColor = Color.white;
    [SerializeField] private Sprite sliderHandleSprite;
    [SerializeField] private Color sliderHandleColor = Color.white;
    [SerializeField] private Vector2 muteButtonPosition = new Vector2(0f, -100f);
    [SerializeField] private Vector2 closeButtonPosition = new Vector2(0f, -190f);
    [SerializeField] private Vector2 settingsButtonSize = new Vector2(260f, 58f);
    [SerializeField] private float settingsButtonTextFontSize = 22f;
    [SerializeField] private Color settingsButtonColor = Color.white;

    private Image brightnessOverlay;
    private GameObject settingsOverlay;
    private GameObject settingsBackdrop;
    private TMP_Text muteButtonText;
    private float settingsVolume;
    private bool isMuted;

    private void Awake()
    {
        if (settingsFontSource == null || settingsFontSource.canvas == null || settingsButton == null)
        {
            Debug.LogError("SettingsManager is missing its settings font source, canvas, or settings button.", this);
            enabled = false;
            return;
        }

        settingsButton.onClick.AddListener(ToggleSettings);
        CreateSettingsUi();
    }

    private void CreateSettingsUi()
    {
        Transform canvasParent = settingsFontSource.canvas.rootCanvas.transform;
        Canvas brightnessCanvas = CreateOverlayCanvas("Brightness Overlay", canvasParent, 10, false);
        GameObject brightnessObject = CreateRect("Brightness", brightnessCanvas.transform);
        StretchToParent(brightnessObject.GetComponent<RectTransform>());
        brightnessOverlay = brightnessObject.AddComponent<Image>();
        brightnessOverlay.color = Color.black;
        brightnessOverlay.raycastTarget = false;

        float brightness = PlayerPrefs.GetFloat("QuizBrightness", 1f);
        ApplyBrightness(brightness);

        Canvas settingsCanvas = CreateOverlayCanvas("Settings Overlay", canvasParent, 20, true);
        settingsOverlay = new GameObject("Settings Panel", typeof(RectTransform), typeof(Image));
        settingsOverlay.transform.SetParent(settingsCanvas.transform, false);
        RectTransform panelRect = settingsOverlay.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = settingsPanelSize;
        Image panelImage = settingsOverlay.GetComponent<Image>();
        panelImage.sprite = settingsPanelSprite;
        panelImage.type = Image.Type.Simple;
        panelImage.color = settingsPanelTint;

        TMP_Text title = CreateText("Settings Title", panelRect, "Settings", settingsTitleFontSize);
        title.rectTransform.anchoredPosition = settingsTitlePosition;
        title.rectTransform.sizeDelta = settingsTitleSize;

        TMP_Text brightnessLabel = CreateText("Brightness Label", panelRect, "Brightness", brightnessLabelFontSize);
        brightnessLabel.rectTransform.anchoredPosition = brightnessLabelPosition;
        brightnessLabel.rectTransform.sizeDelta = brightnessLabelSize;
        Slider brightnessSlider = CreateSlider(panelRect, "Brightness Slider", brightnessSliderPosition, volumeSliderSize);
        brightnessSlider.value = brightness;
        brightnessSlider.onValueChanged.AddListener(ApplyBrightness);

        TMP_Text volumeLabel = CreateText("Volume Label", panelRect, "Volume", volumeLabelFontSize);
        volumeLabel.rectTransform.anchoredPosition = volumeLabelPosition;
        volumeLabel.rectTransform.sizeDelta = volumeLabelSize;
        settingsVolume = PlayerPrefs.GetFloat("QuizVolume", AudioListener.volume);
        isMuted = PlayerPrefs.GetInt("QuizMuted", 0) == 1;
        Slider volumeSlider = CreateSlider(panelRect, "Volume Slider", volumeSliderPosition, volumeSliderSize);
        volumeSlider.value = settingsVolume;
        volumeSlider.onValueChanged.AddListener(ApplyVolume);

        Button muteButton = CreateButton(panelRect, "Mute Button", muteButtonPosition, settingsButtonSize);
        muteButtonText = muteButton.GetComponentInChildren<TMP_Text>();
        muteButton.onClick.AddListener(ToggleMute);
        UpdateMuteButton();

        Button closeButton = CreateButton(panelRect, "Close Settings Button", closeButtonPosition, settingsButtonSize);
        closeButton.GetComponentInChildren<TMP_Text>().text = "Close";
        closeButton.onClick.AddListener(CloseSettings);

        GameObject backdrop = new GameObject("Settings Backdrop", typeof(RectTransform), typeof(Image));
        backdrop.transform.SetParent(settingsCanvas.transform, false);
        backdrop.transform.SetAsFirstSibling();
        StretchToParent(backdrop.GetComponent<RectTransform>());
        settingsBackdrop = backdrop;
        settingsBackdrop.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
        settingsBackdrop.GetComponent<Image>().raycastTarget = true;
        settingsBackdrop.SetActive(false);
        settingsOverlay.SetActive(false);
    }

    private Canvas CreateOverlayCanvas(string canvasName, Transform parent, int sortingOrder, bool addRaycaster)
    {
        GameObject canvasObject = new GameObject(canvasName, typeof(RectTransform), typeof(Canvas));
        canvasObject.transform.SetParent(parent, false);
        StretchToParent(canvasObject.GetComponent<RectTransform>());

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = sortingOrder;
        if (addRaycaster)
        {
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        return canvas;
    }

    private TMP_Text CreateText(string objectName, Transform parent, string text, float fontSize)
    {
        GameObject textObject = CreateRect(objectName, parent);
        TMP_Text label = textObject.AddComponent<TextMeshProUGUI>();
        label.font = settingsFontSource.font;
        label.fontSize = fontSize;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.text = text;
        label.raycastTarget = false;
        label.rectTransform.sizeDelta = new Vector2(400f, 45f);
        return label;
    }

    private Slider CreateSlider(Transform parent, string objectName, Vector2 position, Vector2 size)
    {
        GameObject sliderObject = CreateRect(objectName, parent);
        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchoredPosition = position;
        sliderRect.sizeDelta = size;

        Slider slider = sliderObject.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.direction = Slider.Direction.LeftToRight;

        GameObject background = CreateRect("Background", sliderRect);
        StretchToParent(background.GetComponent<RectTransform>());
        background.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 12f);
        background.AddComponent<Image>().color = sliderTrackColor;

        GameObject fillArea = CreateRect("Fill Area", sliderRect);
        StretchToParent(fillArea.GetComponent<RectTransform>());
        fillArea.GetComponent<RectTransform>().sizeDelta = new Vector2(-8f, 0f);
        GameObject fill = CreateRect("Fill", fillArea.transform);
        StretchToParent(fill.GetComponent<RectTransform>());
        Image fillImage = fill.AddComponent<Image>();
        fillImage.sprite = sliderFillSprite;
        fillImage.color = sliderFillColor;

        GameObject handle = CreateRect("Handle", sliderRect);
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(28f, 34f);
        Image handleImage = handle.AddComponent<Image>();
        handleImage.sprite = sliderHandleSprite;
        handleImage.color = sliderHandleColor;

        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;
        return slider;
    }

    private Button CreateButton(Transform parent, string objectName, Vector2 position, Vector2 size)
    {
        GameObject buttonObject = CreateRect(objectName, parent);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchoredPosition = position;
        buttonRect.sizeDelta = size;

        Image image = buttonObject.AddComponent<Image>();
        image.sprite = settingsButtonSprite;
        image.color = settingsButtonColor;
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;

        TMP_Text label = CreateText("Label", buttonRect, objectName, settingsButtonTextFontSize);
        StretchToParent(label.rectTransform);
        return button;
    }

    private GameObject CreateRect(string objectName, Transform parent)
    {
        GameObject child = new GameObject(objectName, typeof(RectTransform));
        child.transform.SetParent(parent, false);
        RectTransform rect = child.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        return child;
    }

    private void StretchToParent(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void ToggleSettings()
    {
        bool show = !settingsOverlay.activeSelf;
        settingsOverlay.SetActive(show);
        settingsBackdrop.SetActive(show);
    }

    private void CloseSettings()
    {
        settingsOverlay.SetActive(false);
        settingsBackdrop.SetActive(false);
    }

    private void ApplyBrightness(float value)
    {
        brightnessOverlay.color = new Color(0f, 0f, 0f, (1f - value) * 0.8f);
        PlayerPrefs.SetFloat("QuizBrightness", value);
    }

    private void ApplyVolume(float value)
    {
        settingsVolume = value;
        isMuted = false;
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("QuizVolume", value);
        PlayerPrefs.SetInt("QuizMuted", 0);
        UpdateMuteButton();
    }

    private void ToggleMute()
    {
        isMuted = !isMuted;
        AudioListener.volume = isMuted ? 0f : settingsVolume;
        PlayerPrefs.SetInt("QuizMuted", isMuted ? 1 : 0);
        UpdateMuteButton();
    }

    private void UpdateMuteButton()
    {
        muteButtonText.text = isMuted ? "Unmute" : "Mute";
        AudioListener.volume = isMuted ? 0f : settingsVolume;
    }
}
