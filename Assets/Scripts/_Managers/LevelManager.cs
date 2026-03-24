using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public string[] allScenesNames;
    public Canvas LevelCanvas;
    public Canvas MenuCanvas;
    private int currentlevel;

    public TextMeshProUGUI time;

    public int GetLevel() => currentlevel;

    public void LoadLevelCanva(int _level)
    {
        LevelCanvas.gameObject.SetActive(true);
        MenuCanvas.gameObject.SetActive(false);
        currentlevel = _level;
        ChargeTimeRecord();
    }

    public void LoadMenuCanva()
    {
        MenuCanvas.gameObject.SetActive(true);
        LevelCanvas.gameObject.SetActive(false);
    }

    public void LoadLevel()
    {
        LoadGameScene(allScenesNames[currentlevel]);
    }

    public void LoadingScene(string sceneName, bool allowCursorSwitch, bool lockCursorAfterLoad)
    {
        SceneManager.LoadScene(sceneName);

        var cursorManager = CursorManager.Instance ?? FindFirstObjectByType<CursorManager>();

        cursorManager.SetLockPermission(allowCursorSwitch);
        cursorManager.ApplyCursorState(lockCursorAfterLoad);
    }

    public void LoadGameScene(string sceneName)
    {
        LoadingScene(sceneName, true, true);
    }

    public void LoadMenuScene(string sceneName)
    {
        LoadingScene(sceneName, false, false);
    }

    private void ChargeTimeRecord()
    {
        float bestTime = SaveSystem.LoadLevelTime(currentlevel);

        if (bestTime > 0f)
        {
            int minutes = Mathf.FloorToInt(bestTime / 60f);
            int seconds = Mathf.FloorToInt(bestTime % 60f);
            int milliseconds = Mathf.FloorToInt((bestTime * 100f) % 100f);

            time.text = $"{minutes:00}:{seconds:00}:{milliseconds:00}";
        }
        else
        {
            time.text = "--:--:--";
        }
    }


    private bool IsSceneLoaded(string sceneName)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        return scene.isLoaded;
    }
}
