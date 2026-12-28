using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DifficultySelectionController : MonoBehaviour
{
    private static readonly string[] DifficultyNames = { "Beginner", "Intermediate", "Expert" };
    private static readonly Color SelectedColor = new Color(0.45f, 0.75f, 1f);

    [SerializeField] private Button[] difficultyButtons;
    [SerializeField] private Button backButton;
    [SerializeField] private Button nextButton;

    private Color[] defaultButtonColors;
    private int selectedDifficultyIndex = -1;
    private bool difficultyLocked;

    private void Awake()
    {
        if (!ValidateSetup())
        {
            enabled = false;
            return;
        }

        if (!UserSelectionPreferences.HasSelectedAccount)
        {
            Debug.LogError("Difficulty selection requires a selected account.", this);
            enabled = false;
            return;
        }

        defaultButtonColors = new Color[difficultyButtons.Length];
        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            int difficultyIndex = i;
            defaultButtonColors[i] = difficultyButtons[i].image.color;
            difficultyButtons[i].transition = Selectable.Transition.None;
            difficultyButtons[i].onClick.AddListener(() => SelectDifficulty(difficultyIndex));
        }

        backButton.onClick.AddListener(GoBackToAccounts);
        nextButton.onClick.AddListener(GoToGenderSelection);

        string savedDifficulty = UserSelectionPreferences.GetDifficulty();
        for (int i = 0; i < DifficultyNames.Length; i++)
        {
            if (DifficultyNames[i] == savedDifficulty)
            {
                SelectDifficulty(i);
                difficultyLocked = true;
                SetDifficultyButtonsInteractable(false);
                break;
            }
        }

        nextButton.interactable = selectedDifficultyIndex >= 0;
    }

    private bool ValidateSetup()
    {
        if (difficultyButtons == null || difficultyButtons.Length != DifficultyNames.Length ||
            backButton == null || nextButton == null)
        {
            Debug.LogError("DifficultySelectionController is missing one or more button references.", this);
            return false;
        }

        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            if (difficultyButtons[i] == null || difficultyButtons[i].image == null)
            {
                Debug.LogError($"Difficulty button {i + 1} or its image is missing.", this);
                return false;
            }
        }

        return true;
    }

    private void SelectDifficulty(int difficultyIndex)
    {
        if (difficultyLocked)
        {
            return;
        }

        selectedDifficultyIndex = difficultyIndex;
        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            difficultyButtons[i].image.color =
                i == selectedDifficultyIndex ? SelectedColor : defaultButtonColors[i];
        }

        nextButton.interactable = true;
    }

    private void GoBackToAccounts()
    {
        SceneManager.LoadScene("Accounts");
    }

    private void GoToGenderSelection()
    {
        if (selectedDifficultyIndex < 0)
        {
            return;
        }

        UserSelectionPreferences.SetDifficulty(DifficultyNames[selectedDifficultyIndex]);
        difficultyLocked = true;
        SetDifficultyButtonsInteractable(false);
        SceneManager.LoadScene("Gender");
    }

    private void SetDifficultyButtonsInteractable(bool interactable)
    {
        for (int i = 0; i < difficultyButtons.Length; i++)
        {
            difficultyButtons[i].interactable = interactable;
        }
    }
}
