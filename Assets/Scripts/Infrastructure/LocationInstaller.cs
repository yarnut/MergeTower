using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using Zenject;
using Zenject.Asteroids;

public class LocationInstaller : MonoInstaller
{
    [SerializeField] private PlayerFieldGenerator playerFieldGenerator;
    [SerializeField] private PlayerField playerField;
    [SerializeField] private BuildingsMover buildingMover;
    [SerializeField] private BuildingGenerator generator;
    [SerializeField] private BattleScreenUI battleScreenUI;
    [SerializeField] private BattleController battleController;
    [SerializeField] private ObstaclesController obstacleController;
    [SerializeField] private SpawnController spawnController;
    
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<LocationInstaller>().FromInstance(this).AsSingle();
        Container.Bind<IPlayerFieldGenerator>().FromInstance(playerFieldGenerator).AsSingle();
        Container.Bind<IPlayerField>().FromInstance(playerField).AsSingle();
        Container.Bind<PlayerFieldMediator>().AsCached().NonLazy();
        Container.Bind<IBuildingMover>().FromInstance(buildingMover).AsCached().NonLazy();
        Container.Bind<IBuildingGenerator>().FromInstance(generator).AsSingle();
        Container.Bind<IBattleScreenUI>().FromInstance(battleScreenUI).AsSingle();
        Container.Bind<IObstaclesController>().FromInstance(obstacleController).AsSingle();
        Container.Bind<XPMediator>().AsCached().NonLazy();
        Container.Bind<BattleScreenUIMediator>().AsCached().NonLazy();
        Container.Bind<IBattleController>().FromInstance(battleController).AsSingle();
        Container.Bind<ISpawnController>().FromInstance(spawnController).AsSingle();
        Container.Bind<SpawnDataMediator>().AsCached().NonLazy();
    }


}
