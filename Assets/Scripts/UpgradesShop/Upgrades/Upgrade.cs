using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(ShopItem))]
public abstract class Upgrade : MonoBehaviour
{
    protected ShopItem item;
    protected PowerUp power;
    protected bool isMainMenu;

    void Awake()
    {
        isMainMenu = SceneManager.GetActiveScene().buildIndex == 0;
        SetVariables();
    }

    public virtual void ApplyUpgrade()
    {
        item = GetComponent<ShopItem>();
    }

    protected abstract void SetVariables();
}