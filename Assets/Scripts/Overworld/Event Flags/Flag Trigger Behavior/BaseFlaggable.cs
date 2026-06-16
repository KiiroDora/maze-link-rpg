using System.Collections.Generic;
using UnityEngine;

public class BaseFlaggable : MonoBehaviour, IFlaggable, ISaveable
{
    [SerializeField]
    protected List<int> FlagIDs;  // list of flag IDs on EventFlagManager.instance.eventFlags that this object deals with

    [SerializeField]
    protected List<int> InactiveFlagIDs;  // list of flag IDs of already activated events for this object (one time activation)
    // add events you want occuring only once to this list ^^

    public void TriggerAll()
    {
        foreach (int ID in FlagIDs)  // loop through all relevant flag IDs
        {
            // if the flag is not activated yet and is true, trigger the event of that flag via OnTrigger
            if (!InactiveFlagIDs.Contains(ID) && EventFlagManager.instance.GetEventFlag(ID))  
            {
                Debug.Log("running flag event " + ID);
                OnTrigger(ID);
            }
        }
    }

    public virtual void OnTrigger(int flagID)
    {
        
    }


    #region SAVE
    string ISaveable.UID => "Flaggable-" + gameObject.GetEntityId();

    public struct InactiveFlagSaveData
    {
        public List<int> inactiveFlags;
    }

    object ISaveable.CaptureState()
    {
        return new InactiveFlagSaveData
        {
            inactiveFlags = new List<int>(InactiveFlagIDs)
        };
    }

    void ISaveable.LoadState(string state)
    {
        InactiveFlagSaveData inFlagSave = JsonUtility.FromJson<InactiveFlagSaveData>(state);

        InactiveFlagIDs.Clear();
        InactiveFlagIDs = inFlagSave.inactiveFlags;
    }
    #endregion
}
