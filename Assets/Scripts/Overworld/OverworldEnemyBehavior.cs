using UnityEngine;

public class OverworldEnemyBehavior : MonoBehaviour
{
    public string spawnerID;
    public EncounterData encounterData;


    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || GameManager.instance.pendingEncounter != null || GameManager.instance.IsInvincible)
        {
            return;
        }

        // prevents multiple triggers
        GetComponent<Collider>().enabled = false;

        // Load battle scene
        SceneTransitionManager.instance.EnterBattle(encounterData, spawnerID, PlayerMovement.playerTransform.position);
    }
}
