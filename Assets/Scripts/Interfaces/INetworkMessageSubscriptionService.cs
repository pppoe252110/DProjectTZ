using Mirror;
using System;

public interface INetworkMessageSubscriptionService
{
    event Action<NetworkConnection, Type> OnSubscribed;
    void Subscribe(NetworkConnection connection, Type messageType);
    void Unsubscribe(NetworkConnection connection, Type messageType);
    bool IsSubscribed(NetworkConnection connection, Type messageType);
}