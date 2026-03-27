public class ScoreMultiplierPowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        ScriptReferences.instance.effectGiver.ActivateScoreMultiplierPowerUp();
    }
}