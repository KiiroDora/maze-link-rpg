using UnityEngine;

public class MovePlayerPatternInteractable : PatternInteractable
{
    public Transform startingPoint;
    public Transform arrivalPoint;
    Transform playerTransform;

    public bool IsReversed() => 
        Vector3.Distance(playerTransform.position, startingPoint.position) > 
        Vector3.Distance(playerTransform.position, arrivalPoint.position);
    

    public override void Interact()
    {
        playerTransform = GameManager.instance.playerMovement.gameObject.transform;
        base.Interact();
    }

    protected override void OnPatternSuccess()
    {
        Debug.Log("Success!");
        
        if (!IsReversed()) 
        {
            playerTransform.position = arrivalPoint.transform.position;
        }
        else
        {
            playerTransform.position = startingPoint.transform.position;
        }
    }

    protected override void OnPatternFailure()
    {
        Debug.Log("Fail!");

        if (!IsReversed()) 
        {
            playerTransform.position = startingPoint.transform.position;
        }
        else
        {
            playerTransform.position = arrivalPoint.transform.position;
        }
    }
}
