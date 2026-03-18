using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Pan : MonoBehaviour, Evidence
{
    [SerializeField] private Sprite icon;
    [SerializeField] private String text;
    [SerializeField] private Aramintha aramintha;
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
        aramintha.Pan();
        this.gameObject.SetActive(false);
    }

    public String Text()
    {
        return text;
    }

    public int EvID()
    {
        return 0;
    }
}
