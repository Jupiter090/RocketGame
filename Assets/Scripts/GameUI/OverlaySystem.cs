using System.Collections.Generic;
using UnityEngine;

public class OverlaySystem : MonoBehaviour
{
    [SerializeField] List<GameObject> overlayPanels;

    public void SetOverlayActive(GameObject overlay)
    {
        if (!overlayPanels.Contains(overlay))
        {
            Debug.LogAssertion("This overlay isn't included in the overlay list!", overlay);
            return;
        }

        for (int i = 0; i < overlayPanels.Count; i++)
        {
            overlayPanels[i].SetActive(false);
        }

        overlay.SetActive(true);
    }
}