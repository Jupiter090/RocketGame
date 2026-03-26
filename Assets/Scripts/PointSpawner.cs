using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PointSpawner : MonoBehaviour
{

    
    //Point/effects prefabs
    [SerializeField] private GameObject point;
    /*
    [SerializeField] private GameObject speedEffect;
    [SerializeField] private GameObject timePowerUp;
    [SerializeField] private GameObject scoreMultiplier;
    [SerializeField] private GameObject pointSpawnPowerUp;
    [SerializeField] private GameObject moneyPowerUp;
    [SerializeField] private GameObject arrowUpgrade;
    [SerializeField] private GameObject regenPowerUp;
    */
    private GameObject player;
    
    [SerializeField]
    private List<PowerUp> powerUps;

    //Just for organisation in unity hierarchy
    [SerializeField] private GameObject pointsEmpty;
    [SerializeField] private GameObject effectsEmpty;

    //List of every point/effect
    public List<GameObject> points;
    private List<GameObject> speedEffects;
    private List<GameObject> timePowerUps;
    private List<GameObject> scoreMultipliers;
    private List<GameObject> pointSpawnPowerUps;
    private List<GameObject> moneyPowerUps;
    private List<GameObject> arrowUpgrades;
    public List<GameObject> regenPowerUps;

    /*
    //Upgrades
    public int moneyPowerUpAmount;
    public int speedPowerUpAmount;
    public int scoreMultiplierPowerUpAmount;
    public int pointSpawnerPowerUpAmount;
    public int timePowerUpAmount;
    public int regenPowerUpAmount;
    */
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

            float xPos = Random.Range(player.transform.position.x - 100, player.transform.position.x + 100);
            float yPos = Random.Range(player.transform.position.y - 100, player.transform.position.y + 100);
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
            float xPos = Random.Range(player.transform.position.x - rangeX, player.transform.position.x + rangeX);
            float yPos = Random.Range(player.transform.position.y - rangeY, player.transform.position.y + rangeY);
            GO.transform.position = new Vector3(xPos, yPos);
            GO.transform.SetParent(effectsEmpty.transform);

            //Adds the effect to its coresponding list
            switch (effect.transform.gameObject.name)
            {
                case "SpeedEffect":
                    speedEffects.Add(GO);
                    break;
                case "TimePowerUp":
                    timePowerUps.Add(GO);
                    break;
                case "ScoreMultiplier":
                    scoreMultipliers.Add(GO);
                    break;
                case "PointSpawnPowerUp":
                    pointSpawnPowerUps.Add(GO);
                    break;
                case "MoneyPowerUp":
                    moneyPowerUps.Add(GO);
                    break;
                case "ArrowUpgrade":
                    arrowUpgrades.Add(GO);
                    break;
                case "RegenPowerUp":
                    regenPowerUps.Add(GO);
                    break;
                default:
                    break;
            }

            Debug.Log($"Spawned {GO.name} in x: {xPos}, and y: {yPos}", GO);
        }
    }

    /// <summary>
    /// Spawns everything need for the game to start
    /// </summary>
    public void SpawnEverything()
    {
        SpawnPoints(pointsAmount);
        /*
        SpawnEffects(speedEffect, speedPowerUpAmount, 150, 150);
        SpawnEffects(timePowerUp, timePowerUpAmount, 150, 150);
        SpawnEffects(scoreMultiplier, scoreMultiplierPowerUpAmount, 150, 150);
        SpawnEffects(pointSpawnPowerUp, pointSpawnerPowerUpAmount, 150, 150);
        SpawnEffects(moneyPowerUp, moneyPowerUpAmount, 150, 150);
        SpawnEffects(regenPowerUp, regenPowerUpAmount, 150, 150);
        if(ScriptReferences.instance.effectGiver.timeArrowUpgradeBought != 0) SpawnEffects(arrowUpgrade, 5, 125, 125);
        */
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
    /*

    //Removes that point from the list of all points with that effect
    public void RemoveEffect(GameObject point, string effect)
    {
        switch (effect)
        {
            case "SpeedEffect":
                speedEffects.Remove(point);
                if (speedEffects.Count == 0) SpawnEffects(speedEffect, 5, 150, 150);
                break;
            case "TimePowerUp":
                timePowerUps.Remove(point);
                if (timePowerUps.Count == 0) SpawnEffects(timePowerUp, 5, 150, 150);
                break;
            case "ScoreMultiplier":
                scoreMultipliers.Remove(point);
                if (scoreMultipliers.Count == 0) SpawnEffects(scoreMultiplier, 5, 150, 15);
                break;
            case "PointSpawnPowerUp":
                pointSpawnPowerUps.Remove(point);
                if (pointSpawnPowerUps.Count == 0) SpawnEffects(pointSpawnPowerUp, 5, 150, 150);
                break;
            case "MoneyPowerUp":
                moneyPowerUps.Remove(point);
                if (moneyPowerUps.Count == 0) SpawnEffects(moneyPowerUp, moneyPowerUpAmount, 150, 150);
                break;
            case "ArrowUpgrade":
                arrowUpgrades.Remove(point);
                if (arrowUpgrades.Count == 0) SpawnEffects(arrowUpgrade, 5, 125, 125);
                break;
            default:
                break;
        }
    }
    */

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
