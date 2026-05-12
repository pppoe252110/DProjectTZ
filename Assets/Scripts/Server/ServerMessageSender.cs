using Mirror;
using System;
using VContainer.Unity;

public class ServerMessageSender : IStartable, IDisposable
{
    private readonly INetworkMessageSubscriptionService _subscriptionService;

    public ServerMessageSender(INetworkMessageSubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    public void Start()
    {
        _subscriptionService.OnSubscribed += OnClientSubscribed;
    }

    public void Dispose()
    {
        _subscriptionService.OnSubscribed -= OnClientSubscribed;
    }

    private void OnClientSubscribed(NetworkConnection connection, Type messageType)
    {
        if (messageType == typeof(HelloMessage))
        {
            connection.Send(new HelloMessage { Message = "Hello Client!" });
        }
    }
}