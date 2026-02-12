using UnityEngine;

public class HUD_Manager : MonoBehaviour
{
    public static HUD_Manager instance;


    void Awake()
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void InitializePlayerHUD()  // setup player HP/SP displays
    {
        // TODO: Fill out all HUD methods
    }

    void InitializeEnemyHUD()  // setup enemy HP displays
    {
        
    }

    void UpdatePlayerHP_Display()
    {
        
    }

    void UpdatePlayerSP_Display()
    {
        
    }

    void UpdateEnemeyHP_Display()
    {
        
    }

    void ChangeBattleText()  // change the battle text to the string given
    {
       
    }

}
