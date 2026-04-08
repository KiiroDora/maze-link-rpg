using UnityEngine;

public class OverworldEnemyBehavior : MonoBehaviour
{
    public EncounterData encounter;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        // prevents multiple triggers
        GetComponent<Collider>().enabled = false;

        // Load battle scene
        SceneTransitionManager.instance.EnterBattle(encounter, PlayerMovement.playerTransform.position);
    }
}
