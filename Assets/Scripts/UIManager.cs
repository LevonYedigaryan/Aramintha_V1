using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private float dotMagnify = 2f;
    [SerializeField] private float inventoryMagnify = 1.2f;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private string info;
    [SerializeField] private Image[] inventory;
    [SerializeField] private Image[] children;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Player player;
    [SerializeField] private Image radiation;
    [SerializeField] private GameObject game;
    [SerializeField] private Image dog;
    [SerializeField] private Image pan;
    [SerializeField] private Image finger;
    [SerializeField] private Image painting;
    [SerializeField] private Image geiger;
    [SerializeField] private GameObject win;
    private GameObject[] panels;
    private GameObject currentPanel;
    private bool big;
    private Vector3 dotInitialScale;
    private Vector3 imageInitialScale = Vector3.one;
    private int hand;
    // Start is called before the first frame update
    void Awake()
    {
        win.SetActive(false);
        panels = new GameObject[] { game, settingsPanel, inventoryPanel };
        text.SetText("");
        dotInitialScale = image.transform.localScale;
        imageInitialScale = inventory[0].transform.localScale;
        Play();
    }

    // Update is called once per frame
    void Update()
    {
        radiation.fillAmount = player.Radiation();
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            currentPanel = inventoryPanel;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            player.move = false;
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentPanel == game)
            {
                currentPanel = settingsPanel;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                player.move = false;
            }
            else
            {
                Play();
            }
        }
        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != currentPanel)
            {
                panels[i].SetActive(false);
            }
            else
            {
                panels[i].SetActive(true);
            }
        }
    }

    public void Hand(int i)
    {
        inventory[hand].transform.localScale = imageInitialScale;
        inventory[i].transform.localScale = inventoryMagnify * imageInitialScale;
        hand = i;
    }

    public void UpdateInventory(GameObject[] p)
    {
        int ev = 0;
        for (int i = 0; i < p.Length; i++)
        {
            Pickable pick = p[i]?.GetComponent<Pickable>();
            Debug.Log(pick);
            if (pick != null)
            {
                children[i].sprite = pick.Icon();
                children[i].color = new Color32(255, 255, 255, 255);
                Evidence evidence = p[i].GetComponent<Evidence>();
                if (evidence!=null)
                {
                    ev++;
                    switch (evidence.EvID())
                    {
                        case 0:
                            pan.color = new Color32(255, 255, 255, 255);
                            break;
                        case 1:
                            dog.color = new Color32(255, 255, 255, 255);
                            break;
                        case 2:
                            finger.color = new Color32(255, 255, 255, 255);
                            break;
                        case 3:
                            painting.color = new Color32(255, 255, 255, 255);
                            break;
                        case 4:
                            geiger.color = new Color32(255, 255, 255, 255);
                            break;
                    }
                }
            }
            else
            {
                children[i].color = new Color32(255, 255, 255, 0);
            }
        }
        if (ev >= 5)
        {
            win.SetActive(true);
        }
    }

    public void Interactable(bool interactable)
    {
        if (interactable && !big)
        {
            image.transform.localScale = dotMagnify * dotInitialScale;
            text.SetText(info);
            big = true;
        }
        else if (!interactable && big)
        {
            image.transform.localScale = dotInitialScale;
            text.SetText("");
            big = false;
        }
    }

    public void Play()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        currentPanel = game;
        player.move = true;
    }

    public void LoadScene(int i)
    {
        SceneManager.LoadScene(i);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Win()
    {
        Application.OpenURL("https://www.instagram.com/aramintha_edevane?utm_source=ig_web_button_share_sheet&igsh=ZDNlZDc0MzIxNw==");
        SceneManager.LoadScene(2);
    }
}
