using UnityEngine;

public static class UserSelectionPreferences
{
    private const string SelectedAccountKey = "selectedAccountName";
    private const string DifficultyKeyPrefix = "selectedDifficulty_";
    private const string GenderKeyPrefix = "selectedGender_";

    public static bool HasSelectedAccount =>
        !string.IsNullOrWhiteSpace(PlayerPrefs.GetString(SelectedAccountKey, string.Empty));

    public static string GetDifficulty()
    {
        return GetForSelectedAccount(DifficultyKeyPrefix);
    }

    public static void SetDifficulty(string difficulty)
    {
        SetForSelectedAccount(DifficultyKeyPrefix, difficulty);
    }

    public static string GetGender()
    {
        return GetForSelectedAccount(GenderKeyPrefix);
    }

    public static void SetGender(string gender)
    {
        SetForSelectedAccount(GenderKeyPrefix, gender);
    }

    public static void DeleteForAccount(string accountName)
    {
        string accountKey = NormalizeAccountName(accountName);
        PlayerPrefs.DeleteKey(DifficultyKeyPrefix + accountKey);
        PlayerPrefs.DeleteKey(GenderKeyPrefix + accountKey);
    }

    private static string GetForSelectedAccount(string keyPrefix)
    {
        return PlayerPrefs.GetString(GetSelectedAccountKey(keyPrefix), string.Empty);
    }

    private static void SetForSelectedAccount(string keyPrefix, string value)
    {
        PlayerPrefs.SetString(GetSelectedAccountKey(keyPrefix), value);
        PlayerPrefs.Save();
    }

    private static string GetSelectedAccountKey(string keyPrefix)
    {
        string selectedAccount = PlayerPrefs.GetString(SelectedAccountKey, string.Empty);
        if (string.IsNullOrWhiteSpace(selectedAccount))
        {
            throw new System.InvalidOperationException("A selected account is required to save user selections.");
        }

        return keyPrefix + NormalizeAccountName(selectedAccount);
    }

    private static string NormalizeAccountName(string accountName)
    {
        return accountName.Trim().ToUpperInvariant();
    }
}
