using UnityEngine;
using Unity.Netcode;
using UnityEngine.Experimental.GlobalIllumination;

public class Ball : NetworkBehaviour
{
    private bool networkOn;

    private Light _light;

    private Renderer _objectColour;

    private AudioClip _audioClip;

    private AudioSource _audioSource;

    NetworkVariable<Color> networkColour = new NetworkVariable<Color>(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );
    public override void OnNetworkSpawn()
    {
        networkOn = true;
        _light = GetComponent<Light>();
        _objectColour = GetComponent<Renderer>();
        _audioSource = GetComponent<AudioSource>();
        _audioClip = _audioSource.clip;

        if (IsServer)
        {
            networkColour.Value = Random.ColorHSV(0f, 1f, 0.8f, 0.8f, 0.8f, 0.8f);
        }

        _objectColour.material.color = networkColour.Value;
        _light.color = networkColour.Value;
        TestRpc();
    }

    public override void OnNetworkDespawn()
    {
        if (networkOn)
        {
            AudioSource.PlayClipAtPoint(_audioClip, transform.position);
        }


    }

    public void StopAudio()
    {
        networkOn = false;
    }

    [Rpc(SendTo.ClientsAndHost, Delivery = RpcDelivery.Reliable)]
    private void TestRpc()
    {
        Debug.Log("BallSpawnedRPC Trigger");
    }
}
