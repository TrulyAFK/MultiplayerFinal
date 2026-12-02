using UnityEngine;
using Unity.Netcode;


public class GameManager : NetworkBehaviour
{
    [SerializeField] GameObject playerPrfab;
    [SerializeField] Transform[] spawnPoints;
    private int spawnIndex=0;
    void Awake()
    {
        NetworkManager.OnClientConnectedCallback+=SpawnPlayer;
    }
    
    void SpawnPlayer(ulong player)
    {
        if(!IsHost){return;}
        NetworkObject.InstantiateAndSpawn(playerPrfab,NetworkManager.Singleton,player,true,true,false,spawnPoints[spawnIndex].position,spawnPoints[spawnIndex].rotation);
        spawnIndex++;
        Debug.Log("Spawned player");
    }
    
}
