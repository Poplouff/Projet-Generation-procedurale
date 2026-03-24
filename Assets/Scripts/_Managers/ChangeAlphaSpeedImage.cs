using UnityEngine;
using UnityEngine.UI;
using System.Collections;


public class ChangeAlphaSpeedImage : MonoBehaviour
{
    [Header("Add the flash image here")]
    [SerializeField] private Image flashImage = null;

    [SerializeField] private float fadeDuration;
    private float actualFadeDuration = 0.0f;
    

    [Header("Audio Name")]
    [SerializeField] private AudioClip hurtAudio = null;

    public static ChangeAlphaSpeedImage Instance;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void UpdateFlashhUI()
    {
        //PlayManager.Instance.PlaySound(hurtAudio, transform, 1.0f);
        //StartCoroutine(FadeFlash());
    }

    private IEnumerator FadeFlash()
    {
        Color splatterAlpha = flashImage.color;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            float t = elapsed / fadeDuration;
            splatterAlpha.a = Mathf.Clamp01(1f - t) - 0.5f;
            flashImage.color = splatterAlpha;
            elapsed += Time.deltaTime;
            yield return null;
        }

        splatterAlpha.a = 0f;
        flashImage.color = splatterAlpha;
    }
}
