using UnityEngine;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI spText;

    private BasePlayerBattleUnit player;  // the battleunit assigned to the HUD
    
    public GameObject actionButtons;
    public GameObject hpSpDisplay;


    public void Initialize(BasePlayerBattleUnit unit)
    {
        player = unit;

        UpdateHP();
        UpdateSP();

        // when player's hp changes on the BaseBattleUnit, the OnHPChanged event will include UpdateHP
        player.OnHPChanged += UpdateHP;
        player.OnSPChanged += UpdateSP;  // ditto for sp
    }

    void UpdateHP()
    {
        hpText.text = player.hp.ToString();
    }

    void UpdateSP()
    {
        spText.text = player.sp.ToString();
    }

    void OnDestroy()
    {
        if (player != null) 
        {
            player.OnHPChanged -= UpdateHP; 
        }
    }
}
