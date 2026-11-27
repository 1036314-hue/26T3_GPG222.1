using UnityEngine;
using Unity.Netcode;

public class DisconnectManager : NetworkBehaviour
{
    public static DisconnectManager instance;
    //Make it a singleton
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }


    
}
