using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject restartPanel;
    
    [SerializeField] private Button restartButton;
    
    [SerializeField] private TextMeshProUGUI restartText;
    
    [Header("Chest UI")]
    [SerializeField] private CanvasGroup keysPanel;
    [SerializeField] private CanvasGroup chestPanel;
    [SerializeField] private TextMeshProUGUI lockCounterText;

    [Header("Fade settings")] 
    [SerializeField] private DOFade showKeys;
    [SerializeField] private DOFade showChest;
    [SerializeField] private DOFade hideKeys;
    [SerializeField] private DOFade hideChest;

    private SignalBus _signalBus;


    [Inject]
    private void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }
    
    private void Awake()
    {
        restartButton.onClick.AddListener(()=> _signalBus.Fire(new OnSceneRestarted()));
        
        keysPanel.alpha = 0;
        chestPanel.alpha = 0;
    }

    private void OnEnable()
    {
        _signalBus.Subscribe<OnPlayerCollide>(ShowRestartPanelAfterDefeat);
        _signalBus.Subscribe<OnSceneRestarted>(HideRestartPanel);
    }

    private void ShowRestartPanelAfterDefeat()
    {
        restartPanel.SetActive(true);
        restartText.text = "Try again";
    }
    
    public void ShowRestartPanelAfterVictory()
    {
        restartPanel.SetActive(true);
        restartText.text = "Great, you win!";
    }
    
    private void HideRestartPanel()
    {
        restartPanel.SetActive(false);
    }

    public void ShowChestUI(int keysNeeded)
    {
        keysPanel.gameObject.SetActive(true);
        lockCounterText.text = $"0 / {keysNeeded}";
        
        keysPanel.DOFade(showKeys.endValue, showKeys.duration);
        chestPanel.DOFade(showChest.endValue, showChest.duration);
    }
    
    public void HideChestUI()
    {
        keysPanel.DOFade(hideKeys.endValue, hideKeys.duration).OnComplete(() => keysPanel.gameObject.SetActive(false));
        keysPanel.DOFade(hideChest.endValue, hideChest.duration).OnComplete(() => keysPanel.gameObject.SetActive(false));
    }

    public void CurrentKeysCount(int  keysNeeded, int currentKeys)
    {
        lockCounterText.text = $"{currentKeys} / {keysNeeded}";
    }
    
    private void OnDisable()
    {
        _signalBus.Unsubscribe<OnPlayerCollide>(ShowRestartPanelAfterDefeat);
        _signalBus.Unsubscribe<OnSceneRestarted>(HideRestartPanel);
    }
}

[Serializable]
public struct DOFade
{
    public float endValue;
    public float duration;
}