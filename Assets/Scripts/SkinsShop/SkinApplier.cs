using System.Collections.Generic;
using UnityEngine;

public class SkinApplier : MonoBehaviour
{
    List<SkinItem> skins;
    [SerializeField] TouchControl touchControl;
    GameObject playerSkin;

    void Start()
    {
        playerSkin = GameObject.FindGameObjectWithTag("Player").transform.GetChild(0).gameObject;
        Transform player = playerSkin.transform.parent;
        skins = FindFirstObjectByType<SkinShop>().skins;

        SkinItem equippedSkin = EquippedSkinInfo.instance.GetEquippedSkin();

        if(equippedSkin == null)
        {
            Debug.LogError("The equipped skin variable wasn't assigned!");
            Application.Quit();
            return;
        }
        GameObject p = Instantiate(equippedSkin.skinObject);
        p.transform.SetPositionAndRotation(playerSkin.transform.position, playerSkin.transform.rotation);
        p.transform.SetParent(player);

        touchControl.Initialize(p.GetComponentInChildren<ParticleSystem>());

        Destroy(playerSkin);
    }
}
