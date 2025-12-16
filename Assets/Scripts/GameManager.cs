using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Singleton reference
    public int runScore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        // Make sure only one GameManager exists
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddRunScore(int amount)
    {
        runScore += amount;
        Debug.Log("Run Score: " + runScore);
    }
}
