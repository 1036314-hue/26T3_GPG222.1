using UnityEngine;
using Unity.Netcode;
using UnityEngine.Experimental.GlobalIllumination;

public class Ball : NetworkBehaviour
{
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
    }

    public override void OnNetworkDespawn()
    {


        AudioSource.PlayClipAtPoint(_audioClip, transform.position);
    }
}
