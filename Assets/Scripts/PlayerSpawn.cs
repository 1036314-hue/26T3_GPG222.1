using UnityEngine;
using Unity.Netcode;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UIElements;

public class PlayerSpawn : NetworkBehaviour
{
    [SerializeField]
    private GameObject playerPrefab;

    [SerializeField]
    private List<Transform> spawnPoints = new List<Transform>();

    [SerializeField]
    private Camera playerCamera;

    //Happens on Spawning into the network
    public override void OnNetworkSpawn()
    {
        //Prevents anyone other than the server or host spawning 
        if (!IsServer) return;

        //Connection Events
        NetworkManager.Singleton.OnClientConnectedCallback += SpawnPlayer;

        //Spawning everyone
        foreach (ulong connectionID in NetworkManager.Singleton.ConnectedClientsIds)
        {
            SpawnPlayer(connectionID);
        }
    }

    //Unsubbing
    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= SpawnPlayer;
        }
        
    }

    private void SpawnPlayer(ulong connectionID)
    {
        //instatiate player prefab
        GameObject playerCharacter = Instantiate(playerPrefab, spawnPoints[Random.Range(0, (spawnPoints.Count - 1))]);
        //Grab network component
        NetworkObject networkPlayer = playerCharacter.GetComponent<NetworkObject>();
        //Connects it as a player object
        networkPlayer.SpawnAsPlayerObject(connectionID, destroyWithScene: true);
        //Setting ownership of player to the player
        networkPlayer.ChangeOwnership(connectionID);

        SetCameraRPC(connectionID);
    }

    [Rpc(SendTo.ClientsAndHost, Delivery = RpcDelivery.Reliable)]
    private void SetCameraRPC(ulong connectionID)
    {

        NetworkObject player = NetworkManager.Singleton.ConnectedClients[connectionID].PlayerObject;
        if (!player.IsLocalPlayer) return;
        playerCamera.transform.SetParent(player.transform);
        playerCamera.transform.localPosition = new Vector3(0f, 2f, -10f);
    }
}
