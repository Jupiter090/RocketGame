public class PointSpawnPowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        ScriptReferences.instance.pointSpawner.SpawnPoints(5);
        ScriptReferences.instance.uiManager.ShowMessage("Spawned 5 points", 2);
        ScriptReferences.instance.uiManager.FindClosestPoint(ScriptReferences.instance.pointSpawner.points);
    }
}