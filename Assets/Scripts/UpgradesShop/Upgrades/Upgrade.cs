using UnityEngine;

[RequireComponent(typeof(ShopItem))]
public abstract class Upgrade : MonoBehaviour
{
    protected ShopItem item;
    protected PowerUp power;

    public virtual void ApplyUpgrade()
    {
        item = GetComponent<ShopItem>();
    }
}