using UnityEditor.SceneManagement;
using UnityEngine;

public class DemolishRubblePatternInteractable : PatternInteractable
{
    Rigidbody[] rbs;
    void Awake()
    {
        rbs = GetComponentsInChildren<Rigidbody>();
    }
    protected override void OnPatternSuccess()
    {
        // TODO: Remember to uncomment put an event flag update here
        /*
        Debug.Log("puush");
        if (EventFlagManager.instance.GetEventFlag("pushtest"))
        {
            Debug.Log("btw you have event flag key 'pushtest' on");
            EventFlagManager.instance.SetEventFlag("pushtest", false);
        }
        */
        GetComponent<MeshOutline>().enabled = false;
        GetComponent<Collider>().enabled = false;
        foreach (Rigidbody rb in rbs)
        {
            rb.constraints = RigidbodyConstraints.None;
            rb.gameObject.GetComponent<Collider>().enabled = true;
            rb.AddForce(
                20f * (gameObject.transform.position - PlayerMovement.playerTransform.position).normalized, 
                ForceMode.Impulse
            );
        }
    }
}
