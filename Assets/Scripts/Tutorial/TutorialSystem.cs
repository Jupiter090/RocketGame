using System.Collections;
using UnityEngine;

public class TutorialSystem : MonoBehaviour
{

    [SerializeField] TutorialUI tutorialUI;
    [SerializeField] TouchControl touchControl;
    [SerializeField] PointsSpawner pointsSpawner;
    [SerializeField] GameObject player;
    [SerializeField] PowerUpsSpawner powerUpsSpawner;
    [SerializeField] EnemySpawner enemySpawner;
    [SerializeField] TimerSystem timerSystem;
     
    //UI
    [SerializeField] GameObject timer;
    [SerializeField] GameObject distanceIndicator;
    [SerializeField] GameObject scoreCounter;
    [SerializeField] GameObject shootBtn;
    
    [SerializeField] GameObject tutorialPowerUp;
    [SerializeField] EnemyLogic tutorialEnemy;
    
    void Start()
    {
        touchControl.enabled = false;
        StartCoroutine(ShowBasicControls());
    }

    IEnumerator ShowBasicControls()
    {
        //Introduction
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //Movement
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //Time
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //Score system
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        
        //Enables the player to move so it can collect the point
        tutorialUI.ShowInstructionPanel();
        EnableMoving();
        
        //Spawns in a point which the player will collect
        GameObject point = pointsSpawner.SpawnPoint(new Vector2(player.transform.position.x + 10, player.transform.position.y));
        //Spawns in another point so when the first one is collected the function for the points to respawn isn't called
        pointsSpawner.SpawnPoint(new Vector2(5000, 0));
        
        //Waits until player collects the point
        yield return new WaitUntil(() => !point.activeInHierarchy);
        DisableMoving();
        timerSystem.PauseTimer();
        
        
        //Score system 2
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //Power ups
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //Lets the player collect a power up
        tutorialUI.ShowInstructionPanel();
        GameObject powerUp = powerUpsSpawner.SpawnPowerUpAtPosition(tutorialPowerUp, new Vector2(player.transform.position.x + 5, player.transform.position.y));
        EnableMoving();
        timerSystem.UnpauseTimer();
        yield return new WaitUntil(() => !powerUp.activeInHierarchy);
        yield return new WaitForSeconds(3f);
        DisableMoving();
        timerSystem.PauseTimer();

        //Power ups 2
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //Health & Shooting
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //Enemies
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        tutorialUI.ShowInstructionPanel();
        EnableMoving();
        EnableShooting();
        timerSystem.UnpauseTimer();
        GameObject enemy = enemySpawner.SpawnEnemy(new Vector2(player.transform.position.x + 100f, player.transform.position.y), tutorialEnemy);
        enemy.transform.position = new Vector2(player.transform.position.x + 5f, player.transform.position.y);
        yield return new WaitUntil(() => enemy == null);
        DisableMoving();
        DisableShooting();
        timerSystem.PauseTimer();
        
        //Enemies 2
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //Upgrades
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //Skins
        yield return StartCoroutine(ShowInstructionOnScreen());
        
        //End of tutorial
        PlayerPrefs.SetInt("tutorialShown", 1);
        yield return StartCoroutine(ShowInstructionOnScreen());
    }

    void EnableMoving()
    {
        touchControl.enabled = true;
        touchControl.Initialize(player.transform.GetChild(0).GetComponentInChildren<ParticleSystem>());
        
        timer.SetActive(true);
        scoreCounter.SetActive(true);
        distanceIndicator.SetActive(true);
    }
    
    void DisableMoving()
    {
        touchControl.StopMovement();
        touchControl.enabled = false;
        
        timer.SetActive(false);
        scoreCounter.SetActive(false);
        distanceIndicator.SetActive(false);
    }

    void EnableShooting()
    {
       shootBtn.SetActive(true); 
    }

    void DisableShooting()
    {
        shootBtn.SetActive(false );
    }

    IEnumerator ShowInstructionOnScreen()
    {
        tutorialUI.ShowInstructionPanel();
        yield return new WaitUntil(() => tutorialUI.IsButtonClicked());
        tutorialUI.SetButtonClicked(false);
    }
    
}
