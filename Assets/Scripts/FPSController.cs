using UnityEngine;

public class FPSController : MonoBehaviour
{
    [SerializeField] CharacterController controller;
    [SerializeField] Transform cam;
    [SerializeField] float speed = 5f, look = 2f, gravity = -9.81f;
    float pitch, vY, yaw;
    [SerializeField] float groundedPush = -2f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        yaw += mouseX * look * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0, yaw, 0);

        pitch -= mouseY * look * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -85f, 85f);
        cam.localRotation = Quaternion.Euler(pitch, 0, 0);
    
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");


        Vector3 raw = new Vector3(horizontal, 0f, vertical);
        if (raw.sqrMagnitude > 1f) raw.Normalize();
        Vector3 dir = transform.right * raw.x + transform.forward * raw.z;
    
        if (controller.isGrounded && vY < 0f)
    {
        vY = groundedPush;
    }    
        
    else
    {
        vY += gravity * Time.deltaTime;
    }
        Vector3 motion = dir * speed;
        motion.y = vY;
        controller.Move(motion * Time.deltaTime);
        // DONE: read Mouse X and Mouse Y, rotate the body (yaw) and the camera (pitch)
        // DONE: clamp the pitch so the player cannot flip the camera over
        // DONE: read Horizontal and Vertical, build a move direction from transform.right/forward
        // DONE: apply gravity to vY so the player stays grounded
        // DONE: move the controller, scaled by Time.deltaTime
    }   
}
