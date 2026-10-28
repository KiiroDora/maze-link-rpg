using UnityEngine;

public class OverworldNPCBehavior : MonoBehaviour
{
    private Camera mainCamera;
    public GameObject shadowPrefab;
    public Transform npcContainer;
    public Transform enemyContainer;
    
    public float shadowSizeMultiplier = 1f;  // physically bigger NPCs cast bigger shadows and vice versa. adjust accordingly


    void Start()
    {
        mainCamera = Camera.main;

        npcContainer = GameObject.Find("NPCs").transform;
        enemyContainer = GameObject.Find("Enemies").transform;
        
        // pick which container to put the object in hierarchy
        Transform containerUnit;
        if (transform.CompareTag("Enemy"))  
        {
            containerUnit = new GameObject().transform;
            containerUnit.SetParent(enemyContainer);
            containerUnit.name = transform.name;
        }
        else
        {
            containerUnit = new GameObject().transform;
            containerUnit.SetParent(npcContainer);
            containerUnit.name = transform.name;
        }
        
        // create the shadow for overworld object and set both shadow and object to be the container's child 
        transform.SetParent(containerUnit.transform);
        GameObject shadow = Instantiate(shadowPrefab, transform.position, transform.rotation, containerUnit);
        shadow.GetComponent<BlobShadow>().target = transform;
        shadow.GetComponent<BlobShadow>().sizeMultiplier = shadowSizeMultiplier;
    }

    void LateUpdate()
    {
        transform.rotation = mainCamera.transform.rotation;
        transform.rotation = new Quaternion(0, transform.rotation.y, 0, transform.rotation.w);
    }
}
