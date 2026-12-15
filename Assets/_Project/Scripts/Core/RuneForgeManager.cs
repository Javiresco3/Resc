using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RuneForgeManager : MonoBehaviour
{
    public static RuneForgeManager Instance { get; private set; }

    public enum RuneType
    {
        Fire = 0,    // Q
        Ice = 1,     // W
        Nature = 2,  // E
        Arcane = 3   // R
    }

    [Header("Configuración de Forja (Escalable por Nivel)")]
    [SerializeField] private int sequenceLength = 4;
    [SerializeField] private float sequenceTimeLimit = 6f;
    [SerializeField] private float lockoutDuration = 2f;
    [SerializeField] private float completionCooldown = 2f;
    [SerializeField] private int resourceReward = 25;

    private RuneType[] currentSequence;
    private int currentStepIndex = 0;
    private float timer = 0f;
    private bool isLocked = false;
    private bool isCoolingDown = false;

    public event Action<RuneType[], int> OnSequenceUpdated;
    public event Action<float, float, bool> OnTimerUpdated;
    public event Action<bool> OnLockoutChanged;
    public event Action<bool> OnCooldownChanged;
    public event Action<int> OnSequenceCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        int safeLength = Mathf.Max(1, sequenceLength);
        currentSequence = new RuneType[safeLength];
    }

    private void Start()
    {
        GenerateNewSequence();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        if (Time.timeScale <= 0f)
        {
            return;
        }

        if (isLocked)
        {
            UpdateLockoutTimer();
            return;
        }

        if (isCoolingDown)
        {
            UpdateCompletionCooldownTimer();
            return;
        }

        UpdateSequenceTimer();
        HandleRuneInput();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public RuneType[] CurrentSequence => currentSequence;
    public int CurrentStepIndex => currentStepIndex;
    public bool IsLocked => isLocked;
    public bool IsCoolingDown => isCoolingDown;
    public int ResourceReward => resourceReward;

    public static string GetKeyLabel(RuneType rune)
    {
        switch (rune)
        {
            case RuneType.Fire:
                return "Q";
            case RuneType.Ice:
                return "W";
            case RuneType.Nature:
                return "E";
            case RuneType.Arcane:
                return "R";
            default:
                return "?";
        }
    }

    private void UpdateLockoutTimer()
    {
        timer -= Time.deltaTime;
        OnTimerUpdated?.Invoke(Mathf.Max(0f, timer), lockoutDuration, true);

        if (timer <= 0f)
        {
            isLocked = false;
            OnLockoutChanged?.Invoke(false);
            GenerateNewSequence();
        }
    }

    private void UpdateCompletionCooldownTimer()
    {
        timer -= Time.deltaTime;
        OnTimerUpdated?.Invoke(Mathf.Max(0f, timer), completionCooldown, false);

        if (timer <= 0f)
        {
            isCoolingDown = false;
            OnCooldownChanged?.Invoke(false);
            GenerateNewSequence();
        }
    }

    private void UpdateSequenceTimer()
    {
        if (sequenceTimeLimit <= 0f)
        {
            return;
        }

        timer -= Time.deltaTime;
        OnTimerUpdated?.Invoke(Mathf.Max(0f, timer), sequenceTimeLimit, false);

        if (timer <= 0f)
        {
            GenerateNewSequence();
        }
    }

    private void HandleRuneInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.qKey.wasPressedThisFrame)
        {
            ProcessRunePress(RuneType.Fire);
        }
        else if (keyboard.wKey.wasPressedThisFrame)
        {
            ProcessRunePress(RuneType.Ice);
        }
        else if (keyboard.eKey.wasPressedThisFrame)
        {
            ProcessRunePress(RuneType.Nature);
        }
        else if (keyboard.rKey.wasPressedThisFrame)
        {
            ProcessRunePress(RuneType.Arcane);
        }
    }

    private void ProcessRunePress(RuneType pressedRune)
    {
        if (currentSequence == null || currentStepIndex >= currentSequence.Length)
        {
            return;
        }

        if (pressedRune == currentSequence[currentStepIndex])
        {
            currentStepIndex++;

            if (currentStepIndex >= currentSequence.Length)
            {
                CompleteSequence();
            }
            else
            {
                OnSequenceUpdated?.Invoke(currentSequence, currentStepIndex);
            }
        }
        else
        {
            TriggerLockout();
        }
    }

    private void CompleteSequence()
    {
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.AddGold(resourceReward);
        }

        OnSequenceCompleted?.Invoke(resourceReward);

        if (completionCooldown > 0f)
        {
            isCoolingDown = true;
            timer = completionCooldown;
            OnCooldownChanged?.Invoke(true);
            OnTimerUpdated?.Invoke(timer, completionCooldown, false);
        }
        else
        {
            GenerateNewSequence();
        }
    }

    private void TriggerLockout()
    {
        isLocked = true;
        timer = lockoutDuration;
        OnLockoutChanged?.Invoke(true);
        OnTimerUpdated?.Invoke(timer, lockoutDuration, true);
    }

    private void GenerateNewSequence()
    {
        if (currentSequence == null || currentSequence.Length == 0)
        {
            return;
        }

        for (int i = 0; i < currentSequence.Length; i++)
        {
            currentSequence[i] = (RuneType)UnityEngine.Random.Range(0, 4);
        }

        currentStepIndex = 0;
        timer = sequenceTimeLimit;
        OnSequenceUpdated?.Invoke(currentSequence, currentStepIndex);
        OnTimerUpdated?.Invoke(timer, sequenceTimeLimit, false);
    }
}