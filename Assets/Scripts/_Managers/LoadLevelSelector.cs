using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class LoadLevelSelector : MonoBehaviour
{
    public string levelSelector;
    private PlayerInputActions playerInputActions;
    //private string UIScene = "UIScene";

    [SerializeField] private AudioClip[] audioClips;

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();

    }

    private void OnEnable()
    {
        playerInputActions.Player.Enable();
        playerInputActions.Player.echap.performed += OnEchap;
    }

    private void OnDisable()
    {
        playerInputActions.Player.echap.performed -= OnEchap;
        playerInputActions.Player.Disable();
    }

    private void OnEchap(InputAction.CallbackContext context)
    {
        if (SceneManager.GetActiveScene().name == "Menu") return;

        if (context.performed)
        {
            if (SceneManager.GetSceneByName(levelSelector).isLoaded)
            {
                UnloadScene();
            }
            else
            {
                LoadScene();
            }
        }
    }

    public void LoadScene()
    {
        SceneManager.LoadScene(levelSelector, LoadSceneMode.Additive);
    }

    public void UnloadScene()
    {
        SceneManager.UnloadSceneAsync(levelSelector);
    }
}

