using UnityEngine;

public class MeshOutline : MonoBehaviour
{
    public GameObject outlineObject;

    public void SetOutline(bool state)
    {
        outlineObject.SetActive(state);
    }
}