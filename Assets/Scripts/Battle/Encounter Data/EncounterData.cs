using UnityEngine;

[CreateAssetMenu(menuName = "Encounter")]
public class EncounterData : ScriptableObject
{
    public EncounterSlot[] enemies;  // an array of slots that have an enemy prefab and enemy unit data in
}

[System.Serializable]
public class EncounterSlot
{
    public BaseEnemyUnit enemyData;
    public GameObject enemyPrefab;
    public Vector3 enemyPosition;
}
