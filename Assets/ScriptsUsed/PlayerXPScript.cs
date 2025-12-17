using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerXPScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int level = 1;
    public int currentXP = 0;

    public int xpToNextLevel = 10;
    public int xpGrowth = 5;           

    public int maxHP = 100;
    public int currentHP = 100;
    public int hpIncreasePerLevel = 5;

    public string sceneToLoad;
    void Update()
    {
        if (currentHP <= 0)
        {
            SceneManager.LoadScene(sceneToLoad);
        }

    }
    public void AddXP(int amount)
    {
        currentXP += amount;
        CheckLevelUp();
    }

    void CheckLevelUp()
    {
        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;

        maxHP += hpIncreasePerLevel;
        currentHP = maxHP; // heal on level up

        xpToNextLevel += xpGrowth;

        Debug.Log("Level Up! Level: " + level + " Max HP: " + maxHP);
    }
}
