using UnityEngine;

public class PointSpawnPowerUp : PowerUp
{
    MessageUI messageUI;
    const float SHOW_MESSAGE_FOR = 2f;
    ClosestPointLogic closestPointLogic;
    PointsSpawner pointsSpawner;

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
        pointsSpawner = FindAnyObjectByType<PointsSpawner>();
        if(pointsSpawner == null)
        {
            Debug.LogAssertion("Couldn't find any PointsSpawner!");
        }
    }

    public override void ApplyPowerUp()
    {
        pointsSpawner.SpawnPoints(5);
        messageUI.ShowMessage("Spawned 5 points", SHOW_MESSAGE_FOR);
        closestPointLogic.FindClosestPoint(pointsSpawner.GetPoints());
    }
}