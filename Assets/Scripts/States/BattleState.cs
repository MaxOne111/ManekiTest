using Zenject;

public class BattleState : IState
{
    private EnemyFactory _enemyFactory;
    

    [Inject]
    public BattleState(EnemyFactory enemyFactory)
    {
        _enemyFactory = enemyFactory;
    }
    
    public void Enter()
    {
        _enemyFactory.EnableAttackMode();
    }

    public void Exit()
    {
        
    }
    
}