using UnityEngine;

public class ScriptReferences : MonoBehaviour
{
    public static ScriptReferences instance;

    public TouchControl touchControl;
    public CameraController cameraController;
    public UIManager uiManager;
    public PointSpawner pointSpawner;
    public TimerSystem timerSystem;
    public EffectGiver effectGiver;

    void Start()
    {

        //Singleton
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        ReassignVars();
    }
    public void ReassignVars()
    {
        touchControl = FindFirstObjectByType<TouchControl>();
        cameraController = FindFirstObjectByType<CameraController>();
        uiManager = FindFirstObjectByType<UIManager>();
        pointSpawner = FindFirstObjectByType<PointSpawner>();
        timerSystem = FindAnyObjectByType<TimerSystem>();
        effectGiver = FindAnyObjectByType<EffectGiver>();
    }
}
