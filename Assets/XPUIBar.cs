using UnityEngine;
using UnityEngine.UI;
public class XPUIBar : MonoBehaviour
{
    public PlayerXPScript playerXP;
    public Image fillImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float fillAmount = (float)playerXP.currentXP / playerXP.xpToNextLevel;
        fillImage.fillAmount = fillAmount;
    }
}
