using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectUI : MonoBehaviour
{
    [System.Serializable]
    private class LevelButtonSlot
    {
        [SerializeField] private int levelNumber = 1;
        [SerializeField] private string sceneName = "Level_01";
        [SerializeField] private Button button;
        [SerializeField] private GameObject lockOverlay;

        public int LevelNumber => levelNumber;
        public string SceneName => sceneName;
        public Button Button => button;
        public GameObject LockOverlay => lockOverlay;
    }

    [Header("Panel y Botones de Apertura/Cierre")]
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private Button openPanelButton;
    [SerializeField] private Button closePanelButton;

    [Header("Botones de Selección de Nivel")]
    [SerializeField] private LevelButtonSlot[] levelSlots;

    [Header("Atajos de Depuración (F9 Desbloquear / F10 Reiniciar)")]
    [SerializeField] private bool enableDebugShortcuts = true;

    private UnityAction[] cachedListeners;

    private void Awake()
    {
        RegisterListeners();

        if (levelSelectPanel != null)
        {
            levelSelectPanel.SetActive(false);
        }
    }

    private void Start()
    {
        RefreshSlots();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (levelSelectPanel != null && levelSelectPanel.activeSelf && keyboard.escapeKey.wasPressedThisFrame)
        {
            ClosePanel();
            return;
        }

        if (!enableDebugShortcuts)
        {
            return;
        }

        if (keyboard.f9Key.wasPressedThisFrame)
        {
            int maxLevel = levelSlots != null && levelSlots.Length > 0 ? levelSlots.Length : 3;
            LevelProgress.UnlockAllLevels(maxLevel);
            RefreshSlots();
        }
        else if (keyboard.f10Key.wasPressedThisFrame)
        {
            LevelProgress.ResetProgress();
            RefreshSlots();
        }
    }

    private void OnDestroy()
    {
        UnregisterListeners();
    }

    public void OpenPanel()
    {
        RefreshSlots();

        if (levelSelectPanel != null)
        {
            levelSelectPanel.SetActive(true);
        }
    }

    public void ClosePanel()
    {
        if (levelSelectPanel != null)
        {
            levelSelectPanel.SetActive(false);
        }
    }

    public void RefreshSlots()
    {
        if (levelSlots == null)
        {
            return;
        }

        for (int i = 0; i < levelSlots.Length; i++)
        {
            LevelButtonSlot slot = levelSlots[i];
            if (slot == null)
            {
                continue;
            }

            bool isUnlocked = LevelProgress.IsLevelUnlocked(slot.LevelNumber);

            if (slot.Button != null)
            {
                slot.Button.interactable = isUnlocked;
            }

            if (slot.LockOverlay != null)
            {
                slot.LockOverlay.SetActive(!isUnlocked);
            }
        }
    }

    private void RegisterListeners()
    {
        if (openPanelButton != null)
        {
            openPanelButton.onClick.AddListener(OpenPanel);
        }

        if (closePanelButton != null)
        {
            closePanelButton.onClick.AddListener(ClosePanel);
        }

        if (levelSlots == null)
        {
            return;
        }

        cachedListeners = new UnityAction[levelSlots.Length];

        for (int i = 0; i < levelSlots.Length; i++)
        {
            LevelButtonSlot slot = levelSlots[i];
            if (slot == null || slot.Button == null)
            {
                continue;
            }

            int levelNum = slot.LevelNumber;
            string targetScene = slot.SceneName;

            UnityAction action = () => TryLoadLevel(levelNum, targetScene);
            cachedListeners[i] = action;
            slot.Button.onClick.AddListener(action);
        }
    }

    private void UnregisterListeners()
    {
        if (openPanelButton != null)
        {
            openPanelButton.onClick.RemoveListener(OpenPanel);
        }

        if (closePanelButton != null)
        {
            closePanelButton.onClick.RemoveListener(ClosePanel);
        }

        if (levelSlots == null || cachedListeners == null)
        {
            return;
        }

        for (int i = 0; i < levelSlots.Length; i++)
        {
            if (levelSlots[i] != null && levelSlots[i].Button != null && cachedListeners[i] != null)
            {
                levelSlots[i].Button.onClick.RemoveListener(cachedListeners[i]);
            }
        }
    }

    private void TryLoadLevel(int levelNumber, string sceneName)
    {
        if (!LevelProgress.IsLevelUnlocked(levelNumber) || string.IsNullOrEmpty(sceneName))
        {
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}