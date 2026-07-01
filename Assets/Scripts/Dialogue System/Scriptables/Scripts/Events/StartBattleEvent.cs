using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue Events/Start Battle")]
public class StartBattleEvent : DialogueEvent
{
    public EncounterData encounterData;

    public override void Execute()
    {
        DialogueManager.instance.EndDialogue();
        SceneTransitionManager.instance.EnterBattle(
            encounterData,
            "DialogueBattle",
            PlayerMovement.playerTransform.position
        );
    }
}