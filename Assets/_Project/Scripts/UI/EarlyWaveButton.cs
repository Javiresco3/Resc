using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EarlyWaveButtonUI : MonoBehaviour
{
    [Header("Componentes del Botón")]
    [SerializeField] private GameObject buttonRoot;
    [SerializeField] private Button callWaveButton;
    [SerializeField] private TMP_Text buttonLabelText;

    [Header("Referencias")]
    [SerializeField] private WaveManager waveManager;

    private bool isSubscribed = false;

    private void Awake()
    {
        if (callWaveButton != null)
        {
            callWaveButton.onClick.AddListener(HandleCallWaveClicked);
        }

        if (buttonRoot != null)
        {
            buttonRoot.SetActive(false);
        }
    }

    private void Start()
    {
        if (waveManager == null)
        {
            waveManager = WaveManager.Instance;
        }

        SubscribeToEvents();

        if (waveManager != null)
        {
            HandleEarlyCallStateChanged(waveManager.CanCallNextWaveEarly, waveManager.GetEarlyCallGoldReward());
        }
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();

        if (callWaveButton != null)
        {
            callWaveButton.onClick.RemoveListener(HandleCallWaveClicked);
        }
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed || waveManager == null)
        {
            return;
        }

        waveManager.OnEarlyCallStateChanged += HandleEarlyCallStateChanged;
        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed || waveManager == null)
        {
            return;
        }

        waveManager.OnEarlyCallStateChanged -= HandleEarlyCallStateChanged;
        isSubscribed = false;
    }

    private void HandleEarlyCallStateChanged(bool canCall, int bonusGold)
    {
        if (buttonRoot != null)
        {
            buttonRoot.SetActive(canCall);
        }

        if (!canCall || buttonLabelText == null)
        {
            return;
        }

        if (bonusGold > 0)
        {
            buttonLabelText.text = $"¡Siguiente Oleada! (+{bonusGold})";
        }
        else
        {
            buttonLabelText.text = "¡Siguiente Oleada!";
        }
    }

    private void HandleCallWaveClicked()
    {
        if (waveManager != null)
        {
            waveManager.CallNextWaveEarly();
        }
    }
}