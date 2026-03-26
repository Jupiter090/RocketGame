using UnityEngine;
using UnityEngine.SceneManagement;

public class ScriptReferences : MonoBehaviour
{
    public static ScriptReferences instance;

    public TouchControl touchControl;
    public CameraController cameraController;
    public UIManager uiManager;
    public PointSpawner pointSpawner;
    public TimerSystem timerSystem;
    public EffectGiver effectGiver;
    public UpgradeApplier upgradeApplier;
    public ShopSystem shopSystem;
    public HealthManager healthManager;

    //Skins
    public string equipedSkin = "default";

    void Awake()
    {

        //Singleton
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Debug.Log("Created new Script References object");
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        ReassignVars();
    }
    public void ReassignVars()
    {
        if(SceneManager.GetActiveScene().buildIndex == 0) return;

        touchControl = FindFirstObjectByType<TouchControl>();
        cameraController = FindFirstObjectByType<CameraController>();
        uiManager = FindFirstObjectByType<UIManager>();
        pointSpawner = FindFirstObjectByType<PointSpawner>();
        timerSystem = FindAnyObjectByType<TimerSystem>();
        effectGiver = FindAnyObjectByType<EffectGiver>();
        upgradeApplier = FindAnyObjectByType<UpgradeApplier>();
        shopSystem = FindAnyObjectByType<ShopSystem>();
        healthManager = FindAnyObjectByType<HealthManager>();
        Debug.Log("Assigned scripts!");
    }
}
