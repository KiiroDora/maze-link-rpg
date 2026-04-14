using UnityEngine;

public class OverworldEnemyBehavior : MonoBehaviour
{
    // data to transfer
    public string spawnerID;
    public EncounterData encounterData;

    // components
    private Rigidbody rb;

    // overworld stuff
    public float speed = 5f;
    private float lastPushTime = 0;
    public float pushCooldown = 0.5f;

    private Vector3 homePosition;
    private Transform player;
    private Camera mainCamera;

    public float acceleration = 20f;
    public float maxSpeed = 4f;

    public float detectionRange = 10f;
    public float leashRange = 15f;
    public float maxHeightDifference = 2.5f;


    void Start()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody>();
        homePosition = transform.position;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) 
        {
            player = playerObj.transform; 
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);
        float distFromHome = Vector3.Distance(transform.position, homePosition);

        Vector3 target;

        float heightDifference = Mathf.Abs(player.position.y - transform.position.y);
        if (distToPlayer <= detectionRange && distFromHome <= leashRange && heightDifference <= maxHeightDifference)
        {
            target = player.position;
        }
        else
        {
            target = homePosition;
        }

        MoveTowards(target);
    }

    void LateUpdate()
    {
        transform.rotation = mainCamera.transform.rotation;
        transform.rotation = new Quaternion(0, transform.rotation.y, 0, transform.rotation.w);
    }

    void MoveTowards(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;

        if (direction.magnitude < 0.1f)
        {
            // smooths slowdown
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, 5f * Time.fixedDeltaTime);
            return;
        }

        direction.Normalize();

        Vector3 targetVelocity = direction * maxSpeed;

        // smooths acceleration
        Vector3 force = (targetVelocity - rb.linearVelocity) * acceleration;
        rb.AddForce(force, ForceMode.Acceleration);
    }

    #region COLLISIONS  
    private void OnTriggerStay(Collider other)
    {
        // if player is on invincibility frames
        if (GameManager.instance.IsInvincible)
        {
            Rigidbody playerRb = other.GetComponent<Rigidbody>();

            if (playerRb != null)
            {
                if (Time.time - lastPushTime > pushCooldown)
                {
                    lastPushTime = Time.time;
                    Vector3 direction = (other.transform.position - transform.position).normalized;
                    direction.y = 0f;

                    playerRb.AddForce(direction * 8f, ForceMode.Impulse);
                    playerRb.linearVelocity = Vector3.ClampMagnitude(playerRb.linearVelocity, 10f);
                }
            }
        }
    }   

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || GameManager.instance.pendingEncounter != null || GameManager.instance.IsInvincible)
        {
            return;
        }

        // prevents multiple triggers
        GetComponent<Collider>().enabled = false;

        // Load battle scene
        SceneTransitionManager.instance.EnterBattle(encounterData, spawnerID, PlayerMovement.playerTransform.position);
    }
    #endregion
}
