using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float maxSpeed = 8f;
    public float acceleration = 50f;
    public float rotationSpeed = 10f;
    public float jumpForce = 7f;

    [Header("Detection")]
    // Set this to roughly half your player's height (e.g., 1.1 for a 2m tall player)
    public float groundCheckDistance = 1.1f;
    public float groundCheckRadius = 0.3f;
    public LayerMask groundLayer;

    [Header("References")]
    public Transform cameraTransform;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private bool isGrounded;
    private bool jumpRequested;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // 1. Input
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 2. Camera-Relative Math
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0;
        right.y = 0;
        moveDirection = (forward.normalized * v + right.normalized * h).normalized;

        // 3. ENHANCED GROUND CHECK
        // SphereCast is better than Raycast because it covers a wider area (like the player's feet)
        isGrounded = Physics.CheckSphere(transform.position + Vector3.up * 0.1f, groundCheckRadius, groundLayer);

        // 4. Jump Input
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpRequested = true;
            Debug.Log("Jump Triggered!");
        }

        // 5. Rotation
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        // Movement
        Vector3 targetVelocity = moveDirection * maxSpeed;
        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 velocityChange = targetVelocity - new Vector3(currentVelocity.x, 0, currentVelocity.z);
        rb.AddForce(velocityChange * acceleration * Time.fixedDeltaTime, ForceMode.VelocityChange);

        // Physics Jump
        if (jumpRequested)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            jumpRequested = false;
        }
    }

    // Visualize the ground check in the editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.1f, groundCheckRadius);
    }
}