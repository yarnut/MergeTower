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
    public override void InstallBindings()
    {
      
        Container.Bind<IPlayerFieldGenerator>().FromInstance(playerFieldGenerator).AsSingle();
        Container.Bind<IPlayerField>().FromInstance(playerField).AsSingle();
        Container.Bind<PlayerFieldMediator>().AsCached().NonLazy();
        Container.Bind<IBuildingMover>().FromInstance(buildingMover).AsCached().NonLazy();
        Debug.Log(buildingMover);
    }
}
