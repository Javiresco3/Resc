using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Configuración de Ruta y Movimiento")]
    [SerializeField] private WaypointPath targetPath;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float reachThreshold = 0.05f;

    [Header("Combate")]
    [SerializeField] private int damageToBase = 1;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Tooltip("Marca esta casilla si el sprite original de la textura mira hacia la derecha.")]
    [SerializeField] private bool facesRightByDefault = true;

    [Header("Estados Alterados (Tintes Visuales)")]
    [SerializeField] private Color slowedTintColor = new Color(0.55f, 0.85f, 1f, 1f);
    [SerializeField] private Color burnTintColor = new Color(1f, 0.45f, 0.2f, 1f);

    private int currentWaypointIndex = 0;
    private Transform currentTarget;
    private float slowMultiplier = 1f;
    private float slowTimer = 0f;
    private bool isSlowed = false;
    private bool isBurning = false;
    private Color originalColor = Color.white;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void Start()
    {
        if (targetPath == null || targetPath.WaypointCount == 0)
        {
            return;
        }

        InitTarget();
    }

    private void Update()
    {
        if (currentTarget == null)
        {
            return;
        }

        UpdateSlowState();

        float effectiveSpeed = moveSpeed * slowMultiplier;
        transform.position = Vector3.MoveTowards(
            transform.position,
            currentTarget.position,
            effectiveSpeed * Time.deltaTime
        );

        UpdateFacingDirection();

        if (Vector3.Distance(transform.position, currentTarget.position) <= reachThreshold)
        {
            currentWaypointIndex++;

            if (currentWaypointIndex >= targetPath.WaypointCount)
            {
                ReachEnd();
            }
            else
            {
                currentTarget = targetPath.GetWaypoint(currentWaypointIndex);
            }
        }
    }

    public bool IsSlowed => isSlowed;
    public bool IsBurning => isBurning;

    public void SetPath(WaypointPath path)
    {
        targetPath = path;
        currentWaypointIndex = 0;

        if (targetPath != null && targetPath.WaypointCount > 0)
        {
            InitTarget();
        }
    }

    public void ApplySlow(float newSpeedMultiplier, float duration)
    {
        if (duration <= 0f)
        {
            return;
        }

        float clampedMultiplier = Mathf.Clamp(newSpeedMultiplier, 0.1f, 1f);

        if (isSlowed)
        {
            slowMultiplier = Mathf.Min(slowMultiplier, clampedMultiplier);
            slowTimer = Mathf.Max(slowTimer, duration);
        }
        else
        {
            slowMultiplier = clampedMultiplier;
            slowTimer = duration;
            isSlowed = true;
        }

        RefreshVisualTint();
    }

    public void SetBurningVisual(bool burning)
    {
        if (isBurning == burning)
        {
            return;
        }

        isBurning = burning;
        RefreshVisualTint();
    }

    private void UpdateSlowState()
    {
        if (!isSlowed)
        {
            return;
        }

        slowTimer -= Time.deltaTime;
        if (slowTimer <= 0f)
        {
            isSlowed = false;
            slowMultiplier = 1f;
            slowTimer = 0f;
            RefreshVisualTint();
        }
    }

    private void RefreshVisualTint()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (isSlowed && isBurning)
        {
            spriteRenderer.color = Color.Lerp(slowedTintColor, burnTintColor, 0.5f);
        }
        else if (isSlowed)
        {
            spriteRenderer.color = slowedTintColor;
        }
        else if (isBurning)
        {
            spriteRenderer.color = burnTintColor;
        }
        else
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void InitTarget()
    {
        currentTarget = targetPath.GetWaypoint(currentWaypointIndex);
        if (currentTarget != null)
        {
            transform.position = currentTarget.position;
            UpdateFacingDirection();
        }
    }

    private void ReachEnd()
    {
        if (BaseHealth.Instance != null)
        {
            BaseHealth.Instance.TakeDamage(damageToBase);
        }

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnEnemyDefeated();
        }

        Destroy(gameObject);
    }

    private void UpdateFacingDirection()
    {
        if (spriteRenderer == null || currentTarget == null)
        {
            return;
        }

        float deltaX = currentTarget.position.x - transform.position.x;

        if (Mathf.Abs(deltaX) > 0.01f)
        {
            bool movingRight = deltaX > 0f;
            spriteRenderer.flipX = facesRightByDefault ? !movingRight : movingRight;
        }
    }
}