using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private GameObject player;
    [Header("Overlays")]
    [SerializeField] List<GameObject> overlayPanels;
    
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        //This part is for when the scene is reloaded - IT'S REALLY IMPORTANT THE GAME DOESN'T WORK ON RELOAD WITHOUT THIS PART OF CODE
        ScriptReferences.instance.ReassignVars();
        ScriptReferences.instance.shopSystem.LoadArrays();
        ScriptReferences.instance.upgradeApplier.ApplyUpgrades();
        ScriptReferences.instance.pointSpawner.FindAllPoints();
        }

}