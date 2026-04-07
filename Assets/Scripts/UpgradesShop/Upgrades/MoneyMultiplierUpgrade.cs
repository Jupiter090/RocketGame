using UnityEngine;

public class MoneyMultiplierUpgrade : Upgrade
{
    GameOverUI gameOverUI;

    void Awake()
    {
        gameOverUI = FindAnyObjectByType<GameOverUI>();
        if(gameOverUI == null)
        {
            Debug.LogAssertion("Couldn't find any GameOverUI!");
        }

    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        gameOverUI.moneyMultiplier = item.itemBlueprint.levelAffection[item.upgradeLevel];
    }
}