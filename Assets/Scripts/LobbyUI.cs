using TMPro;
using UnityEngine;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;

public class LobbyUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text lobbyName;
    [SerializeField]
    private TMP_Text lobbyPlayers;

    private Lobby lobby;
    private LobbyChecker lobbyChecker;

    public void Initialise(LobbyChecker lobbyChecker, Lobby lobby)
    {
        this.lobbyChecker = lobbyChecker;
        this.lobby = lobby;

        lobbyName.text = lobby.Name;
        lobbyPlayers.text = lobby.Players.Count + "/" + lobby.MaxPlayers;
    }

    public async void Join()
    {
        await lobbyChecker.Join(lobby);
    }
}
