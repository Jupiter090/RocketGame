using UnityEngine;
using UnityEngine.InputSystem;

public class DebugMode : MonoBehaviour
{
    Keyboard keyboard;
    
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        keyboard = Keyboard.current;
    }

    void Update()
    {
        if(!Application.isEditor) Destroy(gameObject);

        if (keyboard.rKey.wasPressedThisFrame)
        {
            CurrencyManager.instance.UseMoney(CurrencyManager.instance.GetMoneyAmount());
            FindFirstObjectByType<MainMenuUI>().RefreshMoneyIndicators();
            Debug.Log("Reseted moneyAmount");
        }

        if (keyboard.pKey.wasPressedThisFrame)
        {
            SaveShop.ResetData();
        }

        if (keyboard.uKey.wasPressedThisFrame)
        {
            CurrencyManager.instance.AddMoney(100);
            FindFirstObjectByType<MainMenuUI>().RefreshMoneyIndicators();
        }
    }
}
