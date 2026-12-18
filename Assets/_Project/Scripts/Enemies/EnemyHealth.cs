using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Configuración de Vida")]
    [SerializeField] private int maxHealth = 3;

    [Header("Recompensa Económica")]
    [SerializeField] private int goldReward = 10;

    private int currentHealth;
    private EnemyMovement enemyMovement;

    private bool isBurning = false;
    private int burnDamagePerTick = 1;
    private float burnTickInterval = 0.8f;
    private float burnRemainingTime = 0f;
    private float burnTickTimer = 0f;

    public event Action<int, int> OnHealthChanged;
    public static event Action<Vector3, int> OnAnyEnemyKilled;
    public event Action OnDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
        TryGetComponent(out enemyMovement);
    }

    private void Update()
    {
        if (!isBurning || currentHealth <= 0)
        {
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        burnRemainingTime -= Time.deltaTime;
        burnTickTimer -= Time.deltaTime;

        if (burnTickTimer <= 0f)
        {
            burnTickTimer += burnTickInterval;
            TakeDamage(burnDamagePerTick);

            if (currentHealth <= 0)
            {
                return;
            }
        }

        if (burnRemainingTime <= 0f)
        {
            isBurning = false;

            if (enemyMovement != null)
            {
                enemyMovement.SetBurningVisual(false);
            }
        }
    }

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public int GoldReward => goldReward;
    public bool IsBurning => isBurning;

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void ApplyBurn(int damagePerTick, float tickInterval, float duration)
    {
        if (currentHealth <= 0 || damagePerTick <= 0 || duration <= 0f)
        {
            return;
        }

        float safeInterval = Mathf.Max(0.1f, tickInterval);

        if (isBurning)
        {
            burnDamagePerTick = Mathf.Max(burnDamagePerTick, damagePerTick);
            burnTickInterval = Mathf.Min(burnTickInterval, safeInterval);
            burnRemainingTime = Mathf.Max(burnRemainingTime, duration);
        }
        else
        {
            isBurning = true;
            burnDamagePerTick = damagePerTick;
            burnTickInterval = safeInterval;
            burnRemainingTime = duration;
            burnTickTimer = safeInterval;

            if (enemyMovement != null)
            {
                enemyMovement.SetBurningVisual(true);
            }
        }
    }

    private void Die()
    {
        isBurning = false;
        OnDeath?.Invoke();

        if (goldReward > 0)
        {
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddGold(goldReward);
            }

            OnAnyEnemyKilled?.Invoke(transform.position, goldReward);
        }

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnEnemyDefeated();
        }

        Destroy(gameObject);
    }
}