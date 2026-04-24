using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    float moneyAmount = 0f;
    int moneyMultiplier = 1;

    public static CurrencyManager instance;

    void Awake()
    {
        //Singleton
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        //Loads the amount of money previously owned by player
        moneyAmount = PlayerPrefs.GetFloat("moneyAmount");
    }

    public void AddMoney(float amount)
    {
        moneyAmount += Mathf.Round(amount * moneyMultiplier);
        PlayerPrefs.SetFloat("moneyAmount", moneyAmount);
    }
    public float GetMoneyAmount()
    {
        return moneyAmount;
    }

    public void UseMoney(float amount)
    {
        moneyAmount -= amount;
        PlayerPrefs.SetFloat("moneyAmount", moneyAmount);
    }

    public void SetMoneyMultiplier(int amount)
    {
        moneyMultiplier = amount;
    }

    public float GetAmountOfMoneyGainedInSession(float amount)
    {
        return Mathf.Round(amount * moneyMultiplier);
    }
}
