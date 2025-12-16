using UnityEngine;

[CreateAssetMenu(fileName = "TotalScoreData", menuName = "Game Data/Total Score")]
public class TotalScoreData : ScriptableObject
{
    public int totalScore;

    public void AddToTotal(int amount)
    {
        totalScore += amount;
    }
}
