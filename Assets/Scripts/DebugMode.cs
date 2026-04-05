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
        if (Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log("1");
            ScriptReferences.instance.cameraController.ShakeCameraEffect(0.25f, 0.5f);
        }
    }
}
