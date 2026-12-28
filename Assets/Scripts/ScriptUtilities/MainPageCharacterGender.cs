using System;
using UnityEngine;
using UnityEngine.UI;

public class MainPageCharacterGender : MonoBehaviour
{
    [SerializeField] private Image characterImage;
    [SerializeField] private Sprite maleIntro;
    [SerializeField] private Sprite femaleIntro;

    private void Start()
    {
        if (characterImage == null)
        {
            Debug.LogError("The Main-Page character image is not assigned.", this);
            return;
        }

        if (!UserSelectionPreferences.HasSelectedAccount)
        {
            Debug.LogWarning("Cannot choose the Main-Page character because no account is selected.", this);
            return;
        }

        string gender = UserSelectionPreferences.GetGender();
        if (string.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase))
        {
            SetCharacter(maleIntro, "Male-Intro");
        }
        else if (string.Equals(gender, "Female", StringComparison.OrdinalIgnoreCase))
        {
            SetCharacter(femaleIntro, "Female-Intro");
        }
        else
        {
            Debug.LogWarning($"Cannot choose the Main-Page character for the saved gender '{gender}'.", this);
        }
    }

    private void SetCharacter(Sprite sprite, string spriteName)
    {
        if (sprite == null)
        {
            Debug.LogError($"The {spriteName} sprite is not assigned.", this);
            return;
        }

        characterImage.sprite = sprite;
    }
}
