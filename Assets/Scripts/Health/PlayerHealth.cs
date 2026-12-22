using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class PlayerHealth : BaseHealth
{
    [Header("Player things")]
    [SerializeField] private Transform respawnTf;
    [SerializeField] private Image healthBarFiller;
    [SerializeField] private float healthBarUpdateSpeed = 5;

    [SerializeField] private UnityEvent onDeath;

    private FirstPersonController fpController;

    private void Awake()
    {
        fpController = GetComponent<FirstPersonController>();
    }

    protected override void Death()
    {
        fpController.isDead = true;
        fpController.input = Vector3.zero;
        onDeath.Invoke();
    }

    public void Respawn()
    {
        currentHealth = maxHealth;
        transform.position = respawnTf.position;
        transform.rotation = Quaternion.Euler(0, respawnTf.rotation.y, 0);
        fpController.isDead = false;

        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        float healthBarNewValue = (float)currentHealth / maxHealth;

        //LeanTween.value(healthBarFiller.fillAmount, healthBarNewValue, 0.1f);
        healthBarFiller.fillAmount = healthBarNewValue;
    }

    public override void TakeDamage(int damage, elementType damageElement = elementType.neutral)
    {
        base.TakeDamage(damage, damageElement);

        if (currentHealth >= 0)
        {
            UpdateHealthBar();
        }
    }
}
