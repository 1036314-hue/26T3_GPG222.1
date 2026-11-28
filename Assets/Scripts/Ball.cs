using UnityEngine;
using Unity.Netcode;
using UnityEngine.Experimental.GlobalIllumination;

public class Ball : NetworkBehaviour
{
    private Light _light;

    private Renderer _objectColour;

    NetworkVariable<Color> networkColour = new NetworkVariable<Color>(
        default, 
        NetworkVariableReadPermission.Everyone, 
        NetworkVariableWritePermission.Server
        );
    public override void OnNetworkSpawn()
    {
        _light = GetComponent<Light>();
        _objectColour = GetComponent<Renderer>();

        if (IsServer)
        {
            networkColour.Value = Random.ColorHSV(0f, 1f, 0.8f, 0.8f, 0.8f, 0.8f);
        }

        _objectColour.material.color = networkColour.Value;
        _light.color = networkColour.Value;
    }
}
