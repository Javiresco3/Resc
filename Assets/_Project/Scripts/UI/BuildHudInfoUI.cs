using TMPro;
using UnityEngine;

public class BuildHudInfoUI : MonoBehaviour
{
    [Header("Textos de HUD")]
    [SerializeField] private TMP_Text buildHintText;
    [SerializeField] private TMP_Text towerCountText;

    [Header("Panel de Límite Alcanzado")]
    [SerializeField] private GameObject limitReachedOverlay;
    [SerializeField] private TMP_Text limitReachedText;

    [Header("Colores del Contador")]
    [SerializeField] private Color normalCountColor = Color.white;
    [SerializeField] private Color fullCountColor = new Color(1f, 0.35f, 0.35f, 1f);

    [Header("Referencias")]
    [SerializeField] private BuildManager buildManager;

    private int hoveredTowerIndex = -1;
    private bool isSubscribed = false;

    private void Awake()
    {
        if (limitReachedOverlay != null)
        {
            limitReachedOverlay.SetActive(false);
        }
    }

    private void Start()
    {
        if (buildManager == null)
        {
            buildManager = BuildManager.Instance;
        }

        SubscribeToEvents();
        RefreshAll();
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    public void ShowHoverHint(int towerIndex)
    {
        hoveredTowerIndex = towerIndex;
        RefreshHintText();
    }

    public void ClearHoverHint(int towerIndex)
    {
        if (hoveredTowerIndex == towerIndex)
        {
            hoveredTowerIndex = -1;
            RefreshHintText();
        }
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed || buildManager == null)
        {
            return;
        }

        buildManager.OnSelectedTowerChanged += HandleSelectedTowerChanged;
        buildManager.OnTowerCountChanged += HandleTowerCountChanged;
        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed || buildManager == null)
        {
            return;
        }

        buildManager.OnSelectedTowerChanged -= HandleSelectedTowerChanged;
        buildManager.OnTowerCountChanged -= HandleTowerCountChanged;
        isSubscribed = false;
    }

    private void HandleSelectedTowerChanged(int selectedIndex)
    {
        RefreshHintText();
    }

    private void HandleTowerCountChanged(int activeCount, int maxCount)
    {
        RefreshTowerCountText(activeCount, maxCount);
        RefreshLimitOverlay(activeCount, maxCount);
        RefreshHintText();
    }

    private void RefreshAll()
    {
        if (buildManager == null)
        {
            return;
        }

        RefreshTowerCountText(buildManager.ActiveTowerCount, buildManager.MaxTowers);
        RefreshLimitOverlay(buildManager.ActiveTowerCount, buildManager.MaxTowers);
        RefreshHintText();
    }

    private void RefreshTowerCountText(int activeCount, int maxCount)
    {
        if (towerCountText == null)
        {
            return;
        }

        bool isFull = maxCount > 0 && activeCount >= maxCount;
        towerCountText.text = maxCount > 0 ? $"Esbirros\n{activeCount}/{maxCount}" : $"Esbirros\n{activeCount}";
        towerCountText.color = isFull ? fullCountColor : normalCountColor;
    }

    private void RefreshLimitOverlay(int activeCount, int maxCount)
    {
        bool isFull = maxCount > 0 && activeCount >= maxCount;

        if (limitReachedOverlay != null)
        {
            limitReachedOverlay.SetActive(isFull);
        }

        if (isFull && limitReachedText != null)
        {
            limitReachedText.text = $"Límite de invocaciones alcanzado ({activeCount}/{maxCount})\nMejora tus esbirros o vende uno para invocar otro";
        }
    }

    private void RefreshHintText()
    {
        if (buildHintText == null || buildManager == null || buildManager.AvailableTowers == null)
        {
            return;
        }

        if (!buildManager.HasTowerCapacity)
        {
            buildHintText.text = "Haz clic sobre un esbirro en el mapa para mejorarlo o venderlo";
            return;
        }

        bool isHovering = hoveredTowerIndex >= 0 && hoveredTowerIndex < buildManager.AvailableTowers.Length;
        int indexToShow = isHovering ? hoveredTowerIndex : buildManager.SelectedTowerIndex;

        if (indexToShow < 0 || indexToShow >= buildManager.AvailableTowers.Length)
        {
            return;
        }

        BuildManager.TowerBlueprint bp = buildManager.AvailableTowers[indexToShow];
        if (bp == null)
        {
            return;
        }

        if (!bp.IsUnlocked)
        {
            buildHintText.text = $"{bp.TowerName} — Bloqueado en este nivel";
            return;
        }

        string desc = string.IsNullOrEmpty(bp.ShortDescription) ? "Unidad defensiva" : bp.ShortDescription;
        buildHintText.text = $"{bp.TowerName} ({bp.Cost}) — {desc} | Clic en hierba";
    }
}