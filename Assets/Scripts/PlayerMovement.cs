using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpForce = 9f;
    [SerializeField] private float gravity = 20f;

    private CharacterController controller;

    private InputAction moveInput;
    private InputAction jumpInput;

    private Vector3 moveDirection = Vector3.zero;

    private float lookAngle = 0f;

    private void Start()
    {
        controller = GetComponent<CharacterController>();

        moveInput = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();

        HandleMovement(moveVector);
    }

    private void HandleMovement(Vector2 moveVector)
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;

        Vector2 newSpeed = new Vector2(moveVector.y * speed, moveVector.x * speed);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
        moveDirection.y = oldY;

        controller.Move(moveDirection * Time.deltaTime);
    }
}
