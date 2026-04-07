using TMPro;
using UnityEngine;

public class ScoreLogic : MonoBehaviour
{
    [SerializeField] TMP_Text scoreTxt;
    int score = 0;
    int scoreMultiplier = 1;

    void Start()
    {
        scoreTxt.text = $"Score: {score}";
    }

    public void AddScore(int amount)
    {
        score += amount * scoreMultiplier;
        scoreTxt.text = $"Score: {score}";
    }

    public int GetScore()
    {
        return score;
    }

    public void SetScoreMultiplier(int multiplier)
    {
        scoreMultiplier = multiplier;
    }
}