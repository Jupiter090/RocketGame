using System;
using UnityEngine;

public class PointingArrowUI : MonoBehaviour
{
    [SerializeField] GameObject arrow;
    [SerializeField] GameObject player;
    [SerializeField] ClosestPointLogic closestPointLogic;

    void Update()
    {
        RotateArrow();
    }

    void RotateArrow()
    {
        if(!arrow.activeInHierarchy) return;

        Vector2 dir = closestPointLogic.GetClosestPoint().transform.position - player.transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        arrow.transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void ActivateArrow()
    {
        arrow.SetActive(true);
    }

    public void DeactivateArrow()
    {
        arrow.SetActive(false);
    }
}