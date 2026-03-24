using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target; // Drag your Player object here
    public Vector3 offset = new Vector3(0, 2, -5);

    [Header("Sensitivity")]
    public float mouseSensitivity = 3f;
    public float verticalMin = -30f;
    public float verticalMax = 60f;

    private float rotationX;
    private float rotationY;

    void Start()
    {
        // Lock the cursor to the center of the screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (!target) return;

        // 1. Get Mouse Input
        rotationY += Input.GetAxis("Mouse X") * mouseSensitivity;
        rotationX -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotationX = Mathf.Clamp(rotationX, verticalMin, verticalMax);

        // 2. Calculate Rotation and Position
        Quaternion rotation = Quaternion.Euler(rotationX, rotationY, 0);
        Vector3 position = target.position + (rotation * offset);

        // 3. Apply to Camera
        transform.rotation = rotation;
        transform.position = position;
    }
}