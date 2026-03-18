using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Key : MonoBehaviour, Pickable
{
    [SerializeField] private int index;
    [SerializeField] private Sprite icon;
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
    
    public String Text()
    {
        return text;
    }

    public int Index()
    {
        return index;
    }
    
    public void Interact(Player player)
    {
        player.Take(this.gameObject);
        this.gameObject.SetActive(false);
    }

    public void Throw()
    {
        
    }

    public void Pick()
    {
        
    }

    public void Put()
    {
        
    }

    public void Use()
    {
        
    }
}
