using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ActiveAbilityManager : MonoBehaviour
{
    public static ActiveAbilityManager Instance { get; private set; }

    public enum AbilityType
    {
        None,
        IceNova,
        Firestorm
    }

    [Header("Nova de Hielo (Tecla 1 - Nivel 2+)")]
    [SerializeField] private bool iceNovaUnlocked = false;
    [SerializeField] private float iceNovaCooldown = 18f;
    [SerializeField] private float iceNovaRadius = 2.2f;
    [SerializeField, Range(0.1f, 0.9f)] private float iceNovaSlowMultiplier = 0.4f;
    [SerializeField] private float iceNovaSlowDuration = 4.5f;
    [SerializeField] private int iceNovaDamage = 1;
    [SerializeField] private GameObject iceNovaVfxPrefab;

    [Header("Tormenta Ígnea (Tecla 2 - Nivel 3)")]
    [SerializeField] private bool firestormUnlocked = false;
    [SerializeField] private float firestormCooldown = 28f;
    [SerializeField] private float firestormRadius = 2.5f;
    [SerializeField] private int firestormDamage = 6;
    [SerializeField] private GameObject firestormVfxPrefab;

    [Header("Detección y Previsualización de Área")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private GameObject targetIndicatorPrefab;
    [SerializeField] private Color iceTargetColor = new Color(0.35f, 0.85f, 1f, 0.35f);
    [SerializeField] private Color fireTargetColor = new Color(1f, 0.4f, 0.15f, 0.35f);
    [SerializeField] private Camera mainCamera;

    private ContactFilter2D enemyFilter;
    private readonly Collider2D[] hitBuffer = new Collider2D[32];

    private AbilityType targetingAbility = AbilityType.None;
    private float iceNovaTimer = 0f;
    private float firestormTimer = 0f;
    private int lastConsumedInputFrame = -1;

    private GameObject indicatorInstance;
    private SpriteRenderer indicatorRenderer;
    private bool isSubscribedToPause = false;

    public event Action<AbilityType> OnTargetingChanged;
    public event Action<AbilityType, float, float> OnCooldownUpdated;
    public event Action<AbilityType> OnAbilityCast;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        ConfigureFilter();
        CreateIndicator();
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPauseChanged += HandlePauseChanged;
            isSubscribedToPause = true;
        }
    }

    private void OnValidate()
    {
        ConfigureFilter();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            if (targetingAbility != AbilityType.None)
            {
                CancelTargeting();
            }

            return;
        }

        UpdateCooldowns();
        HandleHotkeys();

        if (targetingAbility != AbilityType.None)
        {
            UpdateTargetingInput();
        }
    }

    private void OnDestroy()
    {
        if (isSubscribedToPause && GameManager.Instance != null)
        {
            GameManager.Instance.OnPauseChanged -= HandlePauseChanged;
            isSubscribedToPause = false;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public bool IsIceNovaUnlocked => iceNovaUnlocked;
    public bool IsFirestormUnlocked => firestormUnlocked;
    public bool IsTargeting => targetingAbility != AbilityType.None;
    public bool IsBlockingPointerInput => targetingAbility != AbilityType.None || lastConsumedInputFrame == Time.frameCount;
    public AbilityType CurrentTargeting => targetingAbility;

    public bool IsAbilityReady(AbilityType ability)
    {
        switch (ability)
        {
            case AbilityType.IceNova:
                return iceNovaUnlocked && iceNovaTimer <= 0f;
            case AbilityType.Firestorm:
                return firestormUnlocked && firestormTimer <= 0f;
            default:
                return false;
        }
    }

    public void ToggleAbilityTargeting(AbilityType ability)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        if (targetingAbility == ability)
        {
            CancelTargeting();
            return;
        }

        if (!IsAbilityReady(ability))
        {
            return;
        }

        if (TowerSelectionManager.Instance != null && TowerSelectionManager.Instance.HasSelection)
        {
            TowerSelectionManager.Instance.DeselectTower();
        }

        targetingAbility = ability;
        ShowIndicator(ability);
        OnTargetingChanged?.Invoke(targetingAbility);
    }

    public void CancelTargeting()
    {
        if (targetingAbility == AbilityType.None)
        {
            return;
        }

        targetingAbility = AbilityType.None;
        HideIndicator();
        OnTargetingChanged?.Invoke(AbilityType.None);
    }

    private void ConfigureFilter()
    {
        enemyFilter = new ContactFilter2D();
        enemyFilter.SetLayerMask(enemyLayer);
        enemyFilter.useTriggers = true;
    }

    private void CreateIndicator()
    {
        if (targetIndicatorPrefab == null)
        {
            return;
        }

        indicatorInstance = Instantiate(targetIndicatorPrefab);
        indicatorRenderer = indicatorInstance.GetComponentInChildren<SpriteRenderer>();
        indicatorInstance.SetActive(false);
    }

    private void HandlePauseChanged(bool isPaused)
    {
        if (isPaused)
        {
            CancelTargeting();
        }
    }

    private void UpdateCooldowns()
    {
        if (iceNovaTimer > 0f)
        {
            iceNovaTimer = Mathf.Max(0f, iceNovaTimer - Time.deltaTime);
            OnCooldownUpdated?.Invoke(AbilityType.IceNova, iceNovaTimer, iceNovaCooldown);
        }

        if (firestormTimer > 0f)
        {
            firestormTimer = Mathf.Max(0f, firestormTimer - Time.deltaTime);
            OnCooldownUpdated?.Invoke(AbilityType.Firestorm, firestormTimer, firestormCooldown);
        }
    }

    private void HandleHotkeys()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
        {
            ToggleAbilityTargeting(AbilityType.IceNova);
        }
        else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
        {
            ToggleAbilityTargeting(AbilityType.Firestorm);
        }
    }

    private void UpdateTargetingInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || mainCamera == null)
        {
            return;
        }

        if (mouse.rightButton.wasPressedThisFrame)
        {
            lastConsumedInputFrame = Time.frameCount;
            CancelTargeting();
            return;
        }

        Vector2 screenPos = mouse.position.ReadValue();
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        worldPos.z = 0f;

        if (indicatorInstance != null)
        {
            indicatorInstance.transform.position = worldPos;
        }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            CastAbilityAt(targetingAbility, worldPos);
        }
    }

    private void CastAbilityAt(AbilityType ability, Vector3 castPosition)
    {
        if (!IsAbilityReady(ability))
        {
            CancelTargeting();
            return;
        }

        if (ability == AbilityType.IceNova)
        {
            ExecuteIceNova(castPosition);
            iceNovaTimer = iceNovaCooldown;
            OnCooldownUpdated?.Invoke(AbilityType.IceNova, iceNovaTimer, iceNovaCooldown);
        }
        else if (ability == AbilityType.Firestorm)
        {
            ExecuteFirestorm(castPosition);
            firestormTimer = firestormCooldown;
            OnCooldownUpdated?.Invoke(AbilityType.Firestorm, firestormTimer, firestormCooldown);
        }

        lastConsumedInputFrame = Time.frameCount;
        OnAbilityCast?.Invoke(ability);
        CancelTargeting();

        if (TowerSelectionManager.Instance != null && TowerSelectionManager.Instance.HasSelection)
        {
            TowerSelectionManager.Instance.DeselectTower();
        }
    }

    private void ExecuteIceNova(Vector3 center)
    {
        if (iceNovaVfxPrefab != null)
        {
            Instantiate(iceNovaVfxPrefab, center, Quaternion.identity);
        }

        int hits = Physics2D.OverlapCircle(center, iceNovaRadius, enemyFilter, hitBuffer);
        for (int i = 0; i < hits; i++)
        {
            Collider2D col = hitBuffer[i];
            if (col == null)
            {
                continue;
            }

            if (col.TryGetComponent(out EnemyMovement movement))
            {
                movement.ApplySlow(iceNovaSlowMultiplier, iceNovaSlowDuration);
            }

            if (iceNovaDamage > 0 && col.TryGetComponent(out EnemyHealth health))
            {
                health.TakeDamage(iceNovaDamage);
            }
        }
    }

    private void ExecuteFirestorm(Vector3 center)
    {
        if (firestormVfxPrefab != null)
        {
            Instantiate(firestormVfxPrefab, center, Quaternion.identity);
        }

        int hits = Physics2D.OverlapCircle(center, firestormRadius, enemyFilter, hitBuffer);
        for (int i = 0; i < hits; i++)
        {
            Collider2D col = hitBuffer[i];
            if (col == null)
            {
                continue;
            }

            if (col.TryGetComponent(out EnemyHealth health))
            {
                health.TakeDamage(firestormDamage);
            }
        }
    }

    private void ShowIndicator(AbilityType ability)
    {
        if (indicatorInstance == null)
        {
            return;
        }

        float radius = ability == AbilityType.IceNova ? iceNovaRadius : firestormRadius;
        float diameter = radius * 2f;
        indicatorInstance.transform.localScale = new Vector3(diameter, diameter, 1f);

        if (indicatorRenderer != null)
        {
            indicatorRenderer.color = ability == AbilityType.IceNova ? iceTargetColor : fireTargetColor;
        }

        indicatorInstance.SetActive(true);
    }

    private void HideIndicator()
    {
        if (indicatorInstance != null)
        {
            indicatorInstance.SetActive(false);
        }
    }
}