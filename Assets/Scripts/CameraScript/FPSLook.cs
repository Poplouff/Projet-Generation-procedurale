using UnityEngine;
using UnityEngine.InputSystem;

public class FPSLook : MonoBehaviour
{
    [Header("Références")]
    public Transform player;
    public Transform head;

    [Header("Sensibilité et vitesse")]
    public float sensitivityX = 200f;
    public float sensitivityY = 150f;
    public float smoothSpeed = 8f;

    private float yaw;
    private float pitch;
    private PlayerInputActions inputActions;
    private Vector2 lookInput;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.mouse.performed += OnLook;
        inputActions.Player.mouse.canceled += OnLook;
    }

    private void OnDisable()
    {
        inputActions.Player.mouse.performed -= OnLook;
        inputActions.Player.mouse.canceled -= OnLook;
        inputActions.Player.Disable();
    }

    private void Start()
    {
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    private void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    private void LateUpdate()
    {
        if (player == null) return;
        if (!CursorManager.Instance.IsLocked()) return;

        float mouseX = lookInput.x * sensitivityX * Time.deltaTime;
        float mouseY = lookInput.y * sensitivityY * Time.deltaTime;

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -60f, 60f);

        yaw += mouseX;

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        player.rotation = Quaternion.Euler(0f, yaw, 0f);

        transform.position = Vector3.Lerp(
            transform.position,
            head.position,
            smoothSpeed * Time.deltaTime * 60
        );
    }
}
