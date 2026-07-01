using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Player Unit", menuName = "Scriptable Units/Player Unit")]
public class ScriptablePlayerUnit : BaseUnit
{
    public int maxsp, sp;  // Skill points
    
    public List<SkillData> knownSkills;  // list of player skills
    public List<SkillData> equippedSkills;  // list of currently equipped player skills,
    public int maxEquippableSkills = 5;
}
