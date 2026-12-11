using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActiveAbilityUI : MonoBehaviour
{
    [System.Serializable]
    private class AbilitySlotWidgets
    {
        [SerializeField] private Button button;
        [SerializeField] private GameObject lockOverlay;
        [SerializeField] private Image cooldownFillImage;
        [SerializeField] private TMP_Text cooldownText;
        [SerializeField] private GameObject targetingHighlight;

        public Button Button => button;
        public GameObject LockOverlay => lockOverlay;
        public Image CooldownFillImage => cooldownFillImage;
        public TMP_Text CooldownText => cooldownText;
        public GameObject TargetingHighlight => targetingHighlight;
    }

    [Header("Ranuras de Habilidades")]
    [SerializeField] private AbilitySlotWidgets iceNovaSlot;
    [SerializeField] private AbilitySlotWidgets firestormSlot;

    [Header("Referencias")]
    [SerializeField] private ActiveAbilityManager abilityManager;

    private bool isSubscribed = false;

    private void Awake()
    {
        if (iceNovaSlot != null && iceNovaSlot.Button != null)
        {
            iceNovaSlot.Button.onClick.AddListener(HandleIceNovaClicked);
        }

        if (firestormSlot != null && firestormSlot.Button != null)
        {
            firestormSlot.Button.onClick.AddListener(HandleFirestormClicked);
        }
    }

    private void Start()
    {
        if (abilityManager == null)
        {
            abilityManager = ActiveAbilityManager.Instance;
        }

        SubscribeToEvents();
        RefreshUnlockStates();
        HandleTargetingChanged(ActiveAbilityManager.AbilityType.None);
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();

        if (iceNovaSlot != null && iceNovaSlot.Button != null)
        {
            iceNovaSlot.Button.onClick.RemoveListener(HandleIceNovaClicked);
        }

        if (firestormSlot != null && firestormSlot.Button != null)
        {
            firestormSlot.Button.onClick.RemoveListener(HandleFirestormClicked);
        }
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed || abilityManager == null)
        {
            return;
        }

        abilityManager.OnTargetingChanged += HandleTargetingChanged;
        abilityManager.OnCooldownUpdated += HandleCooldownUpdated;
        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed || abilityManager == null)
        {
            return;
        }

        abilityManager.OnTargetingChanged -= HandleTargetingChanged;
        abilityManager.OnCooldownUpdated -= HandleCooldownUpdated;
        isSubscribed = false;
    }

    private void RefreshUnlockStates()
    {
        bool iceUnlocked = abilityManager != null && abilityManager.IsIceNovaUnlocked;
        bool fireUnlocked = abilityManager != null && abilityManager.IsFirestormUnlocked;

        SetupSlotLock(iceNovaSlot, iceUnlocked);
        SetupSlotLock(firestormSlot, fireUnlocked);
    }

    private void SetupSlotLock(AbilitySlotWidgets slot, bool isUnlocked)
    {
        if (slot == null)
        {
            return;
        }

        if (slot.Button != null)
        {
            slot.Button.interactable = isUnlocked;
        }

        if (slot.LockOverlay != null)
        {
            slot.LockOverlay.SetActive(!isUnlocked);
        }

        if (slot.CooldownFillImage != null)
        {
            slot.CooldownFillImage.fillAmount = 0f;
        }

        if (slot.CooldownText != null)
        {
            slot.CooldownText.text = string.Empty;
        }
    }

    private void HandleTargetingChanged(ActiveAbilityManager.AbilityType activeTargeting)
    {
        if (iceNovaSlot != null && iceNovaSlot.TargetingHighlight != null)
        {
            iceNovaSlot.TargetingHighlight.SetActive(activeTargeting == ActiveAbilityManager.AbilityType.IceNova);
        }

        if (firestormSlot != null && firestormSlot.TargetingHighlight != null)
        {
            firestormSlot.TargetingHighlight.SetActive(activeTargeting == ActiveAbilityManager.AbilityType.Firestorm);
        }
    }

    private void HandleCooldownUpdated(ActiveAbilityManager.AbilityType ability, float remaining, float total)
    {
        AbilitySlotWidgets slot = ability == ActiveAbilityManager.AbilityType.IceNova ? iceNovaSlot : firestormSlot;
        bool isUnlocked = ability == ActiveAbilityManager.AbilityType.IceNova
            ? (abilityManager != null && abilityManager.IsIceNovaUnlocked)
            : (abilityManager != null && abilityManager.IsFirestormUnlocked);

        if (slot == null)
        {
            return;
        }

        bool isOnCooldown = remaining > 0.01f;

        if (slot.Button != null)
        {
            slot.Button.interactable = isUnlocked && !isOnCooldown;
        }

        if (slot.CooldownFillImage != null)
        {
            slot.CooldownFillImage.fillAmount = (isOnCooldown && total > 0f) ? (remaining / total) : 0f;
        }

        if (slot.CooldownText != null)
        {
            slot.CooldownText.text = isOnCooldown ? $"{Mathf.CeilToInt(remaining)}s" : string.Empty;
        }
    }

    private void HandleIceNovaClicked()
    {
        if (abilityManager != null)
        {
            abilityManager.ToggleAbilityTargeting(ActiveAbilityManager.AbilityType.IceNova);
        }
    }

    private void HandleFirestormClicked()
    {
        if (abilityManager != null)
        {
            abilityManager.ToggleAbilityTargeting(ActiveAbilityManager.AbilityType.Firestorm);
        }
    }
}