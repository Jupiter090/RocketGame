using System.Collections.Generic;
using UnityEngine;

public abstract class PowerUp : MonoBehaviour
{
    [HideInInspector] public int amount;
    [HideInInspector] public List<GameObject> points;

    public abstract void ApplyPowerUp();

    public void RemovePoint(GameObject point)
    {
        points.Remove(point);
    }
}