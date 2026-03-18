using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entrance : MonoBehaviour
{
    [SerializeField] Room room;
    [SerializeField] private Passage passage;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public Room In()
    {
        return room;
    }

    public void In(Room room)
    {
        this.room = room;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            passage.Direction(room);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && passage.Direction() == room)
        {
            passage.Direction(null);
        }
    }
}
