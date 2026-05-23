using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementToastUI : MonoBehaviour
{
    [SerializeField] GameObject toastPanel;
    RectTransform toastPanelRectTransform;
    [SerializeField] TMP_Text toastName;
    [SerializeField] TMP_Text toastReward;

    Queue<Achievement> achievementsUnlocked;
    Coroutine showCoroutine;
    
    const float SPEED_OF_TOAST_PANEL_SHOWING = 3f;
    const float TIME_TOAST_PANEL_IS_FULLY_SHOWN = 0.5f;

    void Awake()
    {
        achievementsUnlocked = new Queue<Achievement>();
        toastPanelRectTransform = toastPanel.GetComponent<RectTransform>();
    }

    public void AddAchievementToShow(Achievement achievement)
    {
        achievementsUnlocked.Enqueue(achievement);

        if (achievementsUnlocked.Count == 1) showCoroutine = StartCoroutine(ShowAchievementsInToastPanel());
    }

    IEnumerator ShowAchievementsInToastPanel()
    {
        while (achievementsUnlocked.Count > 0)
        {
            Achievement achievement = achievementsUnlocked.Dequeue();
            toastName.text = achievement.GetName();
            toastReward.text = $"Reward: +{achievement.GetReward()}<sprite=0>";
            AudioManager.instance.PlaySound("achievementGained");

            float size = 0;
            
            while (toastPanelRectTransform.localScale.x < 1)
            {
                size = Mathf.MoveTowards(size, 1, Time.deltaTime * SPEED_OF_TOAST_PANEL_SHOWING);
                toastPanelRectTransform.localScale = new Vector3(size, size, 1);
                
                yield return null;
            }
            yield return new WaitForSeconds(TIME_TOAST_PANEL_IS_FULLY_SHOWN);
            while (toastPanelRectTransform.localScale.x > 0)
            {
                size = Mathf.MoveTowards(size, 0, Time.deltaTime * SPEED_OF_TOAST_PANEL_SHOWING);
                toastPanelRectTransform.localScale = new Vector3(size, size, 1);
                
                yield return null;
            }
        }
    }
}
