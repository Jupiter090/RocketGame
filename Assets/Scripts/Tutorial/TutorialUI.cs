using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] List<GameObject> tutorialInstructionPanels;

    int panelShown = 0;
    bool isClicked = false;
        
    public void ShowInstructionPanel()
    {
        //Hides the previously shown panel
        if(panelShown != 0) tutorialInstructionPanels[panelShown-1].SetActive(false);
        
        tutorialInstructionPanels[panelShown].SetActive(true);
        panelShown++;
    }

    public bool IsButtonClicked()
    {
        return isClicked;
    }
    
    public void SetButtonClicked(bool clicked)
    {
        isClicked = clicked;
    }

    public void OnTutorialButtonClick()
    {
        isClicked = true;
        AudioManager.instance.PlaySound("click");
    }

    public void OnNewGameButtonClick()
    {
        SceneManager.LoadScene("Game");
    }
}