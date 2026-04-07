using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ClosestPointLogic : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] PointsSpawner pointSpawner;

    GameObject closestPoint;

    [Header("UI")]
    [SerializeField] TMP_Text distanceToClosestPointTxt;

    void Update()
    {
        if(closestPoint == null) return;
        distanceToClosestPointTxt.text = Mathf.Round(RecalculateDistanceToPoint(closestPoint)).ToString();
    }

    public void FindClosestPoint(List<GameObject> points)
    {
        float smallestDistance = (points[0].transform.position - player.transform.position).sqrMagnitude;
        GameObject closestPoint = points[0];
        foreach (GameObject point in points)
        {
            if(!point.activeInHierarchy) continue;
            float distance = (point.transform.position - player.transform.position).sqrMagnitude;
            if(distance > smallestDistance) continue;

            smallestDistance = distance;
            closestPoint = point;
        }
        this.closestPoint = closestPoint;
    }

    float RecalculateDistanceToPoint(GameObject point)
    {
        return (closestPoint.transform.position - player.transform.position).magnitude;   
    }

    public GameObject GetClosestPoint()
    {
        return closestPoint;
    }
}