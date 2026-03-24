using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [Header("Respawn Settings")]
    public Transform respawnPoint;      // Drag a "SpawnPoint" Empty Object here
    public float thresholdY = -10f;     // Respawn if player falls below this Y level
    public string deathTag = "Hazard";  // Objects with this tag will kill the player

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // If no respawn point is set, use the starting position
        if (respawnPoint == null)
        {
            GameObject tempPoint = new GameObject("DefaultRespawnPoint");
            tempPoint.transform.position = transform.position;
            respawnPoint = tempPoint.transform;
        }
    }

    void Update()
    {
        // Check if player fell off the map
        if (transform.position.y < thresholdY)
        {
            Respawn();
        }
    }

    // Triggered if the player hits something tagged "Hazard"
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(deathTag))
        {
            Respawn();
        }
    }

    // Triggered if the player walks into a "Trigger" zone tagged "Hazard"
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(deathTag))
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        // 1. Reset Position
        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;

        // 2. IMPORTANT: Reset Physics
        // If we don't clear velocity, the player keeps their falling speed!
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log("Player Respawned!");
    }
}