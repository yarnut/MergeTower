using UnityEngine;
using Zenject;

public class BootstrapInstaller : MonoInstaller
{
    [SerializeField] private Player player;

    public override void InstallBindings()
    {
        player = GameObject.FindFirstObjectByType<Player>();
        Container.Bind<IPlayer>().FromInstance(player).AsSingle();
    }
}
