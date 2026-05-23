using System;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject[] menus;
    private GameObject activeMenu;

    [SerializeField] private Volume globalVolume;
    private DepthOfField dOF;

    [SerializeField] private TMP_Text[] moneyIndicators;

    void Start()
    {
        //menus[0] is always main menu
        activeMenu = menus[0];
        BackToMainMenu();
        RefreshMoneyIndicators();

        DebugFunc();
    }

    public void OnPlayButton()
    {
        //Tutorial level
        if (!PlayerPrefs.HasKey("tutorialShown"))
        {
            SceneManager.LoadScene("Tutorial");
            return;
        }
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        AudioManager.instance.PlaySound("click");
    }

    public void RefreshMoneyIndicators()
    {
        Array.ForEach(moneyIndicators, txt => txt.text = $"{CurrencyManager.instance.GetMoneyAmount()}<sprite=0>");
    }

    #region Menus

    //!!!DO NOT USE FOR SWITCHING TO MAIN MENU!!!
    public void OpenMenu(GameObject menu)
    {
        foreach(GameObject GO in menus)
        {
            if(GO == menu)
            {
                //Set the current menu invisible and show the desired menu
                activeMenu.SetActive(false);
                GO.SetActive(true);
                activeMenu = GO;

                //Adds extra blur when player is in different menu then main menu
                globalVolume.profile.TryGet(out dOF);
                dOF.focalLength.value = 40f;
            }
        }
        AudioManager.instance.PlaySound("click");
    }
    public void BackToMainMenu()
    {
        Array.ForEach(menus, menu => menu.SetActive(false));
        menus[0].SetActive(true);
        activeMenu = menus[0];

        //Removes the extra blur added previously
        globalVolume.profile.TryGet(out dOF);
        dOF.focalLength.value = 23f;
    }

    #endregion

        #region Debug

    [Header("Debug")]
    [SerializeField] private TMP_Text debugVersionTxt;

    void DebugFunc()
    {
        if(!Debug.isDebugBuild) return;

        debugVersionTxt.gameObject.SetActive(true);
        debugVersionTxt.text = $"v {Application.version}";
    }

    #endregion
}