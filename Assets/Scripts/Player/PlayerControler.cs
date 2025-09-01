using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerControler : MonoBehaviour
{
    [Header("Player move settings")]
    [Tooltip("Speed of the Player left and right")]
    [SerializeField] float moveSideSpeed = 5f;
    [Tooltip("Left and Right restrictions")]
    [SerializeField] float maxMoveSideSpeed = 8f;
    [SerializeField] float minMoveSideSpeed = 4f;
    [SerializeField] float xLimit = 5f;
    [Tooltip("Upper and Down restricions")]
    [SerializeField] float zLimit = 2f;


    private Vector2 movementInput;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Move(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        Vector3 move = new Vector3(movementInput.x, 0f, movementInput.y);
        Vector3 targetPosition = rb.position + move * moveSideSpeed * Time.fixedDeltaTime;


        targetPosition.x = Mathf.Clamp(targetPosition.x, -xLimit, xLimit);
        targetPosition.z = Mathf.Clamp(targetPosition.z, -zLimit, zLimit);

        rb.MovePosition(targetPosition);
    }

    public void IncreaseMoveSpeed(float amount)
    {
        moveSideSpeed += amount;
        moveSideSpeed = Mathf.Clamp(moveSideSpeed, minMoveSideSpeed, maxMoveSideSpeed);
    }
}

