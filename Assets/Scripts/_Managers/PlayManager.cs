using UnityEngine;

public class PlayManager : MonoBehaviour
{
    [SerializeField] private AudioSource _soundFXObject;
    [SerializeField] private AudioSource _musicFXObject;


    public static PlayManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void PlaySound(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(_soundFXObject, spawnTransform.position, Quaternion.identity);
        
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }

    public void PlayMusic(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource musicSource = Instantiate(_musicFXObject, Vector3.zero, Quaternion.identity);
        musicSource.clip = audioClip;
        musicSource.volume = volume;
        musicSource.loop = true;
        musicSource.Play();

    }
}
