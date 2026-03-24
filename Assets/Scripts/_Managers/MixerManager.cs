using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer;
    private Slider _slider;

    private void Start()
    {
        _slider = GetComponent<Slider>();
    }

    public void SetMusicVolume(float value)
    {
        _audioMixer.SetFloat("MusicVolume", value);
    }

    public void SetMasterVolume(float value)
    {
        _audioMixer.SetFloat("MasterVolume", value);
    }

    public void SetSoundFXVolume(float value)
    {
        _audioMixer.SetFloat("SFXVolume", value);
    }
}
