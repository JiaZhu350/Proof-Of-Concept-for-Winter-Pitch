using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private SpeedLevels _speedLevel;
    [SerializeField] private float _baseSpeed = 10.0f;
    [SerializeField] private LayerMask whatIsGround;

    private Vector3 _moveDirection;
    private float _horizontalInput;
    private float _verticalInput;

    private bool _canJump;
    private bool _canDash;
    private bool _isFlying;


    void Start()
    {
        _canJump = false;
        _canDash = false;
        _isFlying = false;
    }

    void Update()
    {
        _horizontalInput = Input.GetAxisRaw("Horizontal");
        _verticalInput = Input.GetAxisRaw("Vertical");

        if (Physics.Raycast(transform.position, -transform.up, out RaycastHit hit, 1.7f, whatIsGround))
        {
            _canJump = true;
            _canDash = true;
            _isFlying = false;
        }
        else
        {
            _isFlying = true;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Jump();
        }

        if (Keyboard.current.shiftKey.wasPressedThisFrame)
        {
            Dash();
        }
    }

    void FixedUpdate()
    {
        if (!_isFlying)
        {
            Run();
        }
        else
        {
            Strafe();
        }
    }

    void Strafe()
    {
        _moveDirection = transform.forward * _verticalInput + transform.right * _horizontalInput;
        _rb.AddForce(_moveDirection.normalized * _baseSpeed, ForceMode.Force);
    }

    void Dash()
    {
        if (!_canDash){ return; }

        Debug.Log("DASHING");
        _rb.AddForce(transform.forward.normalized * 30f, ForceMode.Impulse);
        _speedLevel.IncreasePoints(10.0f);
        _canDash = false;
    }

    void Jump()
    {
        if (!_canJump){ return; }

        Debug.Log("JUMPING");
        _rb.AddForce(transform.up.normalized * 10f, ForceMode.Impulse);
        _canJump = false;
    }

    void Hook()
    {
        
    }

    void Run()
    {
        _moveDirection = transform.forward * _verticalInput + transform.right * _horizontalInput;
        _rb.AddForce(_moveDirection.normalized * _baseSpeed * _speedLevel.GetSpeedMult(), ForceMode.Force);
    }
}
