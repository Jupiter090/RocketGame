using UnityEngine;

public class PointSpawnPowerUp : PowerUp
{
    MessageUI messageUI;
    const float SHOW_MESSAGE_FOR = 2f;
    ClosestPointLogic closestPointLogic;

    void Awake()
    {
        messageUI = FindAnyObjectByType<MessageUI>();
        if(messageUI == null)
        {
            Debug.LogAssertion("Couldn't find any MessageUI!");
        }
        closestPointLogic = FindAnyObjectByType<ClosestPointLogic>();
        if(closestPointLogic == null)
        {
            Debug.LogAssertion("Couldn't find any ClosestPointLogic!");
        }
    }

    public override void ApplyPowerUp()
    {
        ScriptReferences.instance.pointSpawner.SpawnPoints(5);
        messageUI.ShowMessage("Spawned 5 points", SHOW_MESSAGE_FOR);
        closestPointLogic.FindClosestPoint(ScriptReferences.instance.pointSpawner.GetPoints());
    }
}