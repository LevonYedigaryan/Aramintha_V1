using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;

public class Door : MonoBehaviour, Interactable
{
    [SerializeField] private int index;
    [SerializeField] Vector3 direction;
    [SerializeField] private float speed;
    [SerializeField] private Passage passage;
    private Vector3 initialRotation;
    private Vector3 finalRotation;
    private bool locked=false;
    private Vector3 rotation;
    private bool process=false;
    private
    // Start is called before the first frame update
    void Start()
    {
        rotation = transform.rotation.eulerAngles;
        initialRotation = transform.eulerAngles;
        finalRotation = initialRotation + direction * 90;
        if (index != 0)
        {
            locked = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (process)
        {
            Open();
        }
    }

    public void Interact(Player player)
    {
        if (locked)
        {
            Pickable hand = player.Hand().GetComponent<Pickable>();
            if (hand.GetType() == typeof(Key))
            {
                Key key = (Key)hand;
                if (key.Index() == index)
                {
                    locked=false;
                    process = true;
                    Destroy(key.gameObject);
                }
            }
        }
        else
        {
            process = true;
        }
    }

    public void Unlock(int i)
    {
        if (index == i)
        {
            locked = false;
        }
    }

    public void Interact(Aramintha aramintha)
    {
        if (!locked)
        {
            process = true;
        }
    }

    private void Open()
    {
        rotation +=  Time.deltaTime * speed * direction;
        if ((rotation.y < initialRotation.y && rotation.y < finalRotation.y) ||
            (rotation.y > initialRotation.y && rotation.y > finalRotation.y))
        {
            direction *= -1;
            rotation = finalRotation;
            initialRotation = rotation;
            finalRotation = initialRotation + direction * 90;
            process = false;
        }
        transform.rotation = Quaternion.Euler(rotation);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (process)
        {
            process = false;
            direction *= -1;
            finalRotation = initialRotation;
            initialRotation = transform.eulerAngles;
        }
    }

    public bool Moving()
    {
        return process;
    }
}
