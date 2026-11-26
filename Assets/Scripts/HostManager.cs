using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HostManager : MonoBehaviour
{
    //Max Number of players for the lobby stored here for ease of changes
    private int maxConnections = 4;

    //Name of GameScene stored here in case the name changes
    private string gameScene = "GameScene";
    public string lobbyCode { get; private set; }

    private string lobbyID;

    public static HostManager instance;

    private void Awake()
    {
        if (instance != this && instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private async void Start()
    {
        try
        {
            await UnityServices.InitializeAsync();
            await Unity.Services.Authentication.AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        catch
        {
            Debug.LogError("Initialize Failed");
            return;
        }

    }

    //Connect to the relay
    public async void Host()
    {
        Allocation allocation;

        try
        {
            //Connect to the relay with the max number of players being 4
            allocation = await RelayService.Instance.CreateAllocationAsync(maxConnections);
        }
        catch
        {
            Debug.LogError("Relay connect failed");
            throw;
        }

        try
        {
            lobbyCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        }
        catch
        {
            Debug.LogError("Join code failed");
            throw;
        }

        var relayServerData = AllocationUtils.ToRelayServerData(allocation, "dtls");

        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

        try
        {
            var createLobby = new CreateLobbyOptions();
            createLobby.IsPrivate = false;
            createLobby.Data = new Dictionary<string, DataObject>()
            {
                {
                "LobbyCode", new DataObject(
                visibility: DataObject.VisibilityOptions.Member,
                value: lobbyCode
                )
                }

            };
            Lobby lobby = await LobbyService.Instance.CreateLobbyAsync("Player", maxConnections, createLobby);
            lobbyID = lobby.Id;
            StartCoroutine(Heartbeat(10));
        }
        catch
        {
            Debug.LogError("Lobby Didn't Create");
            throw;
        }

        //Start Hosting From Network Manager
        NetworkManager.Singleton.StartHost();

        //Loading the Scene with the network manager (This is done serverside)
        NetworkManager.Singleton.SceneManager.LoadScene(gameScene, LoadSceneMode.Single);
    }

    public async Task Client(string lobbyCode)
    {
        Debug.Log(lobbyCode);
        JoinAllocation allocation;

        try
        {
            allocation = await RelayService.Instance.JoinAllocationAsync(lobbyCode);
        }
        catch
        {
            Debug.LogError("Join Request Failed");
            throw;
        }

        var relayServerData = AllocationUtils.ToRelayServerData(allocation, "dtls");

        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);


        //Start Client from Network Manager
        NetworkManager.Singleton.StartClient();
    }

    public async void Server()
    {
        Allocation allocation;

        try
        {
            //Connect to the relay with the max number of players being 4
            allocation = await RelayService.Instance.CreateAllocationAsync(maxConnections);
        }
        catch
        {
            Debug.LogError("Relay connect failed");
            throw;
        }

        try
        {
            lobbyCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        }
        catch
        {
            Debug.LogError("Join code failed");
            throw;
        }

        var relayServerData = AllocationUtils.ToRelayServerData(allocation, "dtls");

        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

        try
        {
            var createLobby = new CreateLobbyOptions();
            createLobby.IsPrivate = false;
            createLobby.Data = new Dictionary<string, DataObject>()
            {
                {
                "LobbyCode", new DataObject(
                visibility: DataObject.VisibilityOptions.Member,
                value: lobbyCode
                )
                }

            };
            Lobby lobby = await LobbyService.Instance.CreateLobbyAsync("Player", maxConnections, createLobby);
            lobbyID = lobby.Id;
            StartCoroutine(Heartbeat(10));
        }
        catch
        {
            Debug.LogError("Lobby Didn't Create");
            throw;
        }

        //Start Hosting server From Network Manager
        NetworkManager.Singleton.StartServer();

        //Loading the Scene with the network manager (This is done serverside)
        NetworkManager.Singleton.SceneManager.LoadScene(gameScene, LoadSceneMode.Single);
    }


    private IEnumerator Heartbeat (float waitTime)
    {
        var delay = new WaitForSeconds (waitTime);
        while(true)
        {
            LobbyService.Instance.SendHeartbeatPingAsync(lobbyID);
            yield return delay;
        }
    }
}
