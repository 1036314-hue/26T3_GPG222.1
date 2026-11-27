using TMPro;
using UnityEngine;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;

//Entirely to update the UI with the lobbies 
public class LobbyUI : MonoBehaviour
{

    [SerializeField]
    private TMP_Text lobbyName;
    [SerializeField]
    private TMP_Text lobbyPlayers;

    private Lobby lobby;
    private LobbyChecker lobbyChecker;

    //Updating the Ui of the Lobby menu
    public void SetupUI(LobbyChecker lobbyChecker, Lobby lobby)
    {
        this.lobbyChecker = lobbyChecker;
        this.lobby = lobby;

        lobbyName.text = lobby.Name;
        lobbyPlayers.text = lobby.Players.Count + "/" + lobby.MaxPlayers;
    }

    //Send signal to join the server passing the lobby
    public async void Join()
    {
        await lobbyChecker.Join(lobby);
    }
}
