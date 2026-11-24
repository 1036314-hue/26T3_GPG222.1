using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using Unity.Netcode;

public class LobbyIDGrabber : NetworkBehaviour
{
    [SerializeField]
    private TMP_Text lobbyIDText; 

    [SerializeField]
    private GameObject lobbyIDTextbox;


    public override void OnNetworkSpawn()
    {
        lobbyIDTextbox = GameObject.FindGameObjectWithTag("LobbyID");
        lobbyIDText = lobbyIDTextbox.GetComponent<TMP_Text>();

        if(IsServer)
        {
            lobbyIDText.text = "Lobby ID " + HostManager.instance.lobbyCode;
        }
    }
    
}
