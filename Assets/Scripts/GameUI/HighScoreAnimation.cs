using System;
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(RectTransform)), RequireComponent(typeof(TMP_Text))]
public class HighScoreAnimation : MonoBehaviour
{

    RectTransform rectTransform;
    TMP_Text txt;

    const float SPEED_OF_FADE_IN_ANIMATION = 100;
    const float SPEED_OF_LOOP_ANIMATION = 0.25f;
    const int DIFFERENCE_TO_ORIGINAL_Y_POS = 50;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        txt = GetComponent<TMP_Text>();

        StartCoroutine(FadeInAnimation());
    }

    IEnumerator FadeInAnimation()
    {
        Color originalColor = txt.color;
        txt.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0);
        float originalYPos = rectTransform.anchoredPosition.y;
        rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, originalYPos - DIFFERENCE_TO_ORIGINAL_Y_POS);

        while (rectTransform.anchoredPosition.y < originalYPos)
        {
            float yPos = Mathf.MoveTowards(rectTransform.anchoredPosition.y, originalYPos, SPEED_OF_FADE_IN_ANIMATION * Time.deltaTime);
            float alpha = Mathf.Lerp(0, 1, 1 - (originalYPos - yPos) / DIFFERENCE_TO_ORIGINAL_Y_POS);

            rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, yPos);
            txt.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null;
        }

        StartCoroutine(LoopAnimation());

    }

    IEnumerator LoopAnimation()
    {
        while (gameObject.activeInHierarchy)
        {
            float size = 1f;
            while (rectTransform.localScale.x < 1.1f)
            {
                size = Mathf.MoveTowards(size, 1.1f, SPEED_OF_LOOP_ANIMATION * Time.deltaTime);
                rectTransform.localScale = new Vector3(size, size, 1f);

                yield return null;
            }
            while (rectTransform.localScale.x > 1f)
            {
                size = Mathf.MoveTowards(size, 1f, SPEED_OF_LOOP_ANIMATION * Time.deltaTime);
                rectTransform.localScale = new Vector3(size, size, 1f);

                yield return null;
            }
        }
    }


}