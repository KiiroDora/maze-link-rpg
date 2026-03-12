using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Base Enemy Unit", menuName = "Scriptable Units/Base Enemy Unit")]
public class BaseEnemyUnit : BaseUnit
{
    public List<GuardPromptData> guardPatterns;
}