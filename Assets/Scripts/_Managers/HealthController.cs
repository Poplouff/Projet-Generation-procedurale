using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    [Header("Add the Splatter image here")]
    [SerializeField] private Image redSplatterImage = null;

    [Header("Add the Splatter image here")]
    [SerializeField] private Image hurtImage = null;
    [SerializeField] private float hurtTimer = 0.1f;

    [Header("Audio Name")]
    [SerializeField] private AudioClip hurtAudio = null;
    private AudioSource healthAudioSource;

    public static HealthController Instance;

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
    private void Start()
    {
    }

    public void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        Color splatterAlpha = redSplatterImage.color;
        splatterAlpha.a = Mathf.Clamp01(1f - (currentHealth / maxHealth)); ;
        redSplatterImage.color = splatterAlpha;
    }

    public IEnumerator HurtFlash()
    {
        hurtImage.enabled = true;
        PlayManager.Instance.PlaySound(hurtAudio, transform, 1.0f);
        yield return new WaitForSeconds(hurtTimer);
        hurtImage.enabled = false;
    }
}
