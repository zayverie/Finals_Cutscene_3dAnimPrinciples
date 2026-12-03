using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float jumpHeight = 1.5f;
    public float mouseSensitivity = 0.15f;
    public Transform cameraPivot;
    public InputActionReference moveAction; 
    public InputActionReference jumpAction; 
    public InputActionReference lookAction; 

    private CharacterController controller;
    private float yVelocity;
    private float xRotation;

    void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Start() => controller = GetComponent<CharacterController>();

    void Update()
    {
        if (lookAction != null && cameraPivot != null)
        {
            Vector2 look = lookAction.action.ReadValue<Vector2>() * mouseSensitivity;
            xRotation = Mathf.Clamp(xRotation - look.y, -85f, 85f);
            cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * look.x);
        }

        if (controller.isGrounded && yVelocity < 0) yVelocity = -2f;

        if (jumpAction.action.WasPressedThisFrame() && controller.isGrounded)
            yVelocity = Mathf.Sqrt(jumpHeight * 2f * 9.8f);

        yVelocity -= 9.8f * Time.deltaTime;

        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 move = (transform.right * input.x + transform.forward * input.y).normalized * speed;
        move.y = yVelocity;

        controller.Move(move * Time.deltaTime);
    }
}