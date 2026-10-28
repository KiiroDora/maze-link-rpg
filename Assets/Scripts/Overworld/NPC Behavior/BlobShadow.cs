using UnityEngine;

public class BlobShadow : MonoBehaviour
{
    public Transform target;  // object this shadow is connected to
    public float groundHeight = 0f;
    public LayerMask groundMask;


    void Start() 
    {
        Ray ray = new Ray(target.transform.position, Vector3.down);

        // send out the ray and reposition height if it hits the ground
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform.position.y != 0)
            {
                groundHeight = hit.transform.position.y + hit.transform.localScale.y / 2;
            }
        }
    }

    void LateUpdate()
    {
        if (target.position.y > transform.position.y + 0.05f)
        {
            float heightDiff = Mathf.Max(target.position.y - transform.position.y, 0.05f);
            Debug.Log(target.name + " diff: " + heightDiff);
            transform.localScale = Vector3.one / heightDiff;
        }

        Vector3 pos = target.position;
        pos.y = groundHeight + 0.01f; 
        transform.position = pos;
    }
}