using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public UpgradeSave saveData;
    public float baseAttack;
    public float finalAttack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ApplyUpgrades()
    {
        finalAttack = baseAttack + saveData.attack;
    }
}
