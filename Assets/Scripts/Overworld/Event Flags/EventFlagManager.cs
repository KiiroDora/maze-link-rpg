using System;
using System.Collections.Generic;
using UnityEngine;

public class EventFlagManager : MonoBehaviour, ISaveable
{
    // a hacky workaround for Unity 6.0 serializefield not working with dictionaries.
    [Serializable]
    public class SerializedDictionarish  
    {
        [Serializable]
        public struct KeyValuePairish
        {
            public string key;
            public bool value;

            public KeyValuePairish(string key, bool value)
            {
                this.key = key;
                this.value = value;
            }
        }

        [SerializeField]
        public List<KeyValuePairish> dictionarish;

        public SerializedDictionarish(Dictionary<string, bool> keyValuePairs)
        {
            dictionarish = new();

            foreach (KeyValuePair<string, bool> keyValuePair in keyValuePairs)
            {
                dictionarish.Add(new KeyValuePairish(keyValuePair.Key, keyValuePair.Value));
            }
        }

        public Dictionary<string, bool> ToDictionary()
        {
            Dictionary<string, bool> keyValuePairs = new();

            foreach (KeyValuePairish d in dictionarish)
            {
                keyValuePairs.Add(d.key, d.value);
            }

            return keyValuePairs;
        }  
    }

    [SerializeField]
    private SerializedDictionarish serializedDictionarish;

    private Dictionary<string, bool> eventFlags;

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

        eventFlags = serializedDictionarish.ToDictionary();  // turn the serialized list of flags into a real dictionary
    }

    private void OnValidate()  // for debug, update flag dictionary when serialized dictionary values are changed in editor
    {
        eventFlags = serializedDictionarish.ToDictionary();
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

        // update serialized version
        serializedDictionarish.dictionarish[
            serializedDictionarish.dictionarish.IndexOf(
                serializedDictionarish.dictionarish.Find(k => k.key == key)
            )
        ] = new SerializedDictionarish.KeyValuePairish(key, flag);
    }

    public void FlipEventFlag(string key)
    {
        if (!IsKeyValid(key))
        {
            Debug.Log("Aborting.");
            return;
        }

        eventFlags[key] = !eventFlags[key];

        // update serialized version
        serializedDictionarish.dictionarish[
            serializedDictionarish.dictionarish.IndexOf(
                serializedDictionarish.dictionarish.Find(k => k.key == key)
            )
        ] = new SerializedDictionarish.KeyValuePairish(key, !eventFlags[key]);
    }


    #region SAVE
    string ISaveable.UID => "EventFlags";

    public struct EventFlagSaveData
    {
        public SerializedDictionarish savedSerializedDictionarish;
    }

    object ISaveable.CaptureState()
    {
        return new EventFlagSaveData
        {
            savedSerializedDictionarish = new SerializedDictionarish(eventFlags)
        };
    }

    void ISaveable.LoadState(string state)
    {
        EventFlagSaveData flagSave = JsonUtility.FromJson<EventFlagSaveData>(state);

        Dictionary<string, bool> keyValuePairs = flagSave.savedSerializedDictionarish.ToDictionary();

        if (keyValuePairs.Count == eventFlags.Count)
        {
            eventFlags.Clear();
            eventFlags = new(keyValuePairs); 

            // update serialized version            
            serializedDictionarish.dictionarish.Clear();
            serializedDictionarish = new(eventFlags);
        }
        else
        {
            Debug.Log("Integrity error while loading event flags.");
        }
    }
    #endregion
}