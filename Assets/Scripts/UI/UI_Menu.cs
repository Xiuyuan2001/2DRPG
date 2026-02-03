using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UI_Menu : MonoBehaviour
{
    [SerializeField] private string MainScene = "MainScene";
    [SerializeField] private GameObject ContinueButton;

    public void Start()
    {
        if(SaveManager.instance != null && !SaveManager.instance.HaveSaveData())
        {
            ContinueButton.GetComponentInChildren<TextMeshProUGUI>().color = Color.gray;
            ContinueButton.GetComponent<Button>().interactable = false;
        }
        else
        {
            ContinueButton.GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
            ContinueButton.GetComponent<Button>().interactable = true;
        }
    }

    public void Continue()
    { 
        //SaveManager.instance.LoadGame();
        SceneManager.LoadScene(MainScene);
    }

    public void NewGame()
    {
        SaveManager.instance.DeleteDataFile();
        SceneManager.LoadScene(MainScene);
    }

    public void QuieGame()
    { 
        Application.Quit();
    }
}
