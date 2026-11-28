using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;
using Unity.Services.Lobbies;
using Unity.Services.Authentication;
using Unity.Services.Lobbies.Models;
using System.Threading.Tasks;

public class DisconnectManager : NetworkBehaviour
{
    public static DisconnectManager instance;

    public string lobbyID;

    public string playerID;

    
    

    //Make it a singleton
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    //Subbing to event in the case that player unexpectedly disconnects
    private void OnEnable()
    {
            NetworkManager.Singleton.OnClientDisconnectCallback += ClientDisconnect;
    }

    private void OnDisable()
    {
           NetworkManager.Singleton.OnClientDisconnectCallback -= ClientDisconnect;
    }



    public async void Leave()
    {
        playerID = AuthenticationService.Instance.PlayerId;
        lobbyID = JoiningManager.instance.lobbyID;

        if (NetworkManager.Singleton.IsHost)
        {
            //Closes the server
            try
            {
                await LobbyService.Instance.DeleteLobbyAsync(lobbyID);
            }
            catch
            {
                Debug.LogError("Couldnt Close server");
                throw;
            }
            Disconnect();
        }
        else if(playerID != null)
        {
            //Remove player
            try
            {
                await LobbyService.Instance.RemovePlayerAsync(lobbyID, playerID);
            }
            catch
            {
                Debug.LogError("Unable to leave the server");
                throw;
            }
            Disconnect();
        }
    }

    private void ClientDisconnect(ulong clientId)
    {
        if(clientId == NetworkManager.Singleton.LocalClientId)
        {
            Disconnect();
        }
    }

    //Base disconnection used for pretty much any time we disconnect
    public void Disconnect()
    {
        Ball[] balls = FindObjectsByType<Ball>(FindObjectsSortMode.None);

        foreach (Ball ball in balls)
        {
            ball.StopAudio();
        }

        NetworkManager.Singleton.Shutdown();
        SceneManager.LoadScene("MenuScene");
    }
    
   

}
