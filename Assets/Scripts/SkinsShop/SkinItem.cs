using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class SkinItem
{
    [Header("Item info")]
    public string skinName;
    public GameObject skinObject;
    public float skinPrice;
    public bool isBought = false;
    public bool isEquiped = false;

    [Header("UI")]
    public Button buyButton;
    public Button equipButton;
    public TMP_Text priceTxt;
}
