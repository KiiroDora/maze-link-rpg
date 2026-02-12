using UnityEngine;

[CreateAssetMenu(fileName = "New Base Unit", menuName = "Scriptable Units/Base Unit")]
public class BaseUnit : ScriptableObject
{
    public string unitName;
    public int level;
    public int maxhp, hp, str, con, intel, res;
}
