using UnityEngine;

public class TrampolineBouncer : MonoBehaviour
{
    [Header("Bounce Settings")]
    [Tooltip("How high the trampoline pushes the player.")]
    public float bounceForce = 15f;

    private void OnCollisionEnter(Collision collision)
    {

        Rigidbody rb = collision.collider.GetComponent<Rigidbody>();

        if (rb != null)
        {

            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            rb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);

            Debug.Log("Boing! Player hit the trampoline.");
        }
    }
}