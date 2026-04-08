using UnityEngine;

public class EquippedSkinInfo : MonoBehaviour
{
    SkinItem equippedSkin;

    public static EquippedSkinInfo instance;

    void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);

        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

    }

    public void SetEquippedSkin(SkinItem skin)
    {
        equippedSkin = skin;
    }

    public SkinItem GetEquippedSkin()
    {
        return equippedSkin;
    }
}