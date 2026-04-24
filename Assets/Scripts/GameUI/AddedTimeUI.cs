using System.Collections;
using TMPro;
using UnityEngine;

public class AddedTimeUI : MonoBehaviour
{
    [SerializeField] TMP_Text addedTimeIndicator;
    float timeToShowForAddedTimeTxt = 0.0f;
    float timeAddedTimeTxtShownFor = 0.0f;

    Coroutine currentCoroutine;

    public void SetAddedTimeTextVis(float timeToShowFor, float addedTime)
    {
        timeToShowForAddedTimeTxt = timeToShowFor;
        timeAddedTimeTxtShownFor=0;
        addedTimeIndicator.text = $"+ {addedTime}s";

        if(currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(ShowAddedTimeText());
    }

    IEnumerator ShowAddedTimeText()
    {
        
        while(timeAddedTimeTxtShownFor < timeToShowForAddedTimeTxt)
        {
            float a = Mathf.Lerp(0, 1, timeAddedTimeTxtShownFor/timeToShowForAddedTimeTxt);
            addedTimeIndicator.color = new Color(addedTimeIndicator.color.r, addedTimeIndicator.color.g, addedTimeIndicator.color.b, a);
            timeAddedTimeTxtShownFor += Time.deltaTime;

            yield return null;
        }

        yield return new WaitForSeconds(0.1f);

        while(timeAddedTimeTxtShownFor > 0)
        {
            float a = Mathf.Lerp(0, 1, timeAddedTimeTxtShownFor/timeToShowForAddedTimeTxt);
            addedTimeIndicator.color = new Color(addedTimeIndicator.color.r, addedTimeIndicator.color.g, addedTimeIndicator.color.b, a);
            timeAddedTimeTxtShownFor -= Time.deltaTime;

            yield return null;
        }

        //After the transition is completed
        addedTimeIndicator.color = new Color(addedTimeIndicator.color.r, addedTimeIndicator.color.g, addedTimeIndicator.color.b, 0);
    }
}