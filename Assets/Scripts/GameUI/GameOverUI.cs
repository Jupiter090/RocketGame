using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] GameObject failScreenOverlay;
    TMP_Text scoreTxt;
    [SerializeField] ScoreLogic scoreLogic;
    [SerializeField] OverlaySystem overlaySystem;
    [SerializeField] TouchControl touchControl;
    int moneyMultiplier = 1;

    void Awake()
    {
        scoreTxt = failScreenOverlay.transform.GetChild(1).GetComponent<TMP_Text>();
    }

    public void GameOver()
    {
        //Shows player fail screen
        overlaySystem.SetOverlayActive(failScreenOverlay);
        scoreTxt.text = $"Score: {scoreLogic.GetScore()}";

        //Stops player from moving the rocket to differnt direction
        touchControl.SetHasEnded(true);
        //Stops playing rocket's sound
        AudioManager.instance.StopSound("rocketExhaust");
        //Adds money to player based on the score
        float money = MathF.Round(scoreLogic.GetScore() * moneyMultiplier);
        CurrencyManager.instance.AddMoney(money);
    }

    public void OnRetryBtnClick()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        touchControl.SetHasEnded(false);
        AudioManager.instance.PlaySound("click");
    }

    public void OnMainMenuBtnClick()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        AudioManager.instance.PlaySound("click");
    }

    public void SetMoneyMultiplier(int amount)
    {
        moneyMultiplier = amount;
    }
}