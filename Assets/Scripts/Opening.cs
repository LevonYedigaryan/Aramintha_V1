using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class Opening : MonoBehaviour
{
    private float timer;
    [SerializeField] private GameObject menu;
    [SerializeField] private VideoPlayer player;
    [SerializeField] private GameObject skip;
    // Start is called before the first frame update
    void Start()
    {
        skip.SetActive(true);
        menu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        timer+= Time.deltaTime;
        if (timer >= 48.11)
        {
            Menu();
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                player.Pause();
                Menu();
            }
        }
    }

    private void Menu()
    {
        menu.SetActive(true);
        skip.SetActive(false);
    }
}
