using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace Installers
{
    public class SceneInstaller : MonoInstaller
    {
        [SerializeField] private Transform player;
        [SerializeField] private Transform startPoint;
        
        [SerializeField] private GameUI gameUI;
        [SerializeField] private EnemyFactory enemyFactory;
        [SerializeField] private OpeningChestSystem openingChestSystem;
        
        
        public override void InstallBindings()
        {
            InstallController();
            InstallSystems();
            InstallStates();
            InstallSignals();
            InstallComponents();
        }

        private void InstallSystems()
        {
            Container.Bind<GameStateMachine>()
                .AsSingle()
                .NonLazy();

            Container.BindInstance(gameUI);
            Container.BindInstance(enemyFactory);
            Container.BindInstance(openingChestSystem);
        }
        
        private void InstallStates()
        {
            Container.Bind<LoadSceneState>().AsSingle();
            Container.Bind<BattleState>().AsSingle();
            Container.Bind<OpenChestState>().AsSingle();
            Container.Bind<PlayerVictoryState>().AsSingle();
        }

        private void InstallSignals()
        {
            SignalBusInstaller.Install(Container);

            Container.DeclareSignal<OnPlayerCollide>();
            Container.DeclareSignal<OnSceneRestarted>();
            Container.DeclareSignal<OnBattleStarted>();
            Container.DeclareSignal<OnChestPickedUp>();
            Container.DeclareSignal<OnPlayerVictory>();
        }

        private void InstallComponents()
        {
            Container.BindInstance(player).WithId(ZenID.Player);
        }

        private void InstallController()
        {
            if (SystemInfo.deviceType == DeviceType.Handheld)
                Container.Bind<IController>().To<SwipeController>()
                    .AsSingle()
                    .NonLazy();
            else
                Container.Bind<IController>().To<KeyboardController>()
                    .AsSingle()
                    .NonLazy();
        }
    }
}

public struct OnPlayerCollide{}
public struct OnSceneRestarted{}

public struct OnBattleStarted{}

public struct OnChestPickedUp{}

public struct OnPlayerVictory{}

public enum ZenID
{
    Player
}