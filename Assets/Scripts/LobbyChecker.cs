using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using System.Threading.Tasks;

public class LobbyChecker : MonoBehaviour
{
    [SerializeField]
    private LobbyUI lobbyObject;

    [SerializeField]
    private Transform lobbyMenu;

    private bool isRefreshing;
    private bool isJoining;

    private void OnEnable()
    {
        Refresh();
    }

    public async void Refresh()
    {
        if (isRefreshing)
        {
            return;
        }
        
        isRefreshing = true;

        try
        {
            var options = new QueryLobbiesOptions();
            options.Count = 12;

            options.Filters = new List<QueryFilter>()
            {
                new QueryFilter(
                    field: QueryFilter.FieldOptions.AvailableSlots,
                    op: QueryFilter.OpOptions.GT,
                    value: "0"), 
                new QueryFilter ( 
                field: QueryFilter.FieldOptions.IsLocked, 
                op: QueryFilter.OpOptions.EQ, 
                value: "0")
            };

            var lobbies = await LobbyService.Instance.QueryLobbiesAsync(options);

            foreach (Transform child in lobbyMenu)
            {
                Destroy(child.gameObject);
            }

            foreach(Lobby lobby in lobbies.Results)
            {
                var lobbyInstance = Instantiate(lobbyObject, lobbyMenu);
                lobbyInstance.Initialise(this, lobby);
            }
        }
        catch
        {
            Debug.LogError("Unable to Refresh");
            isRefreshing = false;
            throw;
        }

        isRefreshing = false;
    }

    public async Task Join(Lobby lobby)
    {
        if (isJoining)
        {
            return;
        }

        isJoining = true;

        try
        {
            var joinLobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobby.Id);
            string lobbyCode = joinLobby.Data["LobbyCode"].Value;

            await HostManager.instance.Client(lobbyCode);
        }
        catch
        {
            Debug.LogError("Unable to Join");
            throw;
        }
    }
}
