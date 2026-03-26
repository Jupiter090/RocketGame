using System;
using System.Linq;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using UnityEngine;

public class SkinApplier : MonoBehaviour
{
    [SerializeField] private GameObject[] skins;
    GameObject playerSkin;

    void Start()
    {
        playerSkin = GameObject.FindGameObjectWithTag("Player").transform.GetChild(0).gameObject;
        Transform player = playerSkin.transform.parent;

        GameObject p = Instantiate(Array.Find(skins, skin => skin.name == ScriptReferences.instance.equipedSkin));
        p.transform.SetPositionAndRotation(playerSkin.transform.position, playerSkin.transform.rotation);
        p.transform.SetParent(player);

        TouchControl.wooshParticles = p.GetComponentInChildren<ParticleSystem>();

        Destroy(playerSkin);
    }
}
