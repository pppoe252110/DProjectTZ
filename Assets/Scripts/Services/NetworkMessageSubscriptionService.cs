using Mirror;
using System;
using System.Collections.Generic;

public class NetworkMessageSubscriptionService : INetworkMessageSubscriptionService, INetworkClientDisconnected
{
    private readonly Dictionary<NetworkConnection, HashSet<Type>> _subscriptions = new();

    public event Action<NetworkConnection, Type> OnSubscribed;

    public void Subscribe(NetworkConnection connection, Type messageType)
    {
        if (!_subscriptions.ContainsKey(connection))
            _subscriptions[connection] = new HashSet<Type>();

        if (_subscriptions[connection].Add(messageType))
            OnSubscribed?.Invoke(connection, messageType);
    }

    public void Unsubscribe(NetworkConnection connection, Type messageType)
    {
        _subscriptions.GetValueOrDefault(connection)?.Remove(messageType);
    }

    public bool IsSubscribed(NetworkConnection connection, Type messageType)
    {
        return _subscriptions.ContainsKey(connection) &&
               _subscriptions[connection].Contains(messageType);
    }

    public void OnClientDisconnected(NetworkConnection connection)
    {
        _subscriptions.Remove(connection);
    }
}