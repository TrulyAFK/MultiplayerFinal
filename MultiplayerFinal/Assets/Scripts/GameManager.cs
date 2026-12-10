using UnityEngine;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine.SceneManagement;



public class GameManager : NetworkBehaviour
{
    [SerializeField] GameObject playerPrfab;
    [SerializeField] Transform[] spawnPoints;
    private int spawnIndex=0;
    public static GameManager  instance;
    public bool hasWon=false;
    void Awake()
    {
        instance=this;
        NetworkManager.OnClientConnectedCallback+=SpawnPlayer;
        NetworkManager.OnClientDisconnectCallback += LeaveGame;   
    }

    void SpawnPlayer(ulong player)
    {
        if(!IsHost){return;}
        NetworkObject.InstantiateAndSpawn(playerPrfab,NetworkManager.Singleton,player,true,true,false,spawnPoints[spawnIndex].position,spawnPoints[spawnIndex].rotation);
        spawnIndex++;
        Debug.Log("Spawned player");
    }
    
    public async void OnWin(ulong p)
    {
        hasWon=true;
        Debug.Log("Win Condition Reached");
        PlayerControl control = NetworkManager.LocalClient.PlayerObject.GetComponent<PlayerControl>();
        control.UI.fontSize = 50;
        control.UI.color=Color.green;
        control.UI.text="You Win";
        await Awaitable.WaitForSecondsAsync(3);
        LeaveGame(p);
    }
    public async void LeaveGame(ulong _p)
    {
        NetworkManager.Shutdown();
        try{
            foreach (var s in MultiplayerService.Instance.Sessions.Values)
            {
                if (s.IsHost)
                {
                    await s.AsHost().DeleteAsync();
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.Log($"Failed to delete session: {e.Message}");
        }
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(0);
    }
}
