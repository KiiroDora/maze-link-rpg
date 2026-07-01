using System.Collections.Generic;

[System.Serializable]
public class SaveFile
{
    public List<SaveEntry> saveEntries = new();
}

[System.Serializable]
public struct SaveEntry
{
    public string UID;
    public string jsonData;  

    public SaveEntry(string UID, string jsonData)
    {
        this.UID = UID;
        this.jsonData = jsonData;
    }
}