using UnityEngine;

public class DisconnectButton : MonoBehaviour
{
    public void Disconnect()
    {
        DisconnectManager.instance.Leave();
    }
}
