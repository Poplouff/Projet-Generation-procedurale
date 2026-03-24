using UnityEngine;
using UnityEngine.UI;

public class LevelButtonLock : MonoBehaviour
{
    [Header("Références")]
    public Button levelButton;

    [Header("Paramètres du niveau")]
    public int levelIndex;
    public string playerPrefKey = "LevelUnlocked";

    [Header("Apparence")]
    public Color lockedColor = Color.gray;     // Couleur quand le bouton est verrouillé
    public Color unlockedColor = Color.white;  // Couleur normale quand le bouton est débloqué

    private Image buttonImage;

    private void Awake()
    {
        if (levelButton == null)
            levelButton = GetComponent<Button>();

        buttonImage = levelButton.GetComponent<Image>();
    }

    private void Start()
    {
        CheckUnlockStatus();
    }

    private void CheckUnlockStatus()
    {
        int unlockedLevel = PlayerPrefs.GetInt(playerPrefKey, 1);

        bool isUnlocked = levelIndex <= unlockedLevel;

        levelButton.interactable = isUnlocked;

        if (buttonImage != null)
            buttonImage.color = isUnlocked ? unlockedColor : lockedColor;
    }

    public void Refresh()
    {
        CheckUnlockStatus();
    }
}
