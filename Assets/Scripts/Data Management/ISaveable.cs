using UnityEngine;

public interface ISaveable
{
    public string UID { get; }
    public object CaptureState();
    public void LoadState(string state);
}
