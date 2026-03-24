using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using System.Runtime.CompilerServices;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
    #region variables
{
    [SerializeField] private float rayDistance;
    [SerializeField] private float waitTimeDoubleJump;

    [Header("settings")]
    [SerializeField] private float height = 2f;
    [SerializeField] private float groundOffset = 0.2f;

    [Header("Déplacement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    [Header("Dash")]
    [SerializeField] private float dashForce = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashEndStrenght = 1f;

    [Header("Dampling")]
    [SerializeField] private float airDamping = 4f;
    [SerializeField] private float defaultDamping = 0.1f;

    [Header("Sounds")]

    private Rigidbody rb;
    private Vector2 moveInput;
    private Vector3 groundNormal = Vector3.up;

    private Camera cam;

    [Header("Detection")]
    [SerializeField] private bool isGrounded = false;
    [SerializeField] private bool canDash = true;

    private float damping;

    private bool isLevitatingSoundPlayed = false;

    private PlayerInputActions inputActions;
    #endregion

    #region Global
    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }
    private void OnEnable()
    {
        inputActions.Player.Enable();

        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMoveCanceled;

        inputActions.Player.Jump.performed += OnJump;

        inputActions.Player.DashInAir.performed += OnDashInAir;
    }
    private void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Move.canceled -= OnMoveCanceled;

        inputActions.Player.Jump.performed -= OnJump;

        inputActions.Player.DashInAir.performed -= OnDashInAir;

        inputActions.Player.Disable();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        cam = GetComponentInChildren<Camera>();
    }

    private void FixedUpdate()
    {
        UpdateMoving();
    }

    private void Update()
    {
        DamplingGestion();
        GroundDetection();
    }
    #endregion

    #region Checks
    private void GroundDetection()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.down), out hit, rayDistance))
        {
            if (hit.distance <= height / 2 + groundOffset)
            {
                groundNormal = hit.normal;
                isGrounded = true;
                canDash = true;
            }
            else
            {
                isGrounded = false;
                groundNormal = Vector3.up;
            }
        }
    }

    private void UpdateMoving() 
    { 
        if (moveInput == Vector2.zero) return; 
        Vector3 moveDir = (transform.forward * moveInput.y) + (transform.right * moveInput.x); 

        moveDir.Normalize(); 

        Vector3 slopeMoveDir = Vector3.ProjectOnPlane(moveDir, groundNormal).normalized;
        rb.MovePosition(rb.position + slopeMoveDir * moveSpeed * Time.fixedDeltaTime); 
    }
    #endregion

    #region DamplingGestion
    private void DamplingGestion()
    {
        Vector3 vel = rb.linearVelocity;

        vel.x = Mathf.Lerp(vel.x, 0, damping * Time.fixedDeltaTime);
        vel.z = Mathf.Lerp(vel.z, 0, damping * Time.fixedDeltaTime);

        rb.linearVelocity = vel;
    }

    private IEnumerator DampingSwitch(float target)
    {
        float start = damping;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * dashEndStrenght;
            damping = Mathf.Lerp(start, target, t);
            yield return null;
        }

        damping = target;
    }

    #endregion

    #region Actions
    private void Jump()
    {
        //PlayManager.Instance.PlaySound(jumpClip, transform, 1.0f);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void StartDash()
    {
        canDash = false;

        Vector3 dashDir = cam.transform.forward;
        dashDir.y = 0f;
        dashDir.Normalize();

        damping = airDamping;
        Vector3 force = dashDir * dashForce;

        StartCoroutine(Dash(force));

        EndDash();
    }

    private void EndDash()
    {
        StartCoroutine(DampingSwitch(defaultDamping));
    }

    private IEnumerator Dash(Vector3 force)
    {
        float duration = dashDuration;

        while (duration >= 0)
        {
            rb.AddForce(force, ForceMode.Impulse);
            duration -= Time.deltaTime;
            yield return null;  
        }
    }
    #endregion

    #region InputCallback
    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isGrounded) Jump();
    }

    private void OnDashInAir(InputAction.CallbackContext context)
    {
        if (canDash && !isGrounded) StartDash();
    }
    #endregion
}