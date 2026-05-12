using Mirror;
using System;
using UnityEngine;
using VContainer;

public class GameNetworkManager : NetworkManager
{
    private INetworkMessageSubscriptionService _subscriptionService;
    private INetworkClientDisconnected _clientDisconnectHandler;
    private Action<NetworkConnectionToClient> _disconnectHandler;

    [Inject]
    public void Construct(INetworkMessageSubscriptionService subscriptionService, INetworkClientDisconnected clientDisconnectHandler)
    {
        _subscriptionService = subscriptionService;
        _clientDisconnectHandler = clientDisconnectHandler;
    }

    public override void OnStartServer()
    {
        NetworkServer.RegisterHandler<SubscribeMessage>(OnServerSubscribeMessage);
        NetworkServer.RegisterHandler<UnsubscribeMessage>(OnServerUnsubscribeMessage);

        _disconnectHandler = connection =>
        {
            _clientDisconnectHandler.OnClientDisconnected(connection);
        };

        NetworkServer.OnDisconnectedEvent += _disconnectHandler;
    }

    public override void OnStopServer()
    {
        if (_disconnectHandler != null)
            NetworkServer.OnDisconnectedEvent -= _disconnectHandler;
    }

    public override void OnStartClient()
    {
        NetworkClient.RegisterHandler<HelloMessage>(OnClientReceiveHelloMessage);
    }

    private void OnServerSubscribeMessage(NetworkConnectionToClient connection, SubscribeMessage msg)
    {
        Type messageType = ResolveMessageType(msg.MessageTypeName);

        if (messageType != null)
            _subscriptionService.Subscribe(connection, messageType);
    }

    private void OnServerUnsubscribeMessage(NetworkConnectionToClient connection, UnsubscribeMessage msg)
    {
        Type messageType = ResolveMessageType(msg.MessageTypeName);

        if (messageType != null)
            _subscriptionService.Unsubscribe(connection, messageType);
    }

    private void OnClientReceiveHelloMessage(HelloMessage msg)
    {
        Debug.Log(msg.Message);
    }

    private Type ResolveMessageType(string typeName)
    {
        return Type.GetType(typeName);
    }
}