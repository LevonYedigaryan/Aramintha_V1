using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class Player : MonoBehaviour
{
    [SerializeField] Camera eyes;
    [SerializeField] private float rsX=1;
    [SerializeField] private float rsY=1;
    [SerializeField] private float speed=1;
    [SerializeField] private float strength=1;
    [SerializeField] private UIManager manager;
    [SerializeField] public LayerMask playerLayer;
    [SerializeField] private float mouse=100;
    [SerializeField] private Aramintha aramintha;
    public bool move=true;
    private float dying=-1f;
    private float radiation;
    private Room room;
    private Vector3 initPos;
    private int hand;
    private GameObject[] inventory;
    private Rigidbody rb;
    private float xRotation=0;
    private float yRotation=0;
    // Start is called before the first frame update
    void Start()
    {
        initPos = transform.position;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        rb=GetComponent<Rigidbody>();
        inventory=new GameObject[5];
        hand = 0;
        manager.Hand(hand);
    }

    // Update is called once per frame
    void Update()
    {
        if (dying < 0)
        {
            if (move)
            {
                RadiationManager();
                Move();
                Interact();
                ChangeHand();
            }
        }
        else
        {
            dying+=Time.deltaTime;
            if (dying > 0.5f)
            {
                dying = -1f;
                transform.position=initPos;
            }
        }
    }

    private void RadiationManager()
    {
        if (radiation >= 1)
        {
            radiation = 0;
            Die();
        }
        if (!room || room.ID()<0)
        {
            radiation = 0;
        }
    }

    public void Radiate(float r)
    {
        radiation += r;
    }

    public float Radiation()
    {
        return radiation;
    }

    public Room Room()
    {
        return room;
    }

    private void ChangeHand()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            hand = 0;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            hand = 1;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            hand = 2;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            hand = 3;
        }
        else if (Input.mouseScrollDelta.y > 0)
        {
            hand++;
            hand %= 5;
        }
        else if (Input.mouseScrollDelta.y < 0)
        {
            hand--;
            if (hand < 0)
            {
                hand = 4;
            }
        }
        manager.Hand(hand);
    }
    
    public GameObject Hand()
    {
        return inventory[hand];
    }

    public void Room(Room room)
    {
        this.room = room;
    }

    private void Interact()
    {
        Ray ray = eyes.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 2f, playerLayer) && hit.collider.GetComponent<Interactable>() != null)
        {
            manager.Interactable(true);
            if (Input.GetKeyDown(KeyCode.E))
            {
                hit.collider.GetComponent<Interactable>().Interact(this);
            }
        }
        else
        {
            manager.Interactable(false);
        }
    }

    public void Take(GameObject obj)
    {
        Debug.Log(obj);
        bool free=false;
        int i;
        for (i = 0; i < inventory.Length; i++)
        {
            if (inventory[i] == null)
            {
                free = true;
                break;
            }
        }
        if (i!=inventory.Length)
        {
            inventory[i]=obj;
            manager.UpdateInventory(inventory);
        }
        print("Khndzoreni");
    }

    private void Move()
    {
        float mouseX = Input.GetAxis("Mouse X")*mouse*Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y")*mouse*Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);
        xRotation -= mouseY;
        xRotation = math.clamp(xRotation, -90f, 90f);
        eyes.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        
        
        rb.velocity = new Vector3(0, rb.velocity.y, 0);
        rb.angularVelocity = new Vector3(0, rb.angularVelocity.y, 0);
            Ray ray = new Ray(transform.position, Vector3.down);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 1.2f))
            {
                transform.position += speed * Time.deltaTime * (transform.forward * Input.GetAxis("Vertical") +
                                                                transform.right * Input.GetAxis("Horizontal"));
                /*
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    rb.AddForce(new Vector3(0, 1, 0) * strength, ForceMode.Impulse);
                }
                */
            }
    }

    public void Die()
    {
        dying = 0;
        float cosineValue = Vector3.Dot(aramintha.transform.position - this.transform.position, transform.forward.normalized) / Vector3.Distance(aramintha.transform.position, transform.position);
        float angleInRadians = Mathf.Acos(cosineValue);
        float angleInDegrees = Mathf.Rad2Deg * angleInRadians;
        Vector3 rot = transform.eulerAngles - angleInDegrees * Vector3.up;
        transform.rotation = Quaternion.Euler(rot);
    }

    public void Kill()
    {
        transform.position=initPos;
    }
}
