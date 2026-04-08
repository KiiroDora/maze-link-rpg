using UnityEngine;
using TMPro;

public class EnemyHUD : MonoBehaviour
{
    public TextMeshProUGUI hpText;

    private BaseBattleUnit enemy;  // the battleunit assigned to the HUD
    private Transform worldAnchor;  // the enemy gameObject transform

    public void Initialize(BaseBattleUnit unit, Transform anchor)
    {
        enemy = unit;
        worldAnchor = anchor;

        UpdateHP();

        // when enemy hp changes on the BaseBattleUnit, the OnHPChanged event will include UpdateHP
        enemy.OnHPChanged += UpdateHP;
    }

    void Update()
    {
        if (worldAnchor == null) 
        {
            return;  // failsafe
        }

        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldAnchor.position);  // taking the position of the enemy canvas wise
        transform.position = screenPos + new Vector3(0, 60f, 0);  // set the position of the HUD with offset added
    }

    void UpdateHP()
    {
        hpText.text = enemy.hp + " / " + enemy.maxhp;
    }

    void OnDestroy()  // calls when the hud is destroyed, removes subscribed events to prevent memory leak
    {
        if (enemy != null) 
        {
            enemy.OnHPChanged -= UpdateHP;
        }
    }
}
