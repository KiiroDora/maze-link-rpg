using UnityEngine;

[CreateAssetMenu(menuName = "Encounter")]
public class EncounterData : ScriptableObject
{
    public EncounterSlot[] enemies;  // an array of slots that have an enemy prefab and enemy unit data in
}

[System.Serializable]
public class EncounterSlot
{
    public EnemyUnit enemyData;
    public GameObject enemyPrefab;
    public Vector3 enemyPosition;
    // TODO: Terrain data (how the battlefield will look like) should also be stored in here
}
