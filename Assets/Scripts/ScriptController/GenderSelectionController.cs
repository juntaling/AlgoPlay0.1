using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GenderSelectionController : MonoBehaviour
{
    private static readonly string[] GenderNames = { "Male", "Female" };
    private static readonly Color SelectionTint = new Color(0.55f, 0.82f, 1f);
    private const float SelectedScaleMultiplier = 1.08f;
    private const float AnimationDuration = 0.18f;

    [SerializeField] private Button[] genderButtons;
    [SerializeField] private Button backButton;
    [SerializeField] private Button nextButton;

    private Vector3[] defaultScales;
    private Color[] defaultColors;
    private Coroutine[] animations;
    private TMP_Text nextButtonLabel;
    private int selectedGenderIndex = -1;
    private bool genderLocked;

    private void Awake()
    {
        if (!ValidateSetup())
        {
            enabled = false;
            return;
        }

        defaultScales = new Vector3[genderButtons.Length];
        defaultColors = new Color[genderButtons.Length];
        animations = new Coroutine[genderButtons.Length];
        for (int i = 0; i < genderButtons.Length; i++)
        {
            int genderIndex = i;
            defaultScales[i] = genderButtons[i].transform.localScale;
            defaultColors[i] = genderButtons[i].image.color;
            genderButtons[i].transition = Selectable.Transition.None;
            genderButtons[i].onClick.AddListener(() => SelectGender(genderIndex));
        }

        backButton.onClick.AddListener(GoBackToAccounts);
        nextButton.onClick.AddListener(SaveGenderSelection);
        nextButtonLabel = nextButton.GetComponentInChildren<TMP_Text>();

        if (!UserSelectionPreferences.HasSelectedAccount)
        {
            Debug.LogError("Gender selection requires a selected account.", this);
            enabled = false;
            return;
        }

        string savedGender = UserSelectionPreferences.GetGender();
        for (int i = 0; i < GenderNames.Length; i++)
        {
            if (GenderNames[i] == savedGender)
            {
                selectedGenderIndex = i;
                genderLocked = true;
                ApplySelectionImmediately(i);
                break;
            }
        }

        SetGenderButtonsInteractable(!genderLocked);
        nextButton.interactable = selectedGenderIndex >= 0;
        UpdateNextButtonLabel(genderLocked ? "Saved" : "Next >");
    }

    private bool ValidateSetup()
    {
        if (genderButtons == null || genderButtons.Length != GenderNames.Length ||
            backButton == null || nextButton == null)
        {
            Debug.LogError("GenderSelectionController is missing one or more button references.", this);
            return false;
        }

        for (int i = 0; i < genderButtons.Length; i++)
        {
            if (genderButtons[i] == null || genderButtons[i].image == null)
            {
                Debug.LogError($"Gender button {i + 1} or its image is missing.", this);
                return false;
            }
        }

        return true;
    }

    private void SelectGender(int genderIndex)
    {
        if (genderLocked)
        {
            return;
        }

        selectedGenderIndex = genderIndex;
        nextButton.interactable = true;
        UpdateNextButtonLabel("Next >");

        for (int i = 0; i < genderButtons.Length; i++)
        {
            if (animations[i] != null)
            {
                StopCoroutine(animations[i]);
            }

            animations[i] = StartCoroutine(AnimateButton(i, i == selectedGenderIndex));
        }
    }

    private IEnumerator AnimateButton(int genderIndex, bool selected)
    {
        Transform buttonTransform = genderButtons[genderIndex].transform;
        Vector3 startingScale = buttonTransform.localScale;
        Vector3 targetScale = selected
            ? defaultScales[genderIndex] * SelectedScaleMultiplier
            : defaultScales[genderIndex];
        Color startingColor = genderButtons[genderIndex].image.color;
        Color targetColor = selected ? SelectionTint : defaultColors[genderIndex];
        float elapsed = 0f;

        while (elapsed < AnimationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / AnimationDuration);
            float easedProgress = progress * progress * (3f - 2f * progress);
            buttonTransform.localScale = Vector3.Lerp(startingScale, targetScale, easedProgress);
            genderButtons[genderIndex].image.color = Color.Lerp(startingColor, targetColor, easedProgress);
            yield return null;
        }

        buttonTransform.localScale = targetScale;
        genderButtons[genderIndex].image.color = targetColor;
        animations[genderIndex] = null;
    }

    private void ApplySelectionImmediately(int selectedIndex)
    {
        for (int i = 0; i < genderButtons.Length; i++)
        {
            bool selected = i == selectedIndex;
            genderButtons[i].transform.localScale =
                selected ? defaultScales[i] * SelectedScaleMultiplier : defaultScales[i];
            genderButtons[i].image.color = selected ? SelectionTint : defaultColors[i];
        }
    }

    private void SaveGenderSelection()
    {
        if (selectedGenderIndex < 0)
        {
            return;
        }

        UserSelectionPreferences.SetGender(GenderNames[selectedGenderIndex]);
        genderLocked = true;
        SetGenderButtonsInteractable(false);
        UpdateNextButtonLabel("Saved");
        SceneManager.LoadScene("Main-Page");
    }

    private void GoBackToAccounts()
    {
        SceneManager.LoadScene("Accounts");
    }

    private void UpdateNextButtonLabel(string label)
    {
        if (nextButtonLabel != null)
        {
            nextButtonLabel.text = label;
        }
    }

    private void SetGenderButtonsInteractable(bool interactable)
    {
        for (int i = 0; i < genderButtons.Length; i++)
        {
            genderButtons[i].interactable = interactable;
        }
    }
}
