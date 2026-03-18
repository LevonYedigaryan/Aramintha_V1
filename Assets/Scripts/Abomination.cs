using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Abomination : MonoBehaviour, Evidence
{
    [SerializeField] private float strength = 100;
    private Rigidbody rb;
    private float time;
    private float wait;
    private float length = 0.1f;
    private Collider coll;
    private Vector3 rotation;
    private int action;
    private bool vomit;
    private Animator animator;
    private float vomitTime;
    private float vomitAnim = 0.08f;
    private AudioSource asource;
    private Room room;
    [SerializeField] private AudioSource hysteria;
    [SerializeField] private Player playerObject;
    [SerializeField] private AudioSource screamSound;
    [SerializeField] private GameObject[] player;
    [SerializeField] private GameObject eyes;
    [SerializeField] private String text;
    [SerializeField] public LayerMask playerLayer;
    [SerializeField] private Aramintha aramintha;
    private bool scream;
    [SerializeField] private Sprite icon;
    // Start is called before the first frame update
    void Start()
    {
        rb = this.GetComponent<Rigidbody>();
        rotation = transform.rotation.eulerAngles;
        coll = this.GetComponent<Collider>();
        animator = this.GetComponent<Animator>();
        asource = this.GetComponent<AudioSource>();
        screamSound.Stop();
        hysteria.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if (!Scream())
        {
            animator.SetBool("Scream", false);
            scream = false;
            switch (action)
            {
                case 0:
                    Jump();
                    break;
                case 1:
                    Stand();
                    break;
            }
            Counter();
        }
    }

    private void Counter()
    {
        time += Time.deltaTime;
        if (time >= wait)
        {
            wait = Random.Range(3, 15);
            time = 0;
            action++;
            action %= 2;
            if (action == 0)
            {
                hysteria.Play();
            }
            else
            {
                hysteria.Stop();
            }
        }
    }
    
    private bool Scream()
    {
        rb.velocity = new Vector3(0, rb.velocity.y, 0);
        for (int i = 0; i < player.Length; i++)
        {
            Ray ray = new Ray(eyes.transform.position, player[i].transform.position - eyes.transform.position);
            RaycastHit hit;
            Debug.DrawRay(ray.origin, ray.direction * Vector3.Distance(player[i].transform.position, eyes.transform.position), Color.green);
            if (!Physics.Raycast(ray, Vector3.Distance(eyes.transform.position, player[i].transform.position) , playerLayer) 
                && playerObject.Room())
            {
                aramintha.Go(room);
                print("Lemur");
                if (!scream)
                {
                    scream = true;
                    screamSound.Play();
                    asource.Stop();
                    hysteria.Stop();
                    animator.SetBool("Scream", true);
                }
                return true;
            }
        }
        if (scream)
        {
            screamSound.Stop();
            scream = false;
            animator.SetBool("Scream", false);
            asource.Play();
        }
        return false;
    }

    private void Stand()
    {
        if (vomit)
        {
            Vomit();
        }
        else
        {
            float x = Random.Range(0f, 1f);
            if (x < 0.005f)
            {
                asource.Play();
                vomitTime = 0;
                animator.SetTrigger("Vomit");
                Vomit();
            }
        }
        rb.velocity = new Vector3(0, rb.velocity.y, 0);
    }

    private void Vomit()
    {
        vomitTime += Time.deltaTime;
        vomit = true;
        if (vomitTime > vomitAnim)
        {
            vomitTime = 0;
            vomit = false;
        }
    }

    private void Jump()
    {
        float rotationSelected = Random.Range(-30, 30);
        rotation += new Vector3(0, + rotationSelected, 0);
        transform.rotation = Quaternion.Euler(rotation);
        Ray ray = new Ray(transform.position, -transform.up);
        Debug.DrawRay(ray.origin, ray.direction * length, Color.blue);
        if (Physics.Raycast(ray, length))
        {
            Ray obstacle = new Ray(transform.position + new Vector3(0, coll.bounds.size.y/2f, 0), transform.forward);
            RaycastHit hit;
            Debug.DrawRay(obstacle.origin, obstacle.direction * 100, Color.red);
            Physics.Raycast(obstacle, out hit);
            float distance = hit.distance;
            if (distance <= 0.01)
            {
                distance = 0.01f;
            }
            float repulsion = coll.bounds.size.z/(2*distance);
            Vector3 force = new Vector3(Random.Range(-1f, 1f), Random.Range(0f, 1f), Random.Range(-1f, 1f));
            Vector3 direction = -(transform.forward * repulsion).normalized + force;
            rb.AddForce(direction * strength, ForceMode.Impulse);
        }
    }

    public Sprite Icon()
    {
        return icon;
    }
    
    public void Interact(Player player)
    {
        player.Take(this.gameObject);
        this.gameObject.SetActive(false);
    }

    public void Use()
    {
        
    }

    public String Text()
    {
        return text;
    }
    
    public void Room(Room room)
    {
        this.room = room;
    }
    
    public Room Room()
    {
        return room;
    }
    
    public int EvID()
    {
        return 1;
    }
}
