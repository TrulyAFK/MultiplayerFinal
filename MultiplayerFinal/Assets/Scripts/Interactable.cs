using Unity.Netcode;
using UnityEngine;


public class Interactable : NetworkBehaviour
{
    [SerializeField] moveable[] door;
    public bool activated=false;
    
    private Material m;
    void Awake()
    {
        m=GetComponent<Renderer>().material;
    }
    [Rpc(SendTo.ClientsAndHost)]
    private void InteractRPC()
    {
        if(!IsServer){return;}

        Debug.Log("Interacted");
        foreach(var d in door)
        {
            d.act();
        }
        if (activated)
        {
            m.color=Color.green;
            activated=false;
        } else
        {
            m.color=Color.red;
            activated=true;
        }
    }
    public void Interact()
    {
        InteractRPC();
    }
}
