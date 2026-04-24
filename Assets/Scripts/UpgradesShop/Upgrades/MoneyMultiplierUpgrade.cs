using UnityEngine;

public class MoneyMultiplierUpgrade : Upgrade
{
    GameOverUI gameOverUI;

    protected override void SetVariables()
    {
        if (isMainMenu) return;
        gameOverUI = FindAnyObjectByType<GameOverUI>();
        if(gameOverUI == null)
        {
            Debug.LogAssertion("Couldn't find any GameOverUI!");
        }

    }

    public override void ApplyUpgrade()
    {
        base.ApplyUpgrade();
        CurrencyManager.instance.SetMoneyMultiplier((int)item.itemBlueprint.levelAffection[item.upgradeLevel]);
    }
}