using System;
using UnityEngine;

public class DebugMode : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if(!Application.isEditor) Destroy(gameObject);

        if (Input.GetKeyDown(KeyCode.R))
        {
            CurrencyManager.instance.UseMoney(CurrencyManager.instance.GetMoneyAmount());
            FindFirstObjectByType<MainMenuUI>().RefreshMoneyIndicators();
            Debug.Log("Reseted moneyAmount");
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            SaveShop.ResetData();
        }

        if (Input.GetKeyDown(KeyCode.U))
        {
            CurrencyManager.instance.AddMoney(100);
            FindFirstObjectByType<MainMenuUI>().RefreshMoneyIndicators();
        }
    }
}
