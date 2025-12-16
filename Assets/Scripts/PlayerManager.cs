using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public int playerHP;
    public int playerMaxHP = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHP = playerMaxHP;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerHP == 0)
        {
            LossState();
        }
    }

    private void LossState()
    { 
    
    }
    
}
