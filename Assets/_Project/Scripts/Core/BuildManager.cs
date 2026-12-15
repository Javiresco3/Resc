using System;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    [System.Serializable]
    public class TowerBlueprint
    {
        [SerializeField] private string towerName = "Esbirro Básico";
        [SerializeField] private string shortDescription = "Ataque equilibrado";
        [SerializeField] private Tower towerPrefab;
        [SerializeField] private int cost = 50;
        [SerializeField] private bool isUnlocked = true;

        public string TowerName => towerName;
        public string ShortDescription => shortDescription;
        public Tower TowerPrefab => towerPrefab;
        public int Cost => cost;
        public bool IsUnlocked => isUnlocked;
    }

    [Header("Catálogo de Torres")]
    [SerializeField] private TowerBlueprint[] availableTowers;
    [SerializeField] private Transform towersContainer;

    [Header("Capacidad Arcana (Límite de Esbirros)")]
    [SerializeField] private int maxTowers = 6;

    private int selectedTowerIndex = 0;
    private int activeTowerCount = 0;

    public event Action<Tower, TowerSlot> OnTowerBuilt;
    public event Action<int> OnSelectedTowerChanged;
    public event Action<int, int> OnTowerCountChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (availableTowers != null && availableTowers.Length > 0)
        {
            SelectTowerByIndex(0);
        }

        OnTowerCountChanged?.Invoke(activeTowerCount, maxTowers);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public TowerBlueprint SelectedTower
    {
        get
        {
            if (availableTowers == null || selectedTowerIndex < 0 || selectedTowerIndex >= availableTowers.Length)
            {
                return null;
            }

            return availableTowers[selectedTowerIndex];
        }
    }

    public bool HasTowerCapacity => maxTowers <= 0 || activeTowerCount < maxTowers;

    public bool CanBuild
    {
        get
        {
            TowerBlueprint current = SelectedTower;
            return current != null && current.TowerPrefab != null && current.IsUnlocked && HasTowerCapacity;
        }
    }

    public TowerBlueprint[] AvailableTowers => availableTowers;
    public int SelectedTowerIndex => selectedTowerIndex;
    public int ActiveTowerCount => activeTowerCount;
    public int MaxTowers => maxTowers;

    public bool HasEnoughGold()
    {
        if (!CanBuild || EconomyManager.Instance == null)
        {
            return false;
        }

        return EconomyManager.Instance.CanAfford(SelectedTower.Cost);
    }

    public void SelectTowerByIndex(int index)
    {
        if (availableTowers == null || index < 0 || index >= availableTowers.Length)
        {
            return;
        }

        if (!availableTowers[index].IsUnlocked)
        {
            return;
        }

        selectedTowerIndex = index;

        if (TowerSelectionManager.Instance != null)
        {
            TowerSelectionManager.Instance.DeselectTower();
        }

        OnSelectedTowerChanged?.Invoke(selectedTowerIndex);
    }

    public bool BuildTowerOn(TowerSlot slot)
    {
        if (slot == null || slot.IsOccupied || !CanBuild || EconomyManager.Instance == null)
        {
            return false;
        }

        TowerBlueprint current = SelectedTower;
        if (!EconomyManager.Instance.SpendGold(current.Cost))
        {
            return false;
        }

        Tower newTower = Instantiate(current.TowerPrefab, slot.GetBuildPosition(), Quaternion.identity, towersContainer);
        newTower.InitializeCost(current.Cost);
        slot.SetOccupied(newTower);

        activeTowerCount++;
        OnTowerCountChanged?.Invoke(activeTowerCount, maxTowers);
        OnTowerBuilt?.Invoke(newTower, slot);

        return true;
    }

    public bool BuildTowerAtPosition(Vector3 buildPosition)
    {
        if (!CanBuild || EconomyManager.Instance == null)
        {
            return false;
        }

        TowerBlueprint current = SelectedTower;
        if (!EconomyManager.Instance.SpendGold(current.Cost))
        {
            return false;
        }

        Tower newTower = Instantiate(current.TowerPrefab, buildPosition, Quaternion.identity, towersContainer);
        newTower.InitializeCost(current.Cost);

        activeTowerCount++;
        OnTowerCountChanged?.Invoke(activeTowerCount, maxTowers);
        OnTowerBuilt?.Invoke(newTower, null);

        return true;
    }

    public void NotifyTowerRemoved()
    {
        activeTowerCount = Mathf.Max(0, activeTowerCount - 1);
        OnTowerCountChanged?.Invoke(activeTowerCount, maxTowers);
    }
}