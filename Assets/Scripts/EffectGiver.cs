using UnityEngine;
using UnityEngine.UI;

public class EffectGiver : MonoBehaviour
{

    #region Speed Effect
    private bool isSpeedEffActive = false;
    private float speedEffTime = 0.0f;
    [SerializeField] private GameObject speedEffPanel;
    [SerializeField] private Image speedEffProgressBar;
    //Time that has passed since the timer has started
    private float t = 0f;

    public void GivePlayerSpeedEffect(float time)
    {
        if (isSpeedEffActive)
        {
            t = 0;
            return;
        }

        //Activates speed effect
        isSpeedEffActive = true;
        speedEffTime = time;
        ScriptReferences.instance.touchControl.speed *= 2;

        //UI
        speedEffPanel.SetActive(true);
        speedEffProgressBar.fillAmount = 1;
    }

    //Runs until the time of the speed effect is up
    private void RunSpeedEffect()
    {
        if (!isSpeedEffActive) return;
        if (t <= speedEffTime)
        {
            t += Time.deltaTime;
            //UI
            speedEffProgressBar.fillAmount = 1 - t / speedEffTime;
        }
        else
        {
            t = 0;
            ScriptReferences.instance.touchControl.speed /= 2;
            isSpeedEffActive = false;
            //UI
            speedEffPanel.SetActive(false);
        }
    }

    #endregion

    #region Time Power Up

    public void TimePowerUp()
    {
        ScriptReferences.instance.timerSystem.AddTime(5f);
        ScriptReferences.instance.uiManager.SetPlusSecondsTextVis(0.5f, 5f);
    }

    #endregion

    void Update()
    {
        RunSpeedEffect();
    }
}
