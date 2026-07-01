using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SkillEquipUIManager : MonoBehaviour
{
    public static SkillEquipUIManager instance;

    public GameObject panel;
    public Transform content;
    public GameObject skillButtonPrefab;

    Button currentButton;
    SkillData currentSkill;

    public Button equipButton;

    public TMP_Text equipLimitText;
    public TMP_Text descriptionText;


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

    public void ShowSkillButtons()
    {
        ClearSkillButtonList();

        if (currentSkill == null && GameManager.instance.playerData.knownSkills.Count > 0)
        {
            descriptionText.text = GameManager.instance.playerData.knownSkills[0].description;
            currentSkill = GameManager.instance.playerData.knownSkills[0];

            // basically the same as (!isEquipped && !canEquip) || (isEquipped && equippedSkills.Count <= 1)
            // TODO: make IsEquipped and CanEquip bool functions that return this no matter what so that there's less clutter
            equipButton.interactable = !(
            (!GameManager.instance.playerData.equippedSkills.Contains(currentSkill) && 
            GameManager.instance.playerData.equippedSkills.Count >= GameManager.instance.playerData.maxEquippableSkills) ||
            (GameManager.instance.playerData.equippedSkills.Contains(currentSkill) && 
            GameManager.instance.playerData.equippedSkills.Count <= 1)
            );
        }

        if (GameManager.instance.playerData.equippedSkills.Contains(currentSkill))
        {
            equipButton.GetComponentInChildren<TMP_Text>().text = "UNEQUIP";
        }
        else
        {
            equipButton.GetComponentInChildren<TMP_Text>().text = "EQUIP";
        }

        foreach (var skill in GameManager.instance.playerData.knownSkills)
        {
            List<SkillData> equippedSkills = GameManager.instance.playerData.equippedSkills;
            bool isEquipped = equippedSkills.Contains(skill);
            bool canEquip = equippedSkills.Count < GameManager.instance.playerData.maxEquippableSkills;

            GameObject obj = Instantiate(skillButtonPrefab, content);

            SkillButtonUI SkillUI = obj.GetComponent<SkillButtonUI>();
            SkillUI.InitializeOverworld(skill, isEquipped);

            if ((!isEquipped && !canEquip) || (isEquipped && equippedSkills.Count <= 1))
            {
                SkillUI.button.interactable = false;
            }

            SkillUI.button.onClick.AddListener(() =>
            {
                if (currentButton == SkillUI.button)
                {
                    ToggleSkill(equippedSkills, skill, isEquipped, canEquip);
                }
                else
                {
                    currentButton = SkillUI.button;
                    currentSkill = skill;

                    descriptionText.text = skill.description;

                    equipButton.interactable = !((!isEquipped && !canEquip) || (isEquipped && equippedSkills.Count <= 1));

                    if (equippedSkills.Contains(currentSkill))
                    {
                        equipButton.GetComponentInChildren<TMP_Text>().text = "UNEQUIP";
                    }
                    else
                    {
                        equipButton.GetComponentInChildren<TMP_Text>().text = "EQUIP";
                    }
                }
            });
        }
    }

    public void ToggleSkill(List<SkillData> equippedSkills, SkillData skill, bool isEquipped, bool canEquip)
    {
        if (isEquipped)
        {
            equippedSkills.Remove(skill);
        }
        else 
        {
            if (canEquip) 
            {
                equippedSkills.Add(skill);
            }
        }

        equipLimitText.text = equippedSkills.Count + "/" + GameManager.instance.playerData.maxEquippableSkills;

        currentButton = null;

        ShowSkillButtons();
    }

    public void OnClickEquipSkill()
    {
        List<SkillData> equippedSkills = GameManager.instance.playerData.equippedSkills;
        bool isEquipped = equippedSkills.Contains(currentSkill);
        bool canEquip = equippedSkills.Count < GameManager.instance.playerData.maxEquippableSkills;

        if ((!isEquipped && !canEquip) || (isEquipped && equippedSkills.Count <= 1))
        {
            return;
        }

        ToggleSkill(equippedSkills, currentSkill, isEquipped, canEquip);
        if (equippedSkills.Contains(currentSkill))
        {
            equipButton.GetComponentInChildren<TMP_Text>().text = "UNEQUIP";
        }
        else
        {
            equipButton.GetComponentInChildren<TMP_Text>().text = "EQUIP";
        }
    }

    public void ClearSkillButtonList()  // clear out the buttons
    {
        foreach (Transform child in content)  
        {
            Destroy(child.gameObject);
        } 
    }
}