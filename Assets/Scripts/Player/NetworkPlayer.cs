using Mirror;

public class NetworkPlayer : NetworkBehaviour
{
    public override void OnStartClient()
    {
        var subscribeMsg = new SubscribeMessage
        {
            MessageTypeName = nameof(HelloMessage)
        };
        NetworkClient.Send(subscribeMsg);
    }
}
