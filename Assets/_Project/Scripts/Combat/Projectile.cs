using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [Header("Estadísticas Base")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float hitDistance = 0.15f;

    [Header("Rotación hacia el Objetivo")]
    [SerializeField] private bool rotateTowardsTarget = false;
    [Tooltip("0 si el sprite original apunta a la derecha, -90 si apunta arriba, 180 a la izquierda, 90 abajo.")]
    [SerializeField] private float rotationAngleOffset = 0f;

    [Header("Efecto de Ralentización (Opcional)")]
    [SerializeField] private bool applySlow = false;
    [SerializeField, Range(0.1f, 0.95f)] private float slowMultiplier = 0.55f;
    [SerializeField] private float slowDuration = 2.5f;

    [Header("Efecto de Quemadura (Opcional)")]
    [SerializeField] private bool applyBurn = false;
    [SerializeField] private int burnDamagePerTick = 1;
    [SerializeField] private float burnTickInterval = 0.8f;
    [SerializeField] private float burnDuration = 3.2f;

    [Header("Efectos Visuales")]
    [SerializeField] private GameObject hitEffectPrefab;

    private Rigidbody2D rb;
    private Transform target;
    private Collider2D targetCollider;
    private int totalDamage;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        totalDamage = damage;
    }

    private void FixedUpdate()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 currentPos = rb.position;
        Vector2 targetPos = GetTargetAimPosition();
        Vector2 nextPos = Vector2.MoveTowards(currentPos, targetPos, speed * Time.fixedDeltaTime);

        RotateTowards(targetPos, false);
        rb.MovePosition(nextPos);

        if (Vector2.Distance(nextPos, targetPos) <= hitDistance)
        {
            HitTarget();
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        targetCollider = null;

        if (target != null)
        {
            target.TryGetComponent(out targetCollider);

            if (rb != null)
            {
                // Orientación instantánea al aparecer para evitar un fotograma sin rotar
                RotateTowards(GetTargetAimPosition(), true);
            }
        }
    }

    public void AddBonusDamage(int bonusDamage)
    {
        totalDamage = Mathf.Max(1, damage + bonusDamage);
    }

    private Vector2 GetTargetAimPosition()
    {
        // Usa el centro real del collider si está activo para apuntar al torso y respetar la escala del enemigo
        if (targetCollider != null && targetCollider.enabled)
        {
            return targetCollider.bounds.center;
        }

        return target != null ? (Vector2)target.position : rb.position;
    }

    private void RotateTowards(Vector2 targetPos, bool immediate)
    {
        if (!rotateTowardsTarget)
        {
            return;
        }

        Vector2 direction = targetPos - rb.position;
        if (direction.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + rotationAngleOffset;

        if (immediate)
        {
            rb.rotation = angle;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            rb.MoveRotation(angle);
        }
    }

    private void HitTarget()
    {
        if (target != null)
        {
            if (hitEffectPrefab != null)
            {
                Vector2 aimPos = GetTargetAimPosition();
                Vector3 effectPos = new Vector3(aimPos.x, aimPos.y, 0f);
                GameObject effectInstance = Instantiate(hitEffectPrefab, effectPos, Quaternion.identity);

                if (effectInstance.TryGetComponent(out TimedEffect timedEffect))
                {
                    timedEffect.SetFollowTarget(target);
                }
            }

            bool targetStillAlive = true;

            if (target.TryGetComponent(out EnemyHealth enemyHealth))
            {
                enemyHealth.TakeDamage(totalDamage);
                targetStillAlive = enemyHealth.CurrentHealth > 0;

                if (applyBurn && targetStillAlive)
                {
                    enemyHealth.ApplyBurn(burnDamagePerTick, burnTickInterval, burnDuration);
                }
            }

            if (applySlow && targetStillAlive && target.TryGetComponent(out EnemyMovement enemyMovement))
            {
                enemyMovement.ApplySlow(slowMultiplier, slowDuration);
            }
        }

        Destroy(gameObject);
    }
}