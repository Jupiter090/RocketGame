using System.Collections.Generic;
using UnityEngine;

public abstract class PowerUp : MonoBehaviour
{
    public int amount;
    public List<GameObject> points;

    public abstract void ApplyPowerUp();

    public void RemovePoint(GameObject point)
    {
        points.Remove(point);
    }
}