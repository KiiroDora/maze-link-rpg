using System.Collections.Generic;
using UnityEngine;

public class BaseFlaggable : MonoBehaviour, IFlaggable
{
    public string keyToUse;

    public virtual void OnTrigger()
    {
        
    }
}
