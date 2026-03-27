using System;
using System.Collections.Generic;
using UnityEngine;

public class PointSpawner : MonoBehaviour
{

    
    //Point prefabs
    [SerializeField] private GameObject point;
    private GameObject player;
    
    public List<PowerUp> powerUps;

    //Just for organisation in unity hierarchy
    [SerializeField] private GameObject pointsEmpty;
    [SerializeField] private GameObject effectsEmpty;

    //List of every point
    public List<GameObject> points;

    public int pointsAmount;
    

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        points = new List<GameObject>();
    }

    #region  Spawning

    public void SpawnPoints(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject GO = Instantiate(point);

            float xPos = UnityEngine.Random.Range(player.transform.position.x - 100, player.transform.position.x + 100);
            float yPos = UnityEngine.Random.Range(player.transform.position.y - 100, player.transform.position.y + 100);
            GO.transform.position = new Vector3(xPos, yPos);
            points.Add(GO);
            GO.transform.SetParent(pointsEmpty.transform);
        }
    }

    /// <summary>
    /// Spawns effect points around players. These special points can give the player a variety of effects, power-ups or boosts.
    /// </summary>
    public void SpawnEffects(GameObject effect, int amount, float rangeX, float rangeY)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject GO = Instantiate(effect);

            //Spawns the effects random in some kind of range from the player
            float xPos = UnityEngine.Random.Range(player.transform.position.x - rangeX, player.transform.position.x + rangeX);
            float yPos = UnityEngine.Random.Range(player.transform.position.y - rangeY, player.transform.position.y + rangeY);
            GO.transform.position = new Vector3(xPos, yPos);
            GO.transform.SetParent(effectsEmpty.transform);

            //Adds the effect to its coresponding list
            PowerUp pu = effect.GetComponent<PowerUp>();
            pu.points.Add(GO);

            Debug.Log($"Spawned {GO.name} in x: {xPos}, and y: {yPos}", GO);
        }
    }

    /// <summary>
    /// Spawns everything need for the game to start
    /// </summary>
    public void SpawnEverything()
    {
        SpawnPoints(pointsAmount);
        powerUps.ForEach(powerUp => SpawnEffects(powerUp.gameObject, powerUp.amount, 150, 150));
    }

    #endregion

    //Removes point from list and if all points were used, it spawn new ones
    public void RemovePoint(GameObject point)
    {
        points.Remove(point);

        if (points.Count == 0)
        {
            SpawnEverything();
        }

        ScriptReferences.instance.uiManager.closestPoint = ScriptReferences.instance.uiManager.FindClosestPoint(points);
    }
    

    //Removes that point from the list of all points with that effect
    public void RemoveEffect(GameObject point, PowerUp powerUp)
    {
        PowerUp effect = powerUps.Find(PU => PU.GetType() == powerUp.GetType());
        effect.RemovePoint(point);
        if(effect.points.Count == 0) SpawnEffects(effect.gameObject, effect.amount, 150, 150);
    }
    

    public void FindAllPoints()
    {
        points = new List<GameObject>();
        GameObject[] p = GameObject.FindGameObjectsWithTag("Point");
        for (int i = 0; i < p.Length; i++)
        {
            points.Add(p[i]);
        }
    }
}
