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

public class JoiningManager : MonoBehaviour
{
    public string playerName;

    //Max Number of players for the lobby stored here for ease of changes
    private int maxConnections = 4;

    //Name of GameScene stored here in case the name changes
    private string gameScene = "GameScene";

    //Get private set to allow it to be public to access but not to change
    public string lobbyCode { get; private set; }

    public string lobbyID { get; private set; }

    public static JoiningManager instance;

    //On awake make singleton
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
            //Sign into unity services without requiring a login
            await Unity.Services.Authentication.AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        catch
        {
            Debug.LogError("Initialize Failed");
            return;
        }

    }

    //Connect to the relay and create a server
    public async void Host()
    {
        if(playerName == null)return;
        Allocation allocation;

        try
        {
            //Connect to the relay with the max numbers of connections being listed
            allocation = await RelayService.Instance.CreateAllocationAsync(maxConnections);
        }
        catch
        {
            Debug.LogError("Relay connect failed");
            throw;
        }

        try
        {
            //Generating a joinCode for the lobby
            lobbyCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        }
        catch
        {
            Debug.LogError("Lobby code failed");
            throw;
        }

        var relayServerData = AllocationUtils.ToRelayServerData(allocation, "dtls");
        //Get the unity transport component of the relay server
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

        try
        {
            //create the lobby and store the lobbycode in a dictionary for use in the lobby checker script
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
            //Lobby actually created 
            Lobby lobby = await LobbyService.Instance.CreateLobbyAsync(playerName, maxConnections, createLobby);
            //store the lobby id
            lobbyID = lobby.Id;
            //Start heartbeat so it stays available 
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

    public async void StartClient(string lobbyCode)
    {
        await Client(lobbyCode);
    }

    //Join a server via code
    public async Task Client(string lobbyCode)
    {
        if (playerName == null) return;
        Debug.Log(lobbyCode);

        JoinAllocation allocation;

        try
        {
            //Use the lobby code to find the allocation
            allocation = await RelayService.Instance.JoinAllocationAsync(lobbyCode);
            
        }
        catch
        {
            Debug.LogError("Join Request Failed");
            throw;
        }
       
        
        
        var relayServerData = AllocationUtils.ToRelayServerData(allocation, "dtls");
        //Get the unity transport component of the relay server
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

        

        //Start Client from Network Manager
        NetworkManager.Singleton.StartClient();
    }

    //Connect to the relay and create a server
    public async void Server()
    {
        if (playerName == null) return;
        Allocation allocation;

        try
        {
            //Connect to the relay with the max numbers of connections being listed
            allocation = await RelayService.Instance.CreateAllocationAsync(maxConnections);
        }
        catch
        {
            Debug.LogError("Relay connect failed");
            throw;
        }

        try
        {
            //Generating a joinCode for the lobby
            lobbyCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        }
        catch
        {
            Debug.LogError("Join code failed");
            throw;
        }

        var relayServerData = AllocationUtils.ToRelayServerData(allocation, "dtls");
        //Get the unity transport component of the relay server
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

        try
        {
            //create the lobby and store the lobbycode in a dictionary for use in the lobby checker script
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
            //Lobby actually created 
            Lobby lobby = await LobbyService.Instance.CreateLobbyAsync(playerName, maxConnections, createLobby);
            //store the lobby id
            lobbyID = lobby.Id;
            //Start heartbeat so it stays available 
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

    //Required to send signal to the relay so the server will show up on the lobby menu
    private IEnumerator Heartbeat (float waitTime)
    {
        var delay = new WaitForSeconds (waitTime);
        while(true)
        {
            LobbyService.Instance.SendHeartbeatPingAsync(lobbyID);
            yield return delay;
        }
    }

    public void SetLobbyID(string id)
    {
        lobbyID = id;
    }
}
