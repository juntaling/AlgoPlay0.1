using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
    private const string AccountNamesKey = "createdAccountNames";
    private const string SelectedAccountKey = "selectedAccountName";

    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_Text usernameStatus;
    [SerializeField] private AccountListSettings accountListSettings;

    [Header("Delete Confirmation Frame")]
    [SerializeField] private Sprite confirmationFrameImage;
    [SerializeField] private Vector2 confirmationFramePosition = Vector2.zero;
    [SerializeField] private Vector2 confirmationFrameSize = new Vector2(700f, 360f);
    [SerializeField] private float confirmationTextFontSize = 44f;

    [Header("Delete Confirmation Buttons")]
    [SerializeField] private Sprite confirmButtonFrameImage;
    [SerializeField] private Vector2 confirmButtonPosition = new Vector2(-135f, -115f);
    [SerializeField] private Vector2 confirmButtonSize = new Vector2(240f, 90f);
    [SerializeField] private Sprite cancelButtonFrameImage;
    [SerializeField] private Vector2 cancelButtonPosition = new Vector2(135f, -115f);
    [SerializeField] private Vector2 cancelButtonSize = new Vector2(240f, 90f);
    [SerializeField] private float confirmationButtonFontSize = 30f;

    private GameObject deleteConfirmationDialog;
    private string pendingDeleteUsername;

    [Serializable]
    private class AccountNames
    {
        public List<string> names = new List<string>();
    }

    /// <summary>Nagse-set up ng username validation at account list pagpasok sa scene.</summary>
    private void Start()
    {
        if (usernameInput != null)
        {
            usernameInput.onValueChanged.AddListener(UpdateUsernameAvailability);
            UpdateUsernameAvailability(usernameInput.text);
        }

        if (accountListSettings != null)
        {
            RefreshAccountList();
        }
    }

    /// <summary>Binubuksan ang scene para gumawa ng account.</summary>
    public void LoadCreateAccount()
    {
        SceneManager.LoadScene("CreateAccount");
    }

    /// <summary>Binubuksan ang scene ng mga account.</summary>
    public void LoadAccounts()
    {
        SceneManager.LoadScene("Accounts");
    }

    /// <summary>Binubuksan ang leveling scene.</summary>
    public void LoadLeveling()
    {
        SceneManager.LoadScene("Leveling");
    }

    /// <summary>Tinitiyak na may valid na napiling account bago magpatuloy sa laro.</summary>
    public void PlayWithSelectedAccount()
    {
        string selectedName = PlayerPrefs.GetString(SelectedAccountKey, string.Empty);
        if (string.IsNullOrEmpty(selectedName) || !UsernameExists(LoadAccountNames(), selectedName))
        {
            if (accountListSettings != null)
            {
                accountListSettings.SetMessage("Select an account before playing.");
            }
            else
            {
                Debug.LogWarning("Select an account before playing.");
            }

            return;
        }

        ContinueWithSelectedAccount();
    }

    /// <summary>Vine-validate at sine-save ang bagong username, tapos binubuksan ang difficulty scene.</summary>
    public void CreateAccount()
    {
        if (usernameInput == null || usernameStatus == null)
        {
            Debug.LogError("The username input field or availability label is not assigned.");
            return;
        }

        string username = usernameInput.text.Trim();
        if (string.IsNullOrEmpty(username))
        {
            usernameStatus.text = "Enter Your Username";
            usernameStatus.color = Color.white;
            return;
        }

        List<string> names = LoadAccountNames();
        if (UsernameExists(names, username))
        {
            usernameStatus.text = "The username is exist";
            usernameStatus.color = new Color(1f, 0.35f, 0.35f);
            return;
        }

        names.Add(username);
        PlayerPrefs.SetString(AccountNamesKey, JsonUtility.ToJson(new AccountNames { names = names }));
        PlayerPrefs.SetString(SelectedAccountKey, username);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Difficulties");
    }

    /// <summary>Ipinapakita kung available o nagamit na ang username habang nagta-type ang user.</summary>
    public void UpdateUsernameAvailability(string value)
    {
        if (usernameStatus == null)
        {
            return;
        }

        string username = (value ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(username))
        {
            usernameStatus.text = "Enter Your Username";
            usernameStatus.color = Color.white;
            return;
        }

        bool exists = UsernameExists(LoadAccountNames(), username);
        usernameStatus.text = exists ? "The username is exist" : "Username is available";
        usernameStatus.color = exists
            ? new Color(1f, 0.35f, 0.35f)
            : new Color(0.25f, 1f, 0.4f);
    }

    /// <summary>Sine-save ang napiling account at ipinagpapatuloy ang setup o laro nito.</summary>
    public void SelectAccount(string username)
    {
        List<string> names = LoadAccountNames();
        if (!UsernameExists(names, username))
        {
            Debug.LogWarning("The selected account is not in the saved account list.");
            return;
        }

        string savedName = names.Find(name =>
            !string.IsNullOrEmpty(name) &&
            string.Equals(name.Trim(), username.Trim(), StringComparison.OrdinalIgnoreCase));
        PlayerPrefs.SetString(SelectedAccountKey, savedName);
        PlayerPrefs.Save();
        if (accountListSettings != null)
        {
            accountListSettings.UpdateSelection(savedName);
        }
        ContinueWithSelectedAccount();
    }

    /// <summary>Nagsisimula ng deletion flow matapos tiyaking umiiral ang account.</summary>
    public void DeleteAccount(string username)
    {
        if (deleteConfirmationDialog != null)
        {
            return;
        }

        List<string> names = LoadAccountNames();
        if (!UsernameExists(names, username))
        {
            Debug.LogWarning("The account to delete is not in the saved account list.");
            return;
        }

        pendingDeleteUsername = username;
        ShowDeleteConfirmation();
    }

    /// <summary>Tinatanggal ang kinumpirmang account at ang mga naka-save na setting nito.</summary>
    private void ConfirmDeleteAccount()
    {
        List<string> names = LoadAccountNames();
        int accountIndex = names.FindIndex(name =>
            !string.IsNullOrEmpty(name) &&
            string.Equals(name.Trim(), pendingDeleteUsername.Trim(), StringComparison.OrdinalIgnoreCase));
        if (accountIndex < 0)
        {
            Debug.LogWarning("The account to delete is no longer in the saved account list.");
            CloseDeleteConfirmation();
            return;
        }

        string deletedName = names[accountIndex];
        names.RemoveAt(accountIndex);
        PlayerPrefs.SetString(AccountNamesKey, JsonUtility.ToJson(new AccountNames { names = names }));
        UserSelectionPreferences.DeleteForAccount(deletedName);

        if (string.Equals(
                PlayerPrefs.GetString(SelectedAccountKey, string.Empty),
                deletedName,
                StringComparison.OrdinalIgnoreCase))
        {
            PlayerPrefs.DeleteKey(SelectedAccountKey);
        }

        PlayerPrefs.Save();
        CloseDeleteConfirmation();
        RefreshAccountList();
    }

    /// <summary>Gumagawa at nagpapakita ng dialog para kumpirmahin ang account deletion.</summary>
    private void ShowDeleteConfirmation()
    {
        TMP_Text accountListText = accountListSettings != null
            ? accountListSettings.AccountListText
            : null;
        Canvas canvas = accountListText != null ? accountListText.GetComponentInParent<Canvas>() : null;
        if (canvas == null)
        {
            Debug.LogError("Cannot show the delete confirmation because the account list has no Canvas.");
            pendingDeleteUsername = null;
            return;
        }

        deleteConfirmationDialog = new GameObject(
            "Delete Account Confirmation",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        RectTransform overlayTransform = deleteConfirmationDialog.GetComponent<RectTransform>();
        overlayTransform.SetParent(canvas.transform, false);
        overlayTransform.SetAsLastSibling();
        overlayTransform.anchorMin = Vector2.zero;
        overlayTransform.anchorMax = Vector2.one;
        overlayTransform.offsetMin = Vector2.zero;
        overlayTransform.offsetMax = Vector2.zero;

        Image overlayImage = deleteConfirmationDialog.GetComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.7f);
        overlayImage.raycastTarget = true;

        GameObject dialogObject = new GameObject(
            "Confirmation Panel",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        RectTransform dialogTransform = dialogObject.GetComponent<RectTransform>();
        dialogTransform.SetParent(overlayTransform, false);
        dialogTransform.anchorMin = new Vector2(0.5f, 0.5f);
        dialogTransform.anchorMax = new Vector2(0.5f, 0.5f);
        dialogTransform.anchoredPosition = confirmationFramePosition;
        dialogTransform.sizeDelta = confirmationFrameSize;
        Image dialogImage = dialogObject.GetComponent<Image>();
        dialogImage.sprite = confirmationFrameImage;
        dialogImage.type = confirmationFrameImage != null ? Image.Type.Sliced : Image.Type.Simple;
        dialogImage.color = confirmationFrameImage != null
            ? Color.white
            : new Color(0.08f, 0.15f, 0.28f, 1f);

        GameObject messageObject = new GameObject(
            "Confirmation Message",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        RectTransform messageTransform = messageObject.GetComponent<RectTransform>();
        messageTransform.SetParent(dialogTransform, false);
        messageTransform.anchorMin = new Vector2(0f, 0.5f);
        messageTransform.anchorMax = new Vector2(1f, 1f);
        messageTransform.offsetMin = new Vector2(32f, -30f);
        messageTransform.offsetMax = new Vector2(-32f, -30f);

        TextMeshProUGUI message = messageObject.GetComponent<TextMeshProUGUI>();
        message.font = accountListText.font;
        message.fontSize = confirmationTextFontSize;
        message.enableAutoSizing = true;
        message.fontSizeMin = Mathf.Max(1f, confirmationTextFontSize * 0.68f);
        message.fontSizeMax = Mathf.Max(1f, confirmationTextFontSize);
        message.alignment = TextAlignmentOptions.Center;
        message.color = Color.white;
        message.raycastTarget = false;
        message.text = $"Are you sure you want to delete \"{pendingDeleteUsername}\"?";

        CreateConfirmationButton(
            dialogTransform,
            "Confirm Delete",
            "Yes",
            new Color(0.75f, 0.12f, 0.16f, 1f),
            confirmButtonFrameImage,
            confirmButtonPosition,
            confirmButtonSize,
            ConfirmDeleteAccount);
        CreateConfirmationButton(
            dialogTransform,
            "Cancel Delete",
            "No",
            new Color(0.25f, 0.35f, 0.5f, 1f),
            cancelButtonFrameImage,
            cancelButtonPosition,
            cancelButtonSize,
            CloseDeleteConfirmation);
    }

    /// <summary>Isinasara ang deletion dialog at nililinis ang nakaabang na username.</summary>
    private void CloseDeleteConfirmation()
    {
        if (deleteConfirmationDialog != null)
        {
            Destroy(deleteConfirmationDialog);
            deleteConfirmationDialog = null;
        }

        pendingDeleteUsername = null;
    }

    /// <summary>Binubuksan ang homepage scene.</summary>
    public void LoadHomepage()
    {
        SceneManager.LoadScene("Homepage");
    }

    /// <summary>Pinipili ang susunod na scene base sa naka-save na difficulty at gender.</summary>
    private void ContinueWithSelectedAccount()
    {
        string savedDifficulty = UserSelectionPreferences.GetDifficulty();
        if (string.IsNullOrEmpty(savedDifficulty))
        {
            SceneManager.LoadScene("Difficulties");
            return;
        }

        string savedGender = UserSelectionPreferences.GetGender();
        SceneManager.LoadScene(string.IsNullOrEmpty(savedGender) ? "Gender" : "Main-Page");
    }

    /// <summary>Isinasara ang application, lalo na sa platform na sumusuporta sa Quit.</summary>
    public void QuitGame()
    {
        Application.Quit();
    }

    /// <summary>Nilo-load mula PlayerPrefs ang listahan ng mga ginawang account.</summary>
    private static List<string> LoadAccountNames()
    {
        string savedNames = PlayerPrefs.GetString(AccountNamesKey, string.Empty);
        if (string.IsNullOrEmpty(savedNames))
        {
            return new List<string>();
        }

        AccountNames accountNames = JsonUtility.FromJson<AccountNames>(savedNames);
        return accountNames != null && accountNames.names != null
            ? accountNames.names
            : new List<string>();
    }

    /// <summary>Tinitingnan kung may kaparehong username, case-insensitive at binale-wala ang spaces sa dulo.</summary>
    private static bool UsernameExists(List<string> names, string username)
    {
        return names.Exists(name =>
            !string.IsNullOrEmpty(name) &&
            string.Equals(name.Trim(), username, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Gumagawa ng confirmation button na may label at naka-assign na click action.</summary>
    private Button CreateConfirmationButton(
        RectTransform parent,
        string objectName,
        string labelText,
        Color backgroundColor,
        Sprite frameImage,
        Vector2 position,
        Vector2 size,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button),
            typeof(LayoutElement));
        RectTransform buttonTransform = buttonObject.GetComponent<RectTransform>();
        buttonTransform.SetParent(parent, false);
        buttonTransform.anchorMin = new Vector2(0.5f, 0.5f);
        buttonTransform.anchorMax = new Vector2(0.5f, 0.5f);
        buttonTransform.pivot = new Vector2(0.5f, 0.5f);
        buttonTransform.anchoredPosition = position;
        buttonTransform.sizeDelta = size;

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.sprite = frameImage;
        buttonImage.type = frameImage != null ? Image.Type.Sliced : Image.Type.Simple;
        buttonImage.color = frameImage != null ? Color.white : backgroundColor;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.onClick.AddListener(onClick);

        GameObject labelObject = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        RectTransform labelTransform = labelObject.GetComponent<RectTransform>();
        labelTransform.SetParent(buttonTransform, false);
        labelTransform.anchorMin = Vector2.zero;
        labelTransform.anchorMax = Vector2.one;
        labelTransform.offsetMin = new Vector2(28f, 8f);
        labelTransform.offsetMax = new Vector2(-28f, -8f);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = accountListSettings.AccountListText.font;
        label.fontSize = Mathf.Max(1f, confirmationButtonFontSize);
        label.enableAutoSizing = true;
        label.fontSizeMin = Mathf.Max(1f, confirmationButtonFontSize * 0.67f);
        label.fontSizeMax = Mathf.Max(1f, confirmationButtonFontSize);
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;
        label.text = labelText;
        return button;
    }

    /// <summary>Ipinapasa sa account-list component ang saved accounts at mga click action.</summary>
    private void RefreshAccountList()
    {
        if (accountListSettings == null)
        {
            Debug.LogError("The account list settings component is not assigned.");
            return;
        }

        accountListSettings.BuildAccountList(
            LoadAccountNames(),
            PlayerPrefs.GetString(SelectedAccountKey, string.Empty),
            SelectAccount,
            DeleteAccount); 
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
