using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class Aramintha : MonoBehaviour
{
    [SerializeField] private GameObject eyes;
    [SerializeField] private Room[] rooms;
    [SerializeField] private Room room;
    [SerializeField] private GameObject[] playerDots;
    [SerializeField] private Player player;
    [SerializeField] private Pan handPan;
    [SerializeField] private Pan headPan;
    [SerializeField] private Animator animator;
    [SerializeField] public LayerMask playerLayer;
    [SerializeField] private Passage[] passages;
    [SerializeField] private AudioSource pan;
    [SerializeField] private AudioSource laugh;
    [SerializeField] private AudioSource scream;
    private Vector3 still;
    private float stillTime=0;
    private float killing=-1f;
    private Room old;
    private int encounter;
    private float interest=0.001f;
    private NavMeshAgent agent;
    private Stack<GameObject> path = new Stack<GameObject>();
    private GameObject next;
    private Door door;
    private float panCounter;
    private bool visiting;
    private bool hand;
    private float laughTimer=-1;
    private float laughTime;
    // Start is called before the first frame update
    void Start()
    {
        still = transform.position;
        agent = GetComponent<NavMeshAgent>();
        panCounter = -1;
    }

    // Update is called once per frame
    void Update()
    {
        if (killing<0)
        {
            if (transform.position == still)
            {
                stillTime+=Time.deltaTime;
            }
            else
            {
                still = transform.position;
                stillTime=0;
            }
            if (stillTime >= 3f)
            {
                GoRandomRoom();
            }
            PassageManager();
            PanManager();
            if (!See())
            {
                MoveRandom();
            }
        }
        if(killing >= 0)
        {
            killing+=Time.deltaTime;
            if (killing > 0.5f)
            {
                killing = -1f;
            }
        }
        LaughManager();
    }

    private void LaughManager()
    {
        if (laughTimer < 0)
        {
            laughTimer=0;
            laughTime=Random.Range(30f, 120f);
        }
        else if (laughTimer < laughTime)
        {
            laughTimer+=Time.deltaTime;
        }
        else
        {
            laughTimer=-1;
            laugh.Play();
        }
    }

    private void Visit(Room room)
    {
        visiting = true;
        next = room.Point();
    }

    private void PassageManager()
    {
        Room[] temp = room.Connected();
        for (int i = 0; i < temp.Length; i++)
        {
            room.Passage(temp[i]).Aramintha(this);
        }
    }

    private void MoveRandom()
    {
        if (agent.speed > 1f)
        {
            PanHead();
            agent.speed = 1f;
            GoRandomRoom();
        }
        if (next)
        {
            agent.speed = 1f;
            agent.SetDestination(next.transform.position);
            Ray ray = new Ray(eyes.transform.position, next.transform.position - eyes.transform.position);
            Debug.DrawRay(ray.origin, ray.direction * Vector3.Distance(eyes.transform.position, next.transform.position), Color.green);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, Vector3.Distance(eyes.transform.position, next.transform.position)))
            {
                if (hit.collider.CompareTag("Door") && Vector3.Distance(new Vector3(transform.position.x, 0, transform.position.z), new Vector3(next.transform.position.x, 0, next.transform.position.z)) < 3f)
                {
                    door = hit.collider.gameObject.GetComponent<Door>();
                    door.Interact(this);
                }
            }
            float range;
            if (visiting)
            {
                range = 3f;
            }
            else
            {
                range = 0.1f;
            }
            if (Vector3.Distance(new Vector3(transform.position.x, 0, transform.position.z), new Vector3(next.transform.position.x, 0, next.transform.position.z)) < range)
            {
                if (door)
                {
                    door.Interact(this);
                    door = null;
                }
                if (path.Count > 0)
                {
                    next = path.Pop();
                }
                else
                {
                    next = null;
                    if (!visiting)
                    {
                        Visit(room);
                    }
                    else
                    {
                        visiting = false;
                    }
                }
            }
        }
        if(!next)
        {
            GoRandomRoom();
        }
    }

    private void PanManager()
    {
        if (! (handPan && headPan))
        {
            handPan = null;
            headPan = null;
        }
        if (panCounter >= 0)
        {
            panCounter += Time.deltaTime;
        }
        if (panCounter >= 0.1f && headPan && handPan)
        {
            panCounter = -1f;
            headPan.gameObject.SetActive(!hand);
            handPan.gameObject.SetActive(hand);
        }
    }

    private bool See()
    {
        for (int i = 0; i < playerDots.Length; i++)
        {
            Ray ray = new Ray(eyes.transform.position, playerDots[i].transform.position - eyes.transform.position);
            Debug.DrawRay(ray.origin, ray.direction * Vector3.Distance(playerDots[i].transform.position, eyes.transform.position), Color.yellow);
            if (!Physics.Raycast(ray, Vector3.Distance(eyes.transform.position, playerDots[i].transform.position) , playerLayer) && 
                player.Room() &&
                Vector3.Dot(player.transform.position - eyes.transform.position, transform.forward.normalized) / Vector3.Distance(playerDots[i].transform.position, eyes.transform.position)>-0.173)
            {
                Chase();
                if (Vector3.Distance(eyes.transform.position, playerDots[i].transform.position) < 1f)
                {
                    killing = 0;
                    if (hand)
                    {
                        pan.Play();
                    }
                    scream.Play();
                    animator.SetTrigger("Kill");
                    player.Die();
                    float cosineValue = Vector3.Dot(player.transform.position - this.transform.position, transform.forward.normalized) / Vector3.Distance(player.transform.position, transform.position);
                    float angleInRadians = Mathf.Acos(cosineValue);
                    float angleInDegrees = Mathf.Rad2Deg * angleInRadians;
                    Vector3 rot = transform.eulerAngles - angleInDegrees * Vector3.up;
                    transform.rotation = Quaternion.Euler(rot);
                    agent.SetDestination(transform.position);
                    return true;
                }
                agent.SetDestination(player.transform.position);
                return true;
            }
        }
        return false;
    }

    private void PanHand(bool hand)
    {
        this.hand = hand;
        panCounter = 0;
        if (handPan && headPan)
        {
            if (!hand)
            {
                animator.SetTrigger("PutPan");
            }
            else
            {
                animator.SetTrigger("GetPan");
            }
        }
    }

    public void Pan()
    {
        handPan = null;
        headPan = null;
    }

    private void PanHead(bool head)
    {
        PanHand(!head);
    }
    
    private void PanHand()
    {
        PanHand(true);
    }
    
    private void PanHead()
    {
        PanHand(false);
    }

    public void Go(Room go)
    {
        path = Path(go);
        next = path.Pop();
    }
    
    private void GoRandomRoom()
    {
        int random;
        do
        {
            random = Random.Range(0, rooms.Length);
        } while (room && random == room.ID());
        print(random);
        while (path.Count <= 0)
        {
            path = Path(rooms[random]);
        }
        next = path.Pop();
    }

    private Stack<GameObject> Path(Room to)
    {
        Queue<Room> road = new Queue<Room>();
        Room current = room;
        current.PathVisited(true);
        while (current != to)
        {
            for (int i = 0; i < current.Connected().Length; i++)
            {
                try
                {
                    if (!current.Connected()[i].PathVisited())
                    {
                        current.Connected()[i].PathVisited(true);
                        road.Enqueue(current.Connected()[i]);
                        current.Connected()[i].From(current);
                    }
                }
                catch (Exception e)
                {
                    print("hi");
                }
            }
            current = road.Dequeue();
        }
        Stack<GameObject> points = new Stack<GameObject>();
        while (current != room)
        {
            Passage pass = current.Passage(current.From());
            points.Push(pass.GetPosition(current));
            current = current.From();
            points.Push(pass.GetPosition(current));
        }
        return points;
    }

    public void Room(Room room)
    {
        this.room = room;
    }
    
    public Room Room()
    {
        return room;
    }

    private void Chase()
    {
        if (agent.speed < 3.5f)
        {
            encounter++;
            interest = encounter/(encounter+1);
            player.Room().IncreasePossibility();
            if (handPan && headPan)
            {
                if (!hand && panCounter<0)
                {
                    PanHand();
                }
            }
            else
            {
                animator.SetTrigger("RunNoPan");
            }
            agent.speed = 3.5f;
        }
    }
}
