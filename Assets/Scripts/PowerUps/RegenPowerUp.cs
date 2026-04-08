using UnityEngine;

public class RegenPowerUp : PowerUp
{
    public int healthToRegenerate = 0;

    HealthManager healthManager;

    void Awake()
    {
        healthManager = FindAnyObjectByType<HealthManager>();
        if(healthManager == null)
        {
            Debug.LogAssertion("There wasn't any HealthManager found!");
        }       
    }

    public override void ApplyPowerUp()
    {
       healthManager.AddHealth(healthToRegenerate);
    }
}