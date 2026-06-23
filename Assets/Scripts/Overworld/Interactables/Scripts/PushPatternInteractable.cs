using UnityEngine;

public class PushPatternInteractable : PatternInteractable
{
    Rigidbody rb;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    protected override void OnPatternSuccess()
    {
        Debug.Log("puush");
        if (EventFlagManager.instance.GetEventFlag("pushtest"))
        {
            Debug.Log("btw you have event flag key 'pushtest' on");
            EventFlagManager.instance.SetEventFlag("pushtest", false);
        }
        rb.AddForce(
            10f * (gameObject.transform.position - PlayerMovement.playerTransform.position).normalized, 
            ForceMode.Impulse
        );
    }
}
