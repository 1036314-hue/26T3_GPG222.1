using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using System.Threading.Tasks;

public class LobbyChecker : MonoBehaviour
{
    //Lobby prebab
    [SerializeField]
    private LobbyUI lobbyObject;

    //Lobby Menu
    [SerializeField]
    private Transform lobbyMenu;

    //Bool to toggle the refresh
    private bool isRefreshing;
    private bool isJoining;

    //Runs once so do need to open and close to refresh lobby menu, could put as coroutine if I wanted to fix this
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
        
        //Bool to stop in from looping while it's currently going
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
                lobbyInstance.SetupUI(this, lobby);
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

    //Join called through the UI script 
    public async Task Join(Lobby lobby)
    {
        //Prevent from attempting to join multiple servers at once
        if (isJoining)
        {
            return;
        }

        isJoining = true;

        try
        {
            //find the lobby id and set to a variable
            var joinLobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobby.Id);
            //Set the lobbyCode to be equal to the lobby code based on the dictionary set up
            string lobbyCode = joinLobby.Data["LobbyCode"].Value;
            

            JoiningManager.instance.SetLobbyID(joinLobby.Id);
            //Join the server 
            await JoiningManager.instance.Client(lobbyCode);
        }
        catch
        {
            Debug.LogError("Unable to Join");
            throw;
        }
    }
}
