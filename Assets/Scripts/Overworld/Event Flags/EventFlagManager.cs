using System.Collections.Generic;
using UnityEngine;

public class EventFlagManager : MonoBehaviour, ISaveable
{
    [SerializeField]
    private List<bool> eventFlags;

    public static EventFlagManager instance;


    void Awake()
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public bool IsIndexValid(int index)
    {
        if (eventFlags.Count <= index || index < 0)
        {
            Debug.Log("Error: index not found.");
            return false;
        }
        
        return true;
    }

    public bool GetEventFlag(int index)
    {
        if (!IsIndexValid(index))
        {
            Debug.Log("Returning false.");
            return false;
        }

        return eventFlags[index];
    }

    public void SetEventFlag(int index, bool flag)
    {
        if (!IsIndexValid(index))
        {
            Debug.Log("Aborting.");
            return;
        }

        eventFlags[index] = flag;
    }

    public void FlipEventFlag(int index)
    {
        if (!IsIndexValid(index))
        {
            Debug.Log("Aborting.");
            return;
        }

        eventFlags[index] = !eventFlags[index];
    }


    #region SAVE
    string ISaveable.UID => "EventFlags";

    public struct EventFlagSaveData
    {
        public List<bool> eventFlags;
    }

    object ISaveable.CaptureState()
    {
        return new EventFlagSaveData
        {
            eventFlags = new List<bool>(eventFlags)
        };
    }

    void ISaveable.LoadState(string state)
    {
        EventFlagSaveData flagSave = JsonUtility.FromJson<EventFlagSaveData>(state);

        if (flagSave.eventFlags.Count == eventFlags.Count)
        {
            eventFlags.Clear();
            eventFlags = flagSave.eventFlags; 
        }
        else
        {
            Debug.Log("Integrity error while loading event flags.");
        }
    }
    #endregion
}
