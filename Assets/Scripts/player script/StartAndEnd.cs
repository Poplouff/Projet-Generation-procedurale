using UnityEngine;

public class StartAndEnd : MonoBehaviour
{
    private LevelManager LoadLevel;
    private Timer timer;
    private LevelManager LevelManager;
    private void Awake()
    {
        timer = GameObject.Find("[GlobalManager]").GetComponentInChildren<Timer>();
        LevelManager = GameObject.Find("[GlobalManager]").GetComponentInChildren<LevelManager>();
        timer.StartTime();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("nextLevel"))
        {
            LoadLevel = new LevelManager();

            float timeToFinish = timer.GetTime();
            SaveSystem.SaveLevelTime(LevelManager.GetLevel(), timeToFinish);

            LoadLevel.LoadingScene("Menu", false, false);
        }
    }
}
