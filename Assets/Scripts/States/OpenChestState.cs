using UnityEngine;
using Zenject;

public class OpenChestState : IState
{
    private OpeningChestSystem _openingChestSystem;
    private GameUI _gameUI;


    [Inject]
    public OpenChestState(OpeningChestSystem openingChestSystem, GameUI gameUI)
    {
        _openingChestSystem = openingChestSystem;
        _gameUI = gameUI;
    }
    
    public void Enter()
    {
        _gameUI.ShowChestUI(_openingChestSystem.KeysNeeded);
        _openingChestSystem.OpenChest();
    }

    public void Exit()
    {
        _gameUI.HideChestUI();
        _gameUI.ShowRestartPanelAfterVictory();
    }
}