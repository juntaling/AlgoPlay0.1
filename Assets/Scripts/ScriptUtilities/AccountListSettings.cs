using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AccountListSettings : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text accountListText;

    [Header("Account List Text")]
    [SerializeField] private float accountListFontSize = 56f;
    [SerializeField] private TextAlignmentOptions accountListAlignment = TextAlignmentOptions.Center;

    [Header("Account Button")]
    [SerializeField] private Sprite accountButtonFrameImage;
    [SerializeField] private Sprite accountSourceIcon;
    [SerializeField] private Vector2 accountButtonPosition = new Vector2(70f, 0f);
    [SerializeField] private Vector2 accountButtonSize = new Vector2(500f, 64f);
    [SerializeField] private float accountButtonFontSize = 40f;
    [SerializeField] private TextAlignmentOptions accountButtonAlignment = TextAlignmentOptions.MidlineLeft;
    [SerializeField] private Vector2 accountIconPosition = new Vector2(12f, 0f);
    [SerializeField] private Vector2 accountIconSize = new Vector2(36f, 36f);

    [Header("Delete Button")]
    [SerializeField] private Sprite deleteButtonFrameImage;
    [SerializeField] private Sprite deleteSourceIcon;
    [SerializeField] private Vector2 deleteButtonPosition = new Vector2(-280f, 0f);
    [SerializeField] private Vector2 deleteButtonSize = new Vector2(150f, 64f);
    [SerializeField] private float deleteButtonFontSize = 30f;
    [SerializeField] private TextAlignmentOptions deleteButtonAlignment = TextAlignmentOptions.Center;
    [SerializeField] private Vector2 deleteIconPosition = new Vector2(12f, 0f);
    [SerializeField] private Vector2 deleteIconSize = new Vector2(36f, 36f);

    private readonly List<Image> accountButtonImages = new List<Image>();
    private readonly List<string> accountButtonNames = new List<string>();
    private RectTransform accountViewport;
    private RectTransform accountListContent;

    public TMP_Text AccountListText => accountListText;

    /// <summary>Nagre-rebuild ng account rows at ikinakabit ang select/delete actions.</summary>
    public void BuildAccountList(
        List<string> usernames,
        string selectedName,
        Action<string> selectAccount,
        Action<string> deleteAccount)
    {
        if (accountListText == null)
        {
            Debug.LogError("The account list text is not assigned.");
            return;
        }

        if (usernames == null)
        {
            Debug.LogError("The account names list is null.");
            return;
        }

        accountListText.richText = false;
        float listFontSize = Mathf.Max(1f, accountListFontSize);
        accountListText.fontSize = listFontSize;
        accountListText.alignment = accountListAlignment;
        accountListText.enableAutoSizing = true;
        accountListText.fontSizeMin = Mathf.Max(1f, listFontSize * 32f / 56f);
        accountListText.fontSizeMax = listFontSize;

        accountButtonImages.Clear();
        accountButtonNames.Clear();
        if (accountViewport != null)
        {
            Destroy(accountViewport.gameObject);
            accountViewport = null;
            accountListContent = null;
        }

        if (usernames.Count == 0)
        {
            accountListText.text = "No accounts created yet.";
            return;
        }

        accountListText.text = string.IsNullOrEmpty(selectedName)
            ? "Select an account to use."
            : $"Selected account: {selectedName}";

        RectTransform panel = accountListText.rectTransform.parent as RectTransform;
        if (panel == null)
        {
            Debug.LogError("The account list text must be a child of a RectTransform panel.");
            return;
        }

        accountListText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
        accountListText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        accountListText.rectTransform.pivot = new Vector2(0.5f, 1f);
        accountListText.rectTransform.anchoredPosition = new Vector2(0f, -18f);
        accountListText.rectTransform.sizeDelta = new Vector2(1100f, 90f);

        CreateAccountViewport(panel);
        foreach (string username in usernames)
        {
            CreateAccountRow(username, selectAccount, deleteAccount);
        }

        UpdateSelection(selectedName);
    }

    /// <summary>Ipinapakita ang status o error na mensahe sa account-list text.</summary>
    public void SetMessage(string message)
    {
        if (accountListText == null)
        {
            Debug.LogError("The account list text is not assigned.");
            return;
        }

        accountListText.text = message;
    }

    /// <summary>Ina-update ang status text at kulay para markahan ang napiling account.</summary>
    public void UpdateSelection(string selectedName)
    {
        if (accountListText != null && accountButtonImages.Count > 0)
        {
            accountListText.text = string.IsNullOrEmpty(selectedName)
                ? "Select an account to use."
                : $"Selected account: {selectedName}";
        }

        for (int i = 0; i < accountButtonImages.Count; i++)
        {
            bool isSelected = string.Equals(
                accountButtonNames[i],
                selectedName,
                StringComparison.OrdinalIgnoreCase);
            accountButtonImages[i].color = accountButtonFrameImage != null
                ? (isSelected ? new Color(0.75f, 0.9f, 1f, 1f) : Color.white)
                : (isSelected
                    ? new Color(0.1f, 0.55f, 0.8f, 1f)
                    : new Color(0.08f, 0.2f, 0.42f, 0.9f));
        }
    }

    /// <summary>Gumagawa ng masked scroll view para mapaglagyan ng account rows.</summary>
    private void CreateAccountViewport(RectTransform panel)
    {
        GameObject viewportObject = new GameObject(
            "Account List Viewport",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Mask),
            typeof(ScrollRect));
        accountViewport = viewportObject.GetComponent<RectTransform>();
        accountViewport.SetParent(panel, false);
        accountViewport.anchorMin = Vector2.zero;
        accountViewport.anchorMax = Vector2.one;
        accountViewport.offsetMin = new Vector2(70f, 70f);
        accountViewport.offsetMax = new Vector2(-70f, -135f);

        Image viewportImage = viewportObject.GetComponent<Image>();
        viewportImage.color = new Color(1f, 1f, 1f, 0.01f);
        viewportObject.GetComponent<Mask>().showMaskGraphic = false;

        GameObject contentObject = new GameObject(
            "Account List Content",
            typeof(RectTransform),
            typeof(VerticalLayoutGroup),
            typeof(ContentSizeFitter));
        RectTransform content = contentObject.GetComponent<RectTransform>();
        content.SetParent(accountViewport, false);
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = Vector2.one;
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;
        accountListContent = content;

        VerticalLayoutGroup layout = contentObject.GetComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.spacing = 12f;
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter sizeFitter = contentObject.GetComponent<ContentSizeFitter>();
        sizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scrollRect = viewportObject.GetComponent<ScrollRect>();
        scrollRect.viewport = accountViewport;
        scrollRect.content = content;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.inertia = true;
        scrollRect.scrollSensitivity = 40f;
        scrollRect.verticalScrollbar = CreateVerticalScrollbar(accountViewport);
        scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        scrollRect.verticalScrollbarSpacing = -4f;
    }

    /// <summary>Gumagawa ng scrollbar para makita at ma-drag ang scroll position ng account list.</summary>
    private Scrollbar CreateVerticalScrollbar(RectTransform parent)
    {
        GameObject scrollbarObject = new GameObject(
            "Account List Scrollbar",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Scrollbar));
        RectTransform scrollbarTransform = scrollbarObject.GetComponent<RectTransform>();
        scrollbarTransform.SetParent(parent, false);
        scrollbarTransform.anchorMin = new Vector2(1f, 0f);
        scrollbarTransform.anchorMax = new Vector2(1f, 1f);
        scrollbarTransform.pivot = new Vector2(1f, 0.5f);
        scrollbarTransform.anchoredPosition = new Vector2(-8f, 0f);
        scrollbarTransform.sizeDelta = new Vector2(14f, -16f);

        Image trackImage = scrollbarObject.GetComponent<Image>();
        trackImage.color = new Color(0f, 0f, 0f, 0.35f);

        GameObject handleObject = new GameObject(
            "Handle",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        RectTransform handleTransform = handleObject.GetComponent<RectTransform>();
        handleTransform.SetParent(scrollbarTransform, false);
        handleTransform.anchorMin = Vector2.zero;
        handleTransform.anchorMax = Vector2.one;
        handleTransform.offsetMin = new Vector2(2f, 2f);
        handleTransform.offsetMax = new Vector2(-2f, -2f);

        Image handleImage = handleObject.GetComponent<Image>();
        handleImage.color = new Color(1f, 1f, 1f, 0.85f);

        Scrollbar scrollbar = scrollbarObject.GetComponent<Scrollbar>();
        scrollbar.handleRect = handleTransform;
        scrollbar.targetGraphic = handleImage;
        scrollbar.direction = Scrollbar.Direction.BottomToTop;
        return scrollbar;
    }

    /// <summary>Gumagawa ng isang account row na may select at delete buttons.</summary>
    private void CreateAccountRow(
        string username,
        Action<string> selectAccount,
        Action<string> deleteAccount)
    {
        GameObject rowObject = new GameObject(
            $"Account Row: {username}",
            typeof(RectTransform),
            typeof(LayoutElement));
        RectTransform rowTransform = rowObject.GetComponent<RectTransform>();
        rowTransform.SetParent(accountListContent, false);

        LayoutElement rowElement = rowObject.GetComponent<LayoutElement>();
        float rowContentHeight = Mathf.Max(
            Mathf.Abs(deleteButtonPosition.y) + deleteButtonSize.y / 2f,
            Mathf.Abs(accountButtonPosition.y) + accountButtonSize.y / 2f);
        rowElement.preferredHeight = Mathf.Max(84f, rowContentHeight + 20f);
        rowElement.minHeight = 64f;

        CreateListButton(
            rowTransform,
            $"Delete: {username}",
            "Delete",
            deleteButtonFrameImage != null
                ? Color.white
                : new Color(0.75f, 0.12f, 0.16f, 1f),
            deleteButtonPosition,
            deleteButtonSize,
            deleteButtonFontSize,
            deleteButtonAlignment,
            deleteButtonFrameImage,
            deleteSourceIcon,
            deleteIconPosition,
            deleteIconSize,
            () => deleteAccount(username));

        Button accountButton = CreateListButton(
            rowTransform,
            $"Account: {username}",
            username,
            accountButtonFrameImage != null
                ? Color.white
                : new Color(0.08f, 0.2f, 0.42f, 0.9f),
            accountButtonPosition,
            accountButtonSize,
            accountButtonFontSize,
            accountButtonAlignment,
            accountButtonFrameImage,
            accountSourceIcon,
            accountIconPosition,
            accountIconSize,
            () => selectAccount(username));

        accountButtonImages.Add(accountButton.targetGraphic as Image);
        accountButtonNames.Add(username);
    }

    /// <summary>Gumagawa ng account-list button, optional icon, at configurable text label.</summary>
    private Button CreateListButton(
        RectTransform parent,
        string objectName,
        string labelText,
        Color backgroundColor,
        Vector2 position,
        Vector2 size,
        float fontSize,
        TextAlignmentOptions textAlignment,
        Sprite buttonFrameImage,
        Sprite sourceIcon,
        Vector2 iconPosition,
        Vector2 iconSize,
        UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));
        RectTransform buttonTransform = buttonObject.GetComponent<RectTransform>();
        buttonTransform.SetParent(parent, false);
        buttonTransform.anchorMin = new Vector2(0.5f, 0.5f);
        buttonTransform.anchorMax = new Vector2(0.5f, 0.5f);
        buttonTransform.pivot = new Vector2(0.5f, 0.5f);
        buttonTransform.anchoredPosition = position;
        buttonTransform.sizeDelta = size;

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.sprite = buttonFrameImage;
        buttonImage.type = buttonFrameImage != null
            ? Image.Type.Sliced
            : Image.Type.Simple;
        buttonImage.color = backgroundColor;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.onClick.AddListener(onClick);

        if (sourceIcon != null)
        {
            GameObject iconObject = new GameObject(
                "Source Icon",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image));
            RectTransform iconTransform = iconObject.GetComponent<RectTransform>();
            iconTransform.SetParent(buttonTransform, false);
            iconTransform.anchorMin = new Vector2(0f, 0.5f);
            iconTransform.anchorMax = new Vector2(0f, 0.5f);
            iconTransform.pivot = new Vector2(0f, 0.5f);
            iconTransform.anchoredPosition = iconPosition;
            iconTransform.sizeDelta = iconSize;

            Image iconImage = iconObject.GetComponent<Image>();
            iconImage.sprite = sourceIcon;
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
        }

        GameObject labelObject = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        RectTransform labelTransform = labelObject.GetComponent<RectTransform>();
        labelTransform.SetParent(buttonTransform, false);
        labelTransform.anchorMin = Vector2.zero;
        labelTransform.anchorMax = Vector2.one;
        float labelInset = sourceIcon != null
            ? iconPosition.x + iconSize.x + 8f
            : 20f;
        labelTransform.offsetMin = new Vector2(labelInset, 8f);
        labelTransform.offsetMax = new Vector2(-16f, -8f);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = accountListText.font;
        float validFontSize = Mathf.Max(1f, fontSize);
        label.fontSize = validFontSize;
        label.enableAutoSizing = true;
        label.fontSizeMin = Mathf.Max(1f, validFontSize * 0.6f);
        label.fontSizeMax = validFontSize;
        label.alignment = textAlignment;
        label.color = Color.white;
        label.raycastTarget = false;
        label.text = labelText;
        return button;
    }
}
