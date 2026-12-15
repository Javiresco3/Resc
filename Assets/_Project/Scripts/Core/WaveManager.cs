using System;
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [System.Serializable]
    public class EnemyGroup
    {
        [SerializeField] private EnemyMovement enemyPrefab;
        [SerializeField] private int count = 3;
        [SerializeField] private float spawnInterval = 1.2f;
        [SerializeField] private float delayBeforeGroup = 0f;
        [Tooltip("Opcional: si se deja vacío, usa el WaypointPath por defecto del WaveManager.")]
        [SerializeField] private WaypointPath overridePath;

        public EnemyMovement EnemyPrefab => enemyPrefab;
        public int Count => count;
        public float SpawnInterval => spawnInterval;
        public float DelayBeforeGroup => delayBeforeGroup;
        public WaypointPath OverridePath => overridePath;
    }

    [System.Serializable]
    public class Wave
    {
        [SerializeField] private string waveName = "Oleada 1";
        [SerializeField] private EnemyGroup[] enemyGroups;
        [Tooltip("Opcional: duración estimada manual en segundos. Si es 0, se calcula automáticamente.")]
        [SerializeField] private float estimatedDurationOverride = 0f;

        public string WaveName => waveName;
        public EnemyGroup[] EnemyGroups => enemyGroups;
        public float EstimatedDurationOverride => estimatedDurationOverride;
    }

    public enum WaveState
    {
        WaitingToStart,
        Spawning,
        WaveInProgress,
        Cooldown,
        Completed
    }

    [Header("Configuración de Oleadas")]
    [SerializeField] private Wave[] waves;
    [SerializeField] private float timeBetweenWaves = 3f;
    [SerializeField] private WaypointPath waypointPath;
    [SerializeField] private Transform enemiesContainer;

    [Header("Llamada Anticipada de Oleada")]
    [SerializeField] private bool allowEarlyWaveCall = true;
    [SerializeField] private bool allowEarlyCallBeforeFirstWave = true;
    [SerializeField] private bool rewardBeforeFirstWave = false;
    [SerializeField, Range(0.25f, 0.95f)] private float earlyCallUnlockFraction = 0.75f;
    [SerializeField] private float estimatedClearTimeAfterSpawn = 8f;
    [SerializeField] private int maxEarlyCallGold = 15;

    private int nextWaveIndex = 0;
    private int activeEnemies = 0;
    private int activeSpawnRoutines = 0;
    private WaveState currentState = WaveState.WaitingToStart;
    private float countdownTimer = 0f;

    private float waveElapsedTime = 0f;
    private float currentWaveEstimatedDuration = 10f;
    private float currentWaveUnlockTime = 7.5f;
    private int cooldownStartReward = 0;

    private bool lastNotifiedCanCall = false;
    private int lastNotifiedEarlyReward = -1;

    public event Action<int, int> OnWaveChanged;
    public event Action<float> OnCountdownTick;
    public event Action OnAllWavesCompleted;
    public event Action<bool, int> OnEarlyCallStateChanged;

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
        if (waves == null || waves.Length == 0)
        {
            Debug.LogWarning("[WaveManager] No hay oleadas configuradas en el Inspector.");
            return;
        }

        countdownTimer = timeBetweenWaves;
        cooldownStartReward = rewardBeforeFirstWave ? maxEarlyCallGold : 0;
        currentState = WaveState.Cooldown;
        NotifyEarlyCallState(true);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        if (currentState == WaveState.Cooldown)
        {
            countdownTimer -= Time.deltaTime;
            OnCountdownTick?.Invoke(Mathf.Max(0f, countdownTimer));

            if (countdownTimer <= 0f)
            {
                StartNextWave();
            }
            else
            {
                NotifyEarlyCallState(false);
            }
        }
        else if (currentState == WaveState.Spawning || currentState == WaveState.WaveInProgress)
        {
            waveElapsedTime += Time.deltaTime;
            NotifyEarlyCallState(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public int CurrentWaveIndex => Mathf.Max(0, nextWaveIndex - 1);
    public int TotalWaves => waves != null ? waves.Length : 0;
    public WaveState CurrentState => currentState;

    public bool CanCallNextWaveEarly
    {
        get
        {
            if (!allowEarlyWaveCall || waves == null || nextWaveIndex >= waves.Length)
            {
                return false;
            }

            if (currentState == WaveState.Cooldown)
            {
                return nextWaveIndex > 0 || allowEarlyCallBeforeFirstWave;
            }

            if (currentState == WaveState.Spawning || currentState == WaveState.WaveInProgress)
            {
                return waveElapsedTime >= currentWaveUnlockTime;
            }

            return false;
        }
    }

    public int GetEarlyCallGoldReward()
    {
        if (!CanCallNextWaveEarly)
        {
            return 0;
        }

        if (nextWaveIndex == 0 && !rewardBeforeFirstWave)
        {
            return 0;
        }

        if (currentState == WaveState.Cooldown)
        {
            float cooldownRatio = timeBetweenWaves > 0.01f
                ? Mathf.Clamp01(countdownTimer / timeBetweenWaves)
                : 0f;

            return Mathf.RoundToInt(cooldownStartReward * cooldownRatio);
        }

        return CalculateActiveWaveEarlyReward();
    }

    public void CallNextWaveEarly()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        if (!CanCallNextWaveEarly)
        {
            return;
        }

        int bonusGold = GetEarlyCallGoldReward();
        if (bonusGold > 0 && EconomyManager.Instance != null)
        {
            EconomyManager.Instance.AddGold(bonusGold);
        }

        countdownTimer = 0f;
        OnCountdownTick?.Invoke(0f);
        StartNextWave();
    }

    public void OnEnemyDefeated()
    {
        activeEnemies = Mathf.Max(0, activeEnemies - 1);
        CheckWaveCompletion();
    }

    private void StartNextWave()
    {
        if (nextWaveIndex >= waves.Length)
        {
            CheckWaveCompletion();
            return;
        }

        Wave waveToLaunch = waves[nextWaveIndex];
        nextWaveIndex++;

        waveElapsedTime = 0f;
        currentWaveEstimatedDuration = EstimateWaveDuration(waveToLaunch);
        currentWaveUnlockTime = currentWaveEstimatedDuration * earlyCallUnlockFraction;
        cooldownStartReward = maxEarlyCallGold;

        OnWaveChanged?.Invoke(nextWaveIndex, waves.Length);
        LaunchWaveGroups(waveToLaunch);
        NotifyEarlyCallState(true);
    }

    private void LaunchWaveGroups(Wave wave)
    {
        currentState = WaveState.Spawning;

        if (wave.EnemyGroups != null)
        {
            for (int g = 0; g < wave.EnemyGroups.Length; g++)
            {
                EnemyGroup group = wave.EnemyGroups[g];
                if (group == null || group.EnemyPrefab == null || group.Count <= 0)
                {
                    continue;
                }

                activeSpawnRoutines++;
                StartCoroutine(SpawnGroupRoutine(group));
            }
        }

        if (activeSpawnRoutines == 0)
        {
            currentState = WaveState.WaveInProgress;
            CheckWaveCompletion();
        }
    }

    private IEnumerator SpawnGroupRoutine(EnemyGroup group)
    {
        if (group.DelayBeforeGroup > 0f)
        {
            yield return new WaitForSeconds(group.DelayBeforeGroup);
        }

        WaypointPath selectedPath = group.OverridePath != null ? group.OverridePath : waypointPath;

        for (int i = 0; i < group.Count; i++)
        {
            SpawnEnemy(group.EnemyPrefab, selectedPath);

            if (i < group.Count - 1)
            {
                yield return new WaitForSeconds(group.SpawnInterval);
            }
        }

        activeSpawnRoutines = Mathf.Max(0, activeSpawnRoutines - 1);

        if (activeSpawnRoutines == 0 && currentState == WaveState.Spawning)
        {
            currentState = WaveState.WaveInProgress;
            CheckWaveCompletion();
        }
    }

    private void SpawnEnemy(EnemyMovement prefab, WaypointPath pathToUse)
    {
        if (prefab == null || pathToUse == null)
        {
            return;
        }

        Transform firstWaypoint = pathToUse.GetWaypoint(0);
        if (firstWaypoint == null)
        {
            return;
        }

        Vector3 spawnPos = new Vector3(firstWaypoint.position.x, firstWaypoint.position.y, 0f);
        EnemyMovement newEnemy = Instantiate(prefab, spawnPos, Quaternion.identity, enemiesContainer);
        newEnemy.SetPath(pathToUse);
        activeEnemies++;
    }

    private void CheckWaveCompletion()
    {
        if (activeSpawnRoutines > 0 || activeEnemies > 0)
        {
            return;
        }

        if (currentState != WaveState.WaveInProgress && currentState != WaveState.Spawning)
        {
            return;
        }

        if (nextWaveIndex >= waves.Length)
        {
            currentState = WaveState.Completed;
            NotifyEarlyCallState(true);
            OnAllWavesCompleted?.Invoke();
        }
        else
        {
            // Si la oleada terminó antes del 75%, el descanso parte del premio máximo;
            // si ya estaba desbloqueado, continúa decayendo desde el premio que quedaba sin subir.
            cooldownStartReward = waveElapsedTime >= currentWaveUnlockTime
                ? CalculateActiveWaveEarlyReward()
                : maxEarlyCallGold;

            currentState = WaveState.Cooldown;
            countdownTimer = timeBetweenWaves;
            NotifyEarlyCallState(true);
        }
    }

    private float EstimateWaveDuration(Wave wave)
    {
        if (wave == null)
        {
            return Mathf.Max(1f, estimatedClearTimeAfterSpawn);
        }

        if (wave.EstimatedDurationOverride > 0f)
        {
            return wave.EstimatedDurationOverride;
        }

        float maxSpawnTime = 0f;

        if (wave.EnemyGroups != null)
        {
            for (int i = 0; i < wave.EnemyGroups.Length; i++)
            {
                EnemyGroup group = wave.EnemyGroups[i];
                if (group == null || group.Count <= 0)
                {
                    continue;
                }

                float groupSpawnTime = Mathf.Max(0f, group.DelayBeforeGroup)
                    + Mathf.Max(0, group.Count - 1) * Mathf.Max(0f, group.SpawnInterval);

                if (groupSpawnTime > maxSpawnTime)
                {
                    maxSpawnTime = groupSpawnTime;
                }
            }
        }

        return Mathf.Max(1f, maxSpawnTime + Mathf.Max(0f, estimatedClearTimeAfterSpawn));
    }

    private int CalculateActiveWaveEarlyReward()
    {
        float remainingWindow = Mathf.Max(0.1f, (currentWaveEstimatedDuration - currentWaveUnlockTime) + timeBetweenWaves);
        float elapsedSinceUnlock = Mathf.Max(0f, waveElapsedTime - currentWaveUnlockTime);
        float remainingRatio = Mathf.Clamp01(1f - (elapsedSinceUnlock / remainingWindow));

        return Mathf.RoundToInt(maxEarlyCallGold * remainingRatio);
    }

    private void NotifyEarlyCallState(bool force)
    {
        bool canCall = CanCallNextWaveEarly;
        int reward = GetEarlyCallGoldReward();

        if (!force && canCall == lastNotifiedCanCall && reward == lastNotifiedEarlyReward)
        {
            return;
        }

        lastNotifiedCanCall = canCall;
        lastNotifiedEarlyReward = reward;
        OnEarlyCallStateChanged?.Invoke(canCall, reward);
    }
}