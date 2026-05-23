using System.Collections;
using TMPro;
using UnityEngine;

public class MessageUI : MonoBehaviour
{
    string message;
    float messageTime;
    bool showMessage;
    float messageAppearanceTime = 0f;
    [SerializeField] TMP_Text messageBox;

    Coroutine messageShowEffect;

    public void ShowMessage(string msg, float time, bool isMessageBoxHidden = false)
    {
        message = msg;
        messageTime = time;
        messageAppearanceTime = 0;

        if(messageShowEffect != null) StopCoroutine(messageShowEffect);
        messageShowEffect = StartCoroutine(ShowMessageOnScreen(isMessageBoxHidden));
    }
    
    IEnumerator ShowMessageOnScreen(bool isMessageBoxHidden)
    {
        if(isMessageBoxHidden) messageBox.gameObject.SetActive(true);
        while(messageAppearanceTime < messageTime)
        {
            messageBox.text = message;
            float a = Mathf.Lerp(0, 1, messageAppearanceTime/messageTime);
            messageBox.color = new Color(messageBox.color.r, messageBox.color.g, messageBox.color.b, a);

            messageAppearanceTime += Time.deltaTime;

            yield return null;
        }

        yield return new WaitForSeconds(0.1f);

        while(messageAppearanceTime > 0)
        {
            float a = Mathf.Lerp(0, 1, messageAppearanceTime/messageTime);
            messageBox.color = new Color(messageBox.color.r, messageBox.color.g, messageBox.color.b, a);

            messageAppearanceTime -= Time.deltaTime;

            yield return null;
        }

        //Once the message dissappears
        messageBox.color = new Color(messageBox.color.r, messageBox.color.g, messageBox.color.b, 0);
        messageBox.text = string.Empty;
        if(isMessageBoxHidden) messageBox.gameObject.SetActive(false);
    }
}