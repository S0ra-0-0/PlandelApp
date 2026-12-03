using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Utilitis : MonoBehaviour
{
    [Header("Bingo Kaart Slot Button Status")]
    public bool slot_Button_Checked;

    private int amount_Of_Bingos;

    [SerializeField] private List<Utilitis> horizontal_Bingo;

    [SerializeField] private List<Utilitis> vertical_Bingo;

    [SerializeField] private List<Utilitis> diagonal_Bingo;

    public void SwitchScenes(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void PressSettings()
    {
        GameManager.instance.Settings();
    }

    public void PressTutorial()
    {
        GameManager.instance.Tutorial();
    }

    public void PressNotifications()
    {
        GameManager.instance.NotificationSettings();
    }

    public void NotificationsOn()
    {
        GameManager.instance.NotificationStatusOn();
    }

    public void NotificationsOff()
    {
        GameManager.instance.NotificationStatusOff();
    }

    public void SwitchBingoCard()
    {
        GameManager.instance.SwitchBingoCard();
    }

    public void Cross_Out_Slot(GameObject Cross_Out)
    {
        if(slot_Button_Checked == false)
        {
            gameObject.GetComponent<Image>().color = Color.darkGray;
            slot_Button_Checked = true;
            Cross_Out.SetActive(true);

            int horizontalCheckedSlots = 0;
            for (int i = 0; i < horizontal_Bingo.Count; i++)
            {
                if (horizontal_Bingo[i].GetComponent<Utilitis>().slot_Button_Checked == true)
                {
                    horizontalCheckedSlots += 1;
                }
            }

            if(horizontalCheckedSlots >= 4)
            {
                amount_Of_Bingos += 1;
                Debug.Log("Bingo");
            }
        }
    }
}
