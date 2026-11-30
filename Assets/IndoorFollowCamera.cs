
using UnityEngine;

public class IndoorFollowCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 6f;
    public float height = 1.5f;
    public float mouseSensitivity = 3f;
    public float smoothness = 10f;

    private float yaw;
    private float pitch = 15f;

    private void Start()
    {
        yaw = target.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -20f, 60f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 pivot = target.position + Vector3.up * height;

        Vector3 desiredPosition =
            pivot + rotation * new Vector3(0f, 0f, -distance);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothness * Time.deltaTime
        );

        transform.LookAt(pivot);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
