using TMPro;
using UnityEngine;

[System.Serializable]
public class GameOverStat
{
    public GameObject statGo;
    public TMP_Text statText;
    public RectTransform statTransform;

    public GameOverUI.StatType statType;
    [Tooltip("Place [STAT] where you want the statistic to be displayed at.")]
    public string statDisplayText;

    public GameObject highScoreGo;
}