using System.Collections;
using TMPro;
using UnityEngine;

public class MessageUI : MonoBehaviour
{
    private string message;
    private float messageTime;
    private bool showMessage;
    private float messageAppearanceTime = 0f;
    [SerializeField] private TMP_Text messageBox;

    public void ShowMessage(string msg, float time)
    {
        message = msg;
        messageTime = time;
        messageAppearanceTime = 0;

        StartCoroutine(ShowMessageOnScreen());
    }

    IEnumerator ShowMessageOnScreen()
    {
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
    }
}