using System;
using TMPro;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : NetworkBehaviour
{
    [Header("Atributes")]
    [SerializeField] float speed=10;
    [SerializeField] float rotateSpeed=50;
    [SerializeField] float jumpForce = 5;
    [Header("Input References")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference rotate;
    [SerializeField] InputActionReference toggleMenu;
    [SerializeField] InputActionReference jump;
    [SerializeField] InputActionReference interact;
    [Header("Component Reference")]
    [SerializeField] Rigidbody rb;
    [SerializeField] Camera cam;
    [SerializeField] AudioListener sound;
    [SerializeField] public TMP_Text UI;
    private float Vrotation;
    private bool cursorLocked=false;

    private Vector2 _moveValue;
    private Vector2 _rotateDir;
    private ulong PlayerId;
    LayerMask layerMask;
    private GameObject canInteract;
    void Awake()
    {
        layerMask=LayerMask.GetMask("Interactable");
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
        jump.action.performed+=context=>{Jump();};
        interact.action.performed+=context=>{tryInteract();};
        _moveValue=move.action.ReadValue<Vector2>();
        _rotateDir=rotate.action.ReadValue<Vector2>();
        Move();
        DetectInteractable();
    }
    void Move()
    {
        if (cursorLocked)
        {
            rb.transform.Rotate(Vector3.up * _rotateDir.x *rotateSpeed * Time.deltaTime);
            Vrotation-=_rotateDir.y *rotateSpeed * Time.deltaTime;
            Vrotation = Math.Clamp(Vrotation,-90f,90f);
            cam.transform.localRotation=Quaternion.Euler(Vrotation,cam.transform.localRotation.y,cam.transform.rotation.z);
            
        }
        Vector3 dir = (transform.forward * _moveValue.y + transform.right * _moveValue.x) * speed;
        dir.y = rb.linearVelocity.y;
        rb.linearVelocity = dir;
    }
    void Jump()
    {
        Ray ray = new Ray(transform.position, Vector3.down);
        if (Physics.Raycast(ray, 1.5f))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    void tryInteract()
    {
        if (canInteract)
        {
            Interactable ob = canInteract.GetComponent<Interactable>();
            ob.Interact();
        }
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
    void DetectInteractable()
    {
        if (!GameManager.instance.hasWon)
        {
            RaycastHit hit;
            Ray ray = new Ray(cam.transform.position,cam.transform.TransformDirection(Vector3.forward));
            Debug.DrawRay(cam.transform.position,cam.transform.TransformDirection(Vector3.forward));
            if (Physics.Raycast(ray,out hit,5,layerMask)){
                canInteract=hit.collider.gameObject;
                UI.text="Press E";
            }else
            {
                canInteract=null;
                UI.text="";
            }
        }
        
    }
}
