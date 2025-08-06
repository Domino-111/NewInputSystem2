using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    private Vector2 _moveDirection;

    private bool _isSprinting;

    void Update()
    {
        transform.position += new Vector3(_moveDirection.x, 0, _moveDirection.y) * (Time.deltaTime * _moveSpeed * (_isSprinting ? 1.5f : 1F));
    }

    // SendMessages version
    public void OnMove(InputValue input)
    {
        print("OnMove has been messaged");

        // Get the vector2 value out of our input action
        _moveDirection = input.Get<Vector2>().normalized;
    }

    public void OnSprint(InputValue input)
    {
        print("OnSprint has been messaged = " + _isSprinting);

        _isSprinting = input.isPressed;
    }

    public void OnShoot(InputValue input)
    {
        print("Han shot first!");
    }
    // SendMessages will send with an InputValue object representing the player's input

    // Invoke UnityEvent version:
    public void MoveEvent(InputAction.CallbackContext context)
    {
        _moveDirection = context.ReadValue<Vector2>().normalized;
    }

    public void SprintEvent(InputAction.CallbackContext context)
    {
        _isSprinting = context.performed;
    }
    // UnityEvent will provide an InputAction.CallbackContext object to inspect for the player's input

    // Invoke C# Event version:
    private PlayerInput _playerInputComponent;

    private void Start()
    {
        _playerInputComponent = GetComponent<PlayerInput>();
        _playerInputComponent.onActionTriggered += DistributeInput;
    }

    void DistributeInput(InputAction.CallbackContext context)
    {
        // switch - like an 'if' statement but more options than just 1 or 2
        switch (context.action.name)
        {
            case "Move":
                MoveEvent(context);
                break;
            // default - "if the value doesn't match anything else..."
            default:
                print("Could not determine behaviour from the name: " + context.action.name);
                break;
        }
    }
}
