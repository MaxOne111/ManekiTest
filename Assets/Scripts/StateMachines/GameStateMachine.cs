using Zenject;

public class GameStateMachine
{
    private SignalBus _signalBus;
    
    private StateMachine _stateMachine;

    public StateMachine StateMachine => _stateMachine;


    [Inject]
    public GameStateMachine(SignalBus signalBus,
        LoadSceneState loadSceneState,
        BattleState battleState,
        OpenChestState openChestState,
        PlayerVictoryState playerVictoryState)
    {
        _stateMachine = new StateMachine();

        _signalBus = signalBus;
        
        _stateMachine.AddState(loadSceneState);
        _stateMachine.AddState(battleState);
        _stateMachine.AddState(openChestState);
        _stateMachine.AddState(playerVictoryState);

        SubscribeOnEvents();
    }

    private void SubscribeOnEvents()
    {
        _signalBus.Subscribe<OnSceneRestarted>(LoadScene);
        _signalBus.Subscribe<OnBattleStarted>(StartBattle);
        _signalBus.Subscribe<OnChestPickedUp>(OpenChest);
        _signalBus.Subscribe<OnPlayerVictory>(PlayerVictory);
    }

    private void LoadScene()
    {
        _stateMachine.ReEnter<LoadSceneState>();
    }
    
    private void StartBattle()
    {
        _stateMachine.Enter<BattleState>();
    }
    
    private void OpenChest()
    {
        _stateMachine.Enter<OpenChestState>();
    }
    
    private void PlayerVictory()
    {
        _stateMachine.Enter<PlayerVictoryState>();
    }
    
}