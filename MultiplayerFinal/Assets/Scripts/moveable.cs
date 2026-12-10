using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;


public class moveable : NetworkBehaviour
{
    [SerializeField] List<Transform> points;
    private int pointIndex=0;
    [SerializeField] Rigidbody r;
    void Awake()
    {
        Transform start = new GameObject("start").transform;
        start.position = transform.position;
        points.Add(start);
    }
    [Rpc(SendTo.Server)]
    private void moveRpc()
    {
        Debug.Log("Moving door");
        r.MovePosition(points[pointIndex].position);
        pointIndex++;
        if (pointIndex >= points.Count)
        {
            pointIndex=0;
        }
    }
    public void act()
    {
        moveRpc();
    }
}
