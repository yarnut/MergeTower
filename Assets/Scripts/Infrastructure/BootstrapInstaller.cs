using UnityEngine;
using Zenject;

public class BootstrapInstaller : MonoInstaller
{
    [SerializeField] private Player player;
    [SerializeField] private GameDataController gameDataController;
    public override void InstallBindings()
    {
        player = GameObject.FindFirstObjectByType<Player>();
        Container.Bind<IPlayer>().FromInstance(player).AsSingle();
        gameDataController = GameObject.FindFirstObjectByType<GameDataController>();
        Container.Bind<IGameDataController>().FromInstance(gameDataController).AsSingle();
    }
}
