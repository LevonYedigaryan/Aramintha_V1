using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Passage : MonoBehaviour
{
    [SerializeField] private Entrance p1;
    [SerializeField] private Entrance p2;
    [SerializeField] private Door[] doors;
    [SerializeField] private Room e1;
    [SerializeField] private Room e2;
    private Room direction;
    private Aramintha aramintha;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < doors.Length; i++)
        {
            if (aramintha && direction && doors[i].Moving())
            {
                aramintha.Go(direction);
            }
        }
        e2=p2.In();
        e1=p1.In();
    }

    public Room To(Room i)
    {
        if (i == p1.In())
        {
            return p2.In();
        }
        if (i == p2.In())
        {
            return p1.In();
        }
        return null;
    }

    public GameObject GetPosition(Room room)
    {
        if (room == p1.In())
        {
            return p1.gameObject;
        }
        if (room == p2.In())
        {
            return p2.gameObject;
        }
        return null;
    }

    public void Aramintha(Aramintha aramintha)
    {
        this.aramintha = aramintha;
    }

    public Room Direction()
    {
        return direction;
    }
    
    public void Direction(Room room)
    {
        direction = room;
    }

    private void LateUpdate()
    {
        aramintha = null;
    }
}
