using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private static readonly Color CorrectColor = new Color(0.55f, 0.9f, 0.58f);
    private static readonly Color IncorrectColor = new Color(0.95f, 0.55f, 0.55f);

    [SerializeField] private TMP_Text questionField;
    [SerializeField] private TMP_Text bannerText;
    [SerializeField] private Button[] answerButtons;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Question[] questions;
    [SerializeField] private string quizTitle = "Algorithms Quiz";

    private Color[] defaultButtonColors;
    private int[] selectedAnswers;
    private int currentQuestionIndex;

    private void Awake()
    {
        if (!ValidateSetup())
        {
            enabled = false;
            return;
        }

        selectedAnswers = new int[questions.Length];
        for (int i = 0; i < selectedAnswers.Length; i++)
        {
            selectedAnswers[i] = -1;
        }

        defaultButtonColors = new Color[answerButtons.Length];
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int answerIndex = i;
            defaultButtonColors[i] = answerButtons[i].image.color;
            answerButtons[i].transition = Selectable.Transition.None;
            answerButtons[i].onClick.AddListener(() => SelectAnswer(answerIndex));
        }

        nextButton.onClick.AddListener(ShowNextQuestion);
        backButton.onClick.AddListener(ShowPreviousQuestion);

        bannerText.text = quizTitle;
        ShowQuestion();
    }

    private bool ValidateSetup()
    {
        if (questionField == null || bannerText == null || nextButton == null ||
            backButton == null || answerButtons == null || answerButtons.Length == 0)
        {
            Debug.LogError("GameManager is missing one or more quiz UI references.", this);
            return false;
        }

        if (questions == null || questions.Length == 0)
        {
            Debug.LogError("GameManager needs at least one question.", this);
            return false;
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (answerButtons[i] == null || answerButtons[i].image == null ||
                answerButtons[i].GetComponentInChildren<TMP_Text>() == null)
            {
                Debug.LogError($"Answer button {i + 1}, its image, or its text label is missing.", this);
                return false;
            }
        }

        for (int i = 0; i < questions.Length; i++)
        {
            Question question = questions[i];
            if (question == null || string.IsNullOrWhiteSpace(question.questionText) ||
                question.answerChoices == null || question.answerChoices.Length != answerButtons.Length ||
                question.correctAnswerIndex < 0 || question.correctAnswerIndex >= answerButtons.Length)
            {
                Debug.LogError($"Question {i + 1} must have question text, one choice per answer button, and a valid correct answer index.", this);
                return false;
            }

            for (int choiceIndex = 0; choiceIndex < question.answerChoices.Length; choiceIndex++)
            {
                if (string.IsNullOrWhiteSpace(question.answerChoices[choiceIndex]))
                {
                    Debug.LogError($"Question {i + 1} has an empty answer choice at index {choiceIndex}.", this);
                    return false;
                }
            }
        }

        return true;
    }

    private void ShowQuestion()
    {
        Question question = questions[currentQuestionIndex];
        questionField.text = question.questionText;
        backButton.gameObject.SetActive(currentQuestionIndex > 0);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].GetComponentInChildren<TMP_Text>().text = question.answerChoices[i];
            answerButtons[i].image.color = defaultButtonColors[i];
            answerButtons[i].interactable = true;
        }

        bool answered = selectedAnswers[currentQuestionIndex] >= 0;
        TMP_Text nextButtonLabel = nextButton.GetComponentInChildren<TMP_Text>();
        if (nextButtonLabel != null)
        {
            nextButtonLabel.text = currentQuestionIndex == questions.Length - 1 && answered
                ? "Finish"
                : "Next >";
        }

        nextButton.interactable = answered;
        if (answered)
        {
            ShowAnswerFeedback(selectedAnswers[currentQuestionIndex]);
            ShowQuizResultIfComplete();
        }
    }

    private void SelectAnswer(int selectedAnswerIndex)
    {
        if (selectedAnswers[currentQuestionIndex] >= 0)
        {
            return;
        }

        selectedAnswers[currentQuestionIndex] = selectedAnswerIndex;
        ShowAnswerFeedback(selectedAnswerIndex);
        nextButton.interactable = true;
        ShowQuizResultIfComplete();
    }

    private void ShowAnswerFeedback(int selectedAnswerIndex)
    {
        int correctAnswerIndex = questions[currentQuestionIndex].correctAnswerIndex;
        answerButtons[selectedAnswerIndex].image.color =
            selectedAnswerIndex == correctAnswerIndex ? CorrectColor : IncorrectColor;

        if (selectedAnswerIndex != correctAnswerIndex)
        {
            answerButtons[correctAnswerIndex].image.color = CorrectColor;
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].interactable = false;
        }
    }

    private void ShowQuizResultIfComplete()
    {
        for (int i = 0; i < selectedAnswers.Length; i++)
        {
            if (selectedAnswers[i] < 0)
            {
                return;
            }
        }

        int score = 0;
        for (int i = 0; i < questions.Length; i++)
        {
            if (selectedAnswers[i] == questions[i].correctAnswerIndex)
            {
                score++;
            }
        }

        questionField.text = $"Quiz complete!\nScore: {score} / {questions.Length}";
        TMP_Text nextButtonLabel = nextButton.GetComponentInChildren<TMP_Text>();
        if (nextButtonLabel != null)
        {
            nextButtonLabel.text = "Finish";
        }
    }

    private void ShowNextQuestion()
    {
        if (selectedAnswers[currentQuestionIndex] < 0)
        {
            return;
        }

        if (currentQuestionIndex < questions.Length - 1)
        {
            currentQuestionIndex++;
            ShowQuestion();
            return;
        }

        RestartQuiz();
    }

    private void RestartQuiz()
    {
        for (int i = 0; i < selectedAnswers.Length; i++)
        {
            selectedAnswers[i] = -1;
        }

        currentQuestionIndex = 0;
        ShowQuestion();
    }

    private void ShowPreviousQuestion()
    {
        if (currentQuestionIndex <= 0)
        {
            return;
        }

        currentQuestionIndex--;
        ShowQuestion();
    }
}
