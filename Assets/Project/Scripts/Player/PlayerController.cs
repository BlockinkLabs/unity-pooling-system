using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float viewSpeed;
    [SerializeField] private float moveSpeed;

    [SerializeField] private InputActionProperty moveAction;
    [SerializeField] private InputActionProperty viewAction;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnEnable()
    {
        moveAction.action.Enable();
        viewAction.action.Enable();
    }

    private void Update()
    {
        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
        float viewInput = viewAction.action.ReadValue<float>();

        Vector3 move = transform.forward * moveInput.y + transform.right * moveInput.x;
        move = Vector3.ClampMagnitude(move, 1) * moveSpeed * Time.deltaTime;;
        transform.position += move;

        Vector3 rotation = transform.eulerAngles;
        rotation.y += viewInput * viewSpeed;
        transform.eulerAngles = rotation;
    }
}
