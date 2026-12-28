using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelingSceneButtons : MonoBehaviour
{
    [SerializeField] private Button backButton;
    [SerializeField] private Button[] feedbackButtons;
    [SerializeField, Min(1f)] private float clickScale = 1.12f;
    [SerializeField, Min(0.01f)] private float halfAnimationDuration = 0.09f;

    private readonly Dictionary<Button, Vector3> originalScales = new Dictionary<Button, Vector3>();
    private readonly Dictionary<Button, Coroutine> activeAnimations = new Dictionary<Button, Coroutine>();
    private readonly Dictionary<Button, UnityAction> feedbackListeners = new Dictionary<Button, UnityAction>();
    private bool isReturning;

    private void Awake()
    {
        if (backButton == null)
        {
            Debug.LogError("LevelingSceneButtons requires the Back button.", this);
            enabled = false;
            return;
        }

        originalScales[backButton] = backButton.transform.localScale;
        backButton.onClick.AddListener(ReturnToMainPage);

        foreach (Button button in feedbackButtons)
        {
            if (button == null)
            {
                Debug.LogError("LevelingSceneButtons has an unassigned feedback button.", this);
                enabled = false;
                RemoveListeners();
                return;
            }

            if (button == backButton || feedbackListeners.ContainsKey(button))
            {
                Debug.LogError("LevelingSceneButtons contains a duplicate button reference.", this);
                enabled = false;
                RemoveListeners();
                return;
            }

            originalScales.Add(button, button.transform.localScale);
            UnityAction listener = () => PlayClickAnimation(button);
            feedbackListeners.Add(button, listener);
            button.onClick.AddListener(listener);
        }
    }

    private void OnDestroy()
    {
        RemoveListeners();
    }

    private void ReturnToMainPage()
    {
        if (isReturning)
        {
            return;
        }

        isReturning = true;
        backButton.interactable = false;
        StartButtonAnimation(backButton, true);
    }

    private void PlayClickAnimation(Button button)
    {
        StartButtonAnimation(button, false);
    }

    private void StartButtonAnimation(Button button, bool loadMainPageAfterAnimation)
    {
        if (activeAnimations.TryGetValue(button, out Coroutine activeAnimation))
        {
            StopCoroutine(activeAnimation);
        }

        activeAnimations[button] = StartCoroutine(
            AnimateButton(button, originalScales[button], loadMainPageAfterAnimation));
    }

    private IEnumerator AnimateButton(Button button, Vector3 originalScale, bool loadMainPageAfterAnimation)
    {
        Vector3 pressedScale = originalScale * clickScale;
        yield return ScaleButton(button.transform, originalScale, pressedScale);
        yield return ScaleButton(button.transform, pressedScale, originalScale);
        activeAnimations.Remove(button);

        if (loadMainPageAfterAnimation)
        {
            SceneManager.LoadScene("Main-Page");
        }
    }

    private IEnumerator ScaleButton(Transform buttonTransform, Vector3 startScale, Vector3 endScale)
    {
        float elapsed = 0f;
        while (elapsed < halfAnimationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / halfAnimationDuration);
            float easedProgress = progress * progress * (3f - 2f * progress);
            buttonTransform.localScale = Vector3.LerpUnclamped(startScale, endScale, easedProgress);
            yield return null;
        }

        buttonTransform.localScale = endScale;
    }

    private void RemoveListeners()
    {
        if (backButton != null)
        {
            backButton.onClick.RemoveListener(ReturnToMainPage);
        }

        foreach (KeyValuePair<Button, UnityAction> entry in feedbackListeners)
        {
            if (entry.Key != null)
            {
                entry.Key.onClick.RemoveListener(entry.Value);
            }
        }
    }
}
