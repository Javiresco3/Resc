using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TowerSelectorUI : MonoBehaviour
{
    [System.Serializable]
    public class TowerButtonSlot
    {
        [SerializeField] private Button button;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TMP_Text labelText;
        [SerializeField] private GameObject lockOverlay;

        public Button Button => button;
        public Image BackgroundImage => backgroundImage;
        public TMP_Text LabelText => labelText;
        public GameObject LockOverlay => lockOverlay;
    }

    [Header("Botones de Selección (Orden igual a BuildManager)")]
    [SerializeField] private TowerButtonSlot[] buttonSlots;

    [Header("Colores de Estado")]
    [SerializeField] private Color selectedColor = new Color(0.35f, 0.75f, 0.35f, 1f);
    [SerializeField] private Color normalColor = new Color(0.18f, 0.16f, 0.24f, 0.95f);
    [SerializeField] private Color lockedColor = new Color(0.12f, 0.12f, 0.15f, 0.9f);

    [Header("Referencias")]
    [SerializeField] private BuildManager buildManager;

    private UnityAction[] cachedListeners;
    private bool isSubscribed = false;

    private void Awake()
    {
        if (buttonSlots == null)
        {
            return;
        }

        cachedListeners = new UnityAction[buttonSlots.Length];

        for (int i = 0; i < buttonSlots.Length; i++)
        {
            TowerButtonSlot slot = buttonSlots[i];
            if (slot != null && slot.Button != null)
            {
                int capturedIndex = i;
                UnityAction action = () => HandleButtonClicked(capturedIndex);
                cachedListeners[i] = action;
                slot.Button.onClick.AddListener(action);
            }
        }
    }

    private void Start()
    {
        if (buildManager == null)
        {
            buildManager = BuildManager.Instance;
        }

        SubscribeToEvents();
        RefreshSlots();

        if (buildManager != null)
        {
            UpdateSelectionVisuals(buildManager.SelectedTowerIndex);
        }
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();

        if (buttonSlots != null && cachedListeners != null)
        {
            for (int i = 0; i < buttonSlots.Length; i++)
            {
                if (buttonSlots[i] != null && buttonSlots[i].Button != null && cachedListeners[i] != null)
                {
                    buttonSlots[i].Button.onClick.RemoveListener(cachedListeners[i]);
                }
            }
        }
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed || buildManager == null)
        {
            return;
        }

        buildManager.OnSelectedTowerChanged += UpdateSelectionVisuals;
        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed || buildManager == null)
        {
            return;
        }

        buildManager.OnSelectedTowerChanged -= UpdateSelectionVisuals;
        isSubscribed = false;
    }

    private void HandleButtonClicked(int index)
    {
        if (buildManager != null)
        {
            buildManager.SelectTowerByIndex(index);
        }
    }

    private void RefreshSlots()
    {
        if (buildManager == null || buildManager.AvailableTowers == null || buttonSlots == null)
        {
            return;
        }

        BuildManager.TowerBlueprint[] towers = buildManager.AvailableTowers;

        for (int i = 0; i < buttonSlots.Length; i++)
        {
            TowerButtonSlot slot = buttonSlots[i];
            if (slot == null)
            {
                continue;
            }

            bool hasBlueprint = i < towers.Length && towers[i] != null;
            bool isUnlocked = hasBlueprint && towers[i].IsUnlocked;

            if (slot.Button != null)
            {
                slot.Button.interactable = isUnlocked;
            }

            if (slot.LockOverlay != null)
            {
                slot.LockOverlay.SetActive(!isUnlocked);
            }

            if (slot.LabelText != null && hasBlueprint)
            {
                slot.LabelText.text = $"{towers[i].TowerName}\n({towers[i].Cost})";
            }
        }
    }

    private void UpdateSelectionVisuals(int selectedIndex)
    {
        if (buttonSlots == null)
        {
            return;
        }

        BuildManager.TowerBlueprint[] towers = buildManager != null ? buildManager.AvailableTowers : null;

        for (int i = 0; i < buttonSlots.Length; i++)
        {
            TowerButtonSlot slot = buttonSlots[i];
            if (slot == null || slot.BackgroundImage == null)
            {
                continue;
            }

            bool isUnlocked = towers != null && i < towers.Length && towers[i] != null && towers[i].IsUnlocked;

            if (!isUnlocked)
            {
                slot.BackgroundImage.color = lockedColor;
            }
            else
            {
                slot.BackgroundImage.color = (i == selectedIndex) ? selectedColor : normalColor;
            }
        }
    }
}