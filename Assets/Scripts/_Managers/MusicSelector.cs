using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicSelector : MonoBehaviour
{
    [SerializeField] private AudioClip[] audioClips;

    public static MusicSelector Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ChangeMusic(scene.name);
    }

    public void ChangeMusic(string name)
    {
        switch (name)
        {
            case "Menu":
            case "OptionsUI":
                PlayManager.Instance.PlayMusic(audioClips[0], transform, 1.0f);
                break;
            case "Map 1":
                PlayManager.Instance.PlayMusic(audioClips[1], transform, 1.0f);
                break;
            case "Map 2":
                PlayManager.Instance.PlayMusic(audioClips[2], transform, 1.0f);
                break;
            case "TestScene":
                PlayManager.Instance.PlayMusic(audioClips[1], transform, 1.0f);
                break;
        }
    }
}
