using System.Collections.Generic;
using UnityEngine;
public class Room : MonoBehaviour
{
    [SerializeField] private int index;
    [SerializeField] private Passage[] passages;
    [SerializeField] private float radiation = 2*60;
    [SerializeField] private GameObject point;
    private Collider[] colliders;
    private Player player;
    private bool pathVisited;
    private Aramintha aramintha;
    private int possibility;
    private bool visited;
    private int noise;
    private Room from;
    // Start is called before the first frame update
    void Start()
    {
        colliders = GetComponents<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player)
        {
            player.Radiate(Time.deltaTime/radiation);
        }
    }

    public GameObject Point()
    {
        int random = Random.Range(0, colliders.Length);
        float length = (colliders[random].bounds.size.x-1)/2;
        float width = (colliders[random].bounds.size.y-1)/2;
        point.transform.position = colliders[random].transform.position + colliders[random].bounds.center + new Vector3(Random.Range(-length, length), 0, Random.Range(-width, width));
        return point;
    }

    private void LateUpdate()
    {
        ClearVisit();
        PathVisited(false);
    }

    public Room[] PossibleRooms(int n)
    {
        visited = true;
        if (n <= 0)
        {
            return new []{this};
        }
        List<Room> rooms = new List<Room>();
        for (int i = 0; i < passages.Length; i++)
        {
            if (!passages[i].To(this).Visited())
            {
                Room[] temp = passages[i].To(this).PossibleRooms(n - 1);
                for (int j = 0; j < temp.Length; j++)
                {
                    rooms.Add(temp[j]);
                }
            }
        }
        return rooms.ToArray();
    }

    public void PathVisited(bool value)
    {
        pathVisited = value;
    }
    
    public bool PathVisited()
    {
        return pathVisited;
    }
    
    public int Possibility()
    {
        return possibility;
    }
    
    public void IncreasePossibility()
    {
        possibility++;
    }

    public void From(Room from)
    {
        this.from = from;
    }

    public Room From()
    {
        return from;
    }

    public Room[] Connected()
    {
        Room[] temp = new Room[passages.Length];
        for (int i = 0; i < passages.Length; i++)
        {
            temp[i] = passages[i].To(this);
        }
        return temp;
    }

    public int ID()
    {
        return index;
    }
    
    public bool Visited()
    {
        return visited;
    }
    
    public void ClearVisit()
    {
        visited = false;
    }

    public Passage Passage(Room to)
    {
        for (int i = 0; i < passages.Length; i++)
        {
            if (passages[i].To(this) == to)
            {
                return passages[i];
            }
        }
        return null;
    }

    public int GetNoise()
    {
        return noise;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Entrance"))
        {
            other.gameObject.GetComponent<Entrance>().In(this);
        }
        if (other.CompareTag("Aramintha"))
        {
            other.gameObject.GetComponent<Aramintha>().Room(this);
        }
        else if (other.CompareTag("Player"))
        {
           player = other.gameObject.GetComponent<Player>();
           player.Room(this);
        }
        else if (other.CompareTag("Abomination"))
        {
            other.gameObject.GetComponent<Abomination>().Room(this);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Aramintha"))
        {
            if (other.gameObject.GetComponent<Aramintha>().Room().ID() == ID())
            {
                other.gameObject.GetComponent<Aramintha>().Room(null);
            }
        }
        else if (other.CompareTag("Player"))
        {
            if (other.gameObject.GetComponent<Player>().Room().ID() == ID())
            {
                player.Room(null);
            }
            player = null;
        }
        else if (other.CompareTag("Abomination"))
        {
            if (other.gameObject.GetComponent<Player>().Room().ID() == ID())
            {
                other.gameObject.GetComponent<Abomination>().Room(null);
            }
        }
    }
}
