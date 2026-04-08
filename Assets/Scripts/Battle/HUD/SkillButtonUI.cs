using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillButtonUI : MonoBehaviour
{
    public TMP_Text skillNameText;
    public TMP_Text spCostText;
    public Button button;

    public void Initialize(SkillData skill)
    {
        skillNameText.text = skill.skillName;
        spCostText.text = skill.spCost + " SP";

        if (BattleManager.instance.playerUnit.sp < skill.spCost)
        {
            spCostText.color = Color.red;
            button.interactable = false;
        }
    }

    public void InitializeLinked(SkillData skill)
    {
        skillNameText.text = skill.skillName;
        spCostText.text = skill.spCost + " SP";
    }
}