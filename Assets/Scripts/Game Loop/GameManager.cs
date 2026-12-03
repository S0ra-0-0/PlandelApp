using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UIObjects")]
    [SerializeField] private List<GameObject> settingsUI;

    [SerializeField] private List<GameObject> tutorialUI;

    [SerializeField] private List<GameObject> notificationUI;

    [SerializeField] private List<GameObject> trash_Bingo_Card;

    [SerializeField] private List<GameObject> Plant_Bingo_Card;

    [Header("Setting Stats")]
    private bool settingsState;

    private bool tutorialState;

    private bool Notifications;

    private enum bingo_Card_State
    {
        trash_Bingo_Card,
        plant_Bingo_Card
    };

    private bingo_Card_State bingo_State;


    private void Awake()
    {
        if (instance == null && instance != this)
        {
            instance = this;
        }
        else
        {
            Destroy(instance);
        }
    }

    public void Settings()
    {
        if (!settingsState)
        {
            for (int i = 0; i < settingsUI.Count; i++)
            {
                settingsUI[i].SetActive(true);
            }
            settingsState = true;

            Debug.Log("test");
        }
        else if (settingsState)
        {
            for (int i = 0; i < settingsUI.Count; i++)
            {
                settingsUI[i].SetActive(false);
            }
            settingsState = false;
        }
    }
    public void SwitchBingoCard()
    {
       if(bingo_State == bingo_Card_State.trash_Bingo_Card)
        {
            bingo_State = bingo_Card_State.plant_Bingo_Card;
            for (int i = 0; i < trash_Bingo_Card.Count; i++)
            {
                trash_Bingo_Card[i].SetActive(false);
                Plant_Bingo_Card[i].SetActive(true);
            }
        }
        else
        {
            bingo_State = bingo_Card_State.trash_Bingo_Card;
            for (int i = 0; i < Plant_Bingo_Card.Count; i++)
            {
                Plant_Bingo_Card[i].SetActive(false);
                trash_Bingo_Card[i].SetActive(true);
            }
        }
    }

    //public void Tutorial()
    //{
    //    if (!tutorialState)
    //    {
    //        for (int i = 0; i < tutorialUI.Count; i++)
    //        {
    //            tutorialUI[i].SetActive(true);
    //        }
    //        tutorialState = true;
    //    }
    //    else if (tutorialState)
    //    {
    //        for (int i = 0; i < tutorialUI.Count; i++)
    //        {
    //            tutorialUI[i].SetActive(false);
    //        }
    //        tutorialState = false;
    //    }
    //}

    public void Tutorial()
    {
         for (int i = 0; i < settingsUI.Count; i++)
         {
            settingsUI[i].SetActive(false);
         }

         settingsState = false;

        for (int i = 0;i < tutorialUI.Count; i++)
        {
            tutorialUI[i].SetActive(true);
        }
    }

    public void NotificationSettings()
    {
        for (int i = 0; i < settingsUI.Count; i++)
        {
            notificationUI[i].SetActive(true);
        }
    }

    public void NotificationStatusOn()
    {
         Notifications = true;

        for (int i = 0; i < settingsUI.Count; i++)
        {
            notificationUI[i].SetActive(false);
        }
    }

    public void NotificationStatusOff()
    {
        Notifications = false;

        for (int i = 0; i < settingsUI.Count; i++)
        {
            notificationUI[i].SetActive(false);
        }
    }
}
