using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scanner : MonoBehaviour, Interactable
{
    [SerializeField] private Door d1;
    [SerializeField] private Door d2;
    [SerializeField] private int i;
    [SerializeField] private AudioSource audio;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(Player player)
    {
        if (player.Hand().GetComponent<Finger>())
        {
            d1.Unlock(i);
            d2.Unlock(i);
            audio.Play();
        }
    }
}
