using UnityEngine;
using UnityEngine.UI;

public class HPUIBar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerXPScript playerHP;
    public Image fillImage;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float fillAmount = (float)playerHP.currentHP / playerHP.maxHP;
        fillImage.fillAmount = fillAmount;
    }
}
