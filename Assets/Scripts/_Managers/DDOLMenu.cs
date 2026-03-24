using Unity.Properties;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DDOLMenu : MonoBehaviour
{
    private void Awake()
    {
        GameObject[] existing = GameObject.FindGameObjectsWithTag("MusicObject");
        if (existing.Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        if (SceneManager.GetActiveScene().name == "Menu")
        {
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
