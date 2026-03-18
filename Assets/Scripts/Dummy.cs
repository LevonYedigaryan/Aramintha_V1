using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dummy : MonoBehaviour, Evidence
{
    [SerializeField] private int id;
    [SerializeField] Sprite icon;
    [SerializeField] private String text;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
    
    public String Text()
    {
        return text;
    }

    public int EvID()
    {
        return id;
    }
}
