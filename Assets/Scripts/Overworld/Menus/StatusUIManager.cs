using TMPro;
using UnityEngine;

public class StatusUIManager : MonoBehaviour
{
    public TMP_Text hpText, strText, conText, intelText, resText, nameText, lvText;

    public void UpdateStatusMenu()
    {
        PlayerUnitData data = GameManager.instance.playerData;

        nameText.text = data.name;
        lvText.text = "LV " + data.level;

        hpText.text = data.hp + "/" + data.maxhp;
        strText.text = "STR - " + data.str;
        conText.text = "CON - " + data.con;
        intelText.text = "INT - " + data.intel;
        resText.text = "RES - " + data.res;
    }
}
