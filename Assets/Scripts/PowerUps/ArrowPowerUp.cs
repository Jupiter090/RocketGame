public class ArrowPowerUp : PowerUp
{
    public override void ApplyPowerUp()
    {
        ScriptReferences.instance.effectGiver.ActivateArrowPowerUp();
    }
}