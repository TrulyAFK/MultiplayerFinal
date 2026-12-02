using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : NetworkBehaviour
{
    [Header("Atributes")]
    [SerializeField] float speed=10;
    [SerializeField] float rotateSpeed=50;
    [Header("Input References")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference rotate;
    [SerializeField] InputActionReference toggleMenu;
    [Header("Component Reference")]
    [SerializeField] Rigidbody rb;
    [SerializeField] Camera cam;
    [SerializeField] AudioListener sound;
    private bool cursorLocked=false;

    private Vector2 _moveDir;
    private float _rotateDir;
    void Awake()
    {
        rb.maxAngularVelocity=0;
        sound.enabled=false;
        cam.enabled=false;
    }
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (IsOwner)
        {
            sound.enabled=true;
            cam.enabled=true;
            toggleMouse();
        }
    }
    void Update()
    {
        if (!IsOwner){return;}
        toggleMenu.action.performed+=context => {toggleMouse();};
        _moveDir=move.action.ReadValue<Vector2>();
        _rotateDir=rotate.action.ReadValue<Vector2>().x;
    }
    void FixedUpdate()
    {
        if (!IsOwner){return;}
        if (cursorLocked)
        {
            rb.transform.Rotate(Vector3.up*_rotateDir*rotateSpeed*Time.deltaTime);
        }
        rb.AddRelativeForce(new Vector3(_moveDir.x*speed,rb.linearVelocity.y,_moveDir.y*speed),ForceMode.VelocityChange);
        //rb.linearVelocity=new Vector3(_moveDir.x*speed,rb.linearVelocity.y,_moveDir.y*speed);
    }
    void toggleMouse()
    {
        cursorLocked=!cursorLocked;
        if (cursorLocked)
        {
            Cursor.lockState=CursorLockMode.Locked;
        }
        else
        {
            Cursor.lockState=CursorLockMode.None;
        }
    }
}
