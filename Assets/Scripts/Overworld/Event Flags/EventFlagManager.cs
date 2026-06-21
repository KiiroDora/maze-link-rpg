using System.Collections.Generic;
using UnityEngine;

public class EventFlagManager : MonoBehaviour, ISaveable
{
    [SerializeField]
    private Dictionary<string, bool> eventFlags = new()
    {
        {"test", true},
        {"pushtest", true},
        {"test2", false}
    };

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

    public bool IsKeyValid(string key)
    {
        if (!eventFlags.ContainsKey(key))
        {
            Debug.Log("Error: flag key not found.");
            return false;
        }
        
        return true;
    }

    public bool GetEventFlag(string key)
    {
        if (!IsKeyValid(key))
        {
            Debug.Log("Returning false.");
            return false;
        }
        
        return eventFlags[key];
    }

    public void SetEventFlag(string key, bool flag)
    {
        if (!IsKeyValid(key))
        {
            Debug.Log("Aborting.");
            return;
        }

        eventFlags[key] = flag;
    }

    public void FlipEventFlag(string key)
    {
        if (!IsKeyValid(key))
        {
            Debug.Log("Aborting.");
            return;
        }

        eventFlags[key] = !eventFlags[key];
    }


    #region SAVE
    string ISaveable.UID => "EventFlags";

    public struct EventFlagSaveData
    {
        public Dictionary<string, bool> eventFlags;
    }

    object ISaveable.CaptureState()
    {
        return new EventFlagSaveData
        {
            eventFlags = new Dictionary<string, bool>(eventFlags)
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
