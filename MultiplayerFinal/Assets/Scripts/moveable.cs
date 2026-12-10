using Unity.Netcode;
using UnityEngine;

public class moveable : NetworkBehaviour
{
    [SerializeField] Transform end;
    [SerializeField] Rigidbody r;
    private Transform start;
    
    void Awake()
    {
        start=r.transform;
    }
    [Rpc(SendTo.Server)]
    private void moveRpc()
    {
        Debug.Log("Moving door");
        if (r.transform.position == start.position)
        {
            Transform endPoint = r.transform;
            r.MovePosition(end.position);
            end=endPoint;
        } else
        {
            r.MovePosition(start.position);
        }
        
    }
    public void act()
    {
        moveRpc();
    }
}
