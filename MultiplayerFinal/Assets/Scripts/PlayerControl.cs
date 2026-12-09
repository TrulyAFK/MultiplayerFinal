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

    private Vector2 _moveValue;
    private Vector2 _rotateDir;
    private ulong PlayerId;
    void Awake()
    {
        NetworkManager.OnClientConnectedCallback += GetID;
        rb.maxAngularVelocity=0;
        sound.enabled=false;
        cam.enabled=false;
    }
    private void GetID(ulong id)
    {
        PlayerId = id;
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
        _moveValue=move.action.ReadValue<Vector2>();
        _rotateDir=rotate.action.ReadValue<Vector2>();
        MoveRpc();
    }

    void MoveRpc()
    {
        if (cursorLocked)
        {
            rb.transform.Rotate(Vector3.up * _rotateDir.x * rotateSpeed * Time.deltaTime);
            cam.transform.Rotate(Vector3.right * -_rotateDir.y * rotateSpeed * Time.deltaTime);
        }
        Vector3 dir = (transform.forward * _moveValue.y + transform.right * _moveValue.x) * speed;
        dir.y = rb.linearVelocity.y;
        rb.linearVelocity = dir;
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
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {

            GameManager.instance.OnWin(PlayerId);
        }
    }
}
