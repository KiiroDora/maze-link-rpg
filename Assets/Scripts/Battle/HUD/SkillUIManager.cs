using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SkillUIManager : MonoBehaviour
{
    public static SkillUIManager instance;

    public GameObject panel;
    public Transform content;
    public GameObject skillButtonPrefab;
    public Transform linkedSkillContent;

    public Button skillMenuButton;
    public Button executeMenuButton;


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
        
        Hide(); // the skill menu should start hidden
    }

    public void ShowSkills(List<SkillData> skills)
    {
        panel.SetActive(true);
        skillMenuButton.interactable = false;
        
        BattleManager.instance.linkedSkills.Clear();  // initialize linked skill list
        RefreshSkillButtons(skills);
    }

    public void OnSkillAdded(SkillData skill)
    {
        // using the skill button prefab here as well, change if there's a different button needed
        GameObject obj = Instantiate(skillButtonPrefab, linkedSkillContent);

        SkillButtonUI SkillUI = obj.GetComponent<SkillButtonUI>();
        SkillUI.InitializeLinked(skill);

        BattleManager.instance.playerUnit.ConsumeSP(skill.spCost);

        // clicking on the skill on the linked skill menu removes it
        obj.GetComponent<Button>().onClick.AddListener(() =>
        {
            // seek and remove the queued skill from the list
            BattleManager.QueuedSkill queuedSkill = BattleManager.instance.linkedSkills.Find(
                queued => queued.skill == skill
            );
            BattleManager.instance.linkedSkills.Remove(queuedSkill);

            BattleManager.instance.playerUnit.GainSP(skill.spCost);

            RefreshSkillButtons(BattleManager.instance.playerUnit.equippedSkills);
            
            Destroy(obj);
        });

        RefreshSkillButtons(BattleManager.instance.playerUnit.equippedSkills);
    }

    public void OnExecutePressed()
    {
        skillMenuButton.interactable = true;

        BattleManager.instance.ExecuteLinkedSkills();
        ClearLinkedButtonList();
    }

    public void OnCancelPressed()
    {
        BattleManager.instance.playerUnit.sp = BattleManager.spAtSkillSelect;
        BattleManager.instance.playerUnit.OnSPChanged?.Invoke();

        BattleManager.instance.linkedSkills.Clear(); 
        ClearLinkedButtonList();

        BattleManager.instance.playerPhaseState = PlayerPhaseState.COMMAND;  // return to command state
        Hide();
    }

    public void RefreshSkillButtons(List<SkillData> skills)
    {
        ClearSkillButtonList();
        
        foreach (var skill in skills)
        {
            GameObject obj = Instantiate(skillButtonPrefab, content);

            SkillButtonUI SkillUI = obj.GetComponent<SkillButtonUI>();
            SkillUI.Initialize(skill);

            SkillUI.button.onClick.AddListener(() =>
            {
                BattleManager.instance.OnSkillSelected(skill);
            });
        }

        executeMenuButton.interactable = BattleManager.instance.linkedSkills.Count > 0;
    }

    public void ClearLinkedButtonList() // clear out the buttons
    {
        foreach (Transform child in linkedSkillContent)  
        {
            Destroy(child.gameObject);
        }
    }

    public void ClearSkillButtonList()
    {
        foreach (Transform child in content)  
        {
            Destroy(child.gameObject);
        } 
    }

    public void Hide()
    {
        skillMenuButton.interactable = true;
        panel.SetActive(false);
    }

    public void Show()
    {
        panel.SetActive(true);
    }
}