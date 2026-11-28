using Unity.Netcode;
using UnityEngine;

public class SpawnStuffQuick : NetworkBehaviour
{
    public GameObject ballPrefab;


    public void SpawnHundred()
    {
        SpawnHundredRpc();  
    }

    [Rpc(SendTo.Server, Delivery = RpcDelivery.Reliable)]
    public void SpawnHundredRpc()
    {
        if (!IsServer) return;
        for (int i = 100; i >= 1; i--)
        {
            //Spawn in random location
            float x = Random.Range(-4.5f, 4.5f);
            float z = Random.Range(-4.5f, 4.5f);
            //Instantiate summons gameobject :_( Not networked
            GameObject ball = Instantiate(ballPrefab, new Vector3(x, 10, z), Quaternion.identity);
            //Turning gameobject into networked object
            NetworkObject networkBall = ball.GetComponent<NetworkObject>();
            networkBall.Spawn();
        }
        
    }
    
}
