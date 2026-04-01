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

    public void ShowSkills(List<SkillData> skills)
    {
        panel.SetActive(true);

        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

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
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}