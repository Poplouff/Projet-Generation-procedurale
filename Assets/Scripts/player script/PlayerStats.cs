using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int _damage;
    [SerializeField] private float _health;
    [SerializeField] private float _maxHealth;

    [Header("Heal Timer")]
    [SerializeField] private float healCooldown = 3.0f;
    [SerializeField] private float maxHealCooldown = 3.0f;
    [SerializeField] private bool startCooldown = false;
    [SerializeField] private bool canRegen = false;
    [SerializeField] private float regenRate = 10.0f;

    [SerializeField] private AudioClip _damageSoundClip;

    private void Update()
    {
        UpdateTimerRegen();
    }

    private void UpdateTimerRegen()
    {
        if (startCooldown)
        {
            healCooldown -= Time.deltaTime;

            if (healCooldown <= 0)
            {
                canRegen = true;
                startCooldown = false;
            }
        }

        if (canRegen)
        {
            if (_health <= _maxHealth - 0.01f)
            {
                _health += Time.deltaTime * regenRate;
                HealthController.Instance.UpdateHealthUI(_health, _maxHealth);
            }
            else
            {
                _health = _maxHealth;
                healCooldown = maxHealCooldown;
                HealthController.Instance.UpdateHealthUI(_health, _maxHealth);
                canRegen = false;
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0) return;
        if (damage > _health) damage = _health;

        canRegen = false;
        StartCoroutine(HealthController.Instance.HurtFlash());
        _health -= damage;
        HealthController.Instance.UpdateHealthUI(_health, _maxHealth);
        healCooldown = maxHealCooldown;
        startCooldown = true;

        PlayManager.Instance.PlaySound(_damageSoundClip, transform, 1.0f);

        if (_health <= 0) SceneManager.LoadScene("Map 1");
    }

    public int GetDamage() { return _damage; }

    public float GetHealth() { return _health; }
    public void SetHealth(float newHealth) { _health = newHealth; }
}
