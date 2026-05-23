using System;
using System.Collections.Generic;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    public Dictionary<StatType, float> statTypeToValue = new Dictionary<StatType, float>();
    public static event Action OnPlayerDied;
    
    [SerializeField] TouchControl touchControl;
    [SerializeField] ScoreLogic scoreLogic;
    [SerializeField] TimerSystem timerSystem;
    [SerializeField] KillCounter killCounter;

    [SerializeField] GameOverUI ui;

    public void OnGameOver()
    {
        OnPlayerDied?.Invoke();
        //Gets values of stats
        statTypeToValue = new Dictionary<StatType, float>();
        statTypeToValue.Add(StatType.Score, scoreLogic.GetScore());
        statTypeToValue.Add(StatType.TimeSurvivedFor, timerSystem.GetTimePlayerSurvivedFor());
        statTypeToValue.Add(StatType.CurrencyGained, CurrencyManager.instance.GetAmountOfMoneyGainedInSession(scoreLogic.GetScore()));
        statTypeToValue.Add(StatType.EnemiesKilled, killCounter.GetAmountOfKills());

        //Stops player from moving the rocket to different direction
        touchControl.SetHasEnded(true);
        //Stops playing rocket's sound
        AudioManager.instance.StopSound("rocketExhaust");
        AudioManager.instance.PlaySound("enemyDie");
        //Adds money to player based on the score
        CurrencyManager.instance.AddMoney(scoreLogic.GetScore());
        
        //Shows player fail screen
        ui.ShowGameOverScreen();
    }
}
