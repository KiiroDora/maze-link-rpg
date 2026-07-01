using UnityEngine;

public class Encounter
{
    public EncounterData encounterData;
    public enum EncounterResult {WIN, LOSE, RUN, PENDING};
    public EncounterResult encounterResult;
    public string enemyID;

    public Encounter(EncounterData encounterData)
    {
        this.encounterData = encounterData;
        encounterResult = EncounterResult.PENDING;
    }
}
