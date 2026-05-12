using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private GameNetworkManager _gameNetworkManager;
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<NetworkMessageSubscriptionService>(Lifetime.Singleton)
               .As<INetworkMessageSubscriptionService, INetworkClientDisconnected>();

        builder.RegisterEntryPoint<ServerMessageSender>(Lifetime.Singleton);
    }

    private void Start()
    {
        Container.Instantiate(_gameNetworkManager);
    }
}
