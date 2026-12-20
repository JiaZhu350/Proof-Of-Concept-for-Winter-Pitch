using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Parameters")]
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private SpeedLevels _speedLevel;
    [SerializeField] private float _baseSpeed = 10.0f;
    
    [Header("Jump Parameters")]
    [SerializeField] private LayerMask _whatIsGround;
    [SerializeField] private float _jumpForce = 10.0f;

    [Header("Dash Parameters")]
    [SerializeField] private float _dashForce = 30.0f;
    [SerializeField] private float _dashingSpeedInc = 10.0f;
 
    private Vector3 _moveDirection;
    private float _horizontalInput;
    private float _verticalInput;

    private bool _canJump;
    private bool _canDash;
    private bool _isFlying;
    private bool _canMove;

    private float _time;

    void Start()
    {
        _canJump = false;
        _canDash = false;
        _isFlying = false;
        _time = 0;
        _canMove = true;
    }

    void Update()
    {
        if (!_canMove) return;

        _horizontalInput = Input.GetAxisRaw("Horizontal");
        _verticalInput = Input.GetAxisRaw("Vertical");

        if (Physics.Raycast(transform.position, -transform.up, out RaycastHit hit, 1.7f, _whatIsGround))
        {
            if (_time >= 0.2f)
            {
                _canJump = true;
                _canDash = true;
                _time = 0;   
            }
            _isFlying = false;
        }
        else
        {
            _isFlying = true;
        }
        _time += Time.deltaTime;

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
        if (!_canMove) return;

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
        _rb.AddForce(transform.forward.normalized * _dashForce, ForceMode.Impulse);
        _speedLevel.IncreasePoints(_dashingSpeedInc);
        _canDash = false;
    }

    void Jump()
    {
        if (!_canJump){ return; }

        Debug.Log("JUMPING");
        _rb.AddForce(transform.up.normalized * _jumpForce, ForceMode.Impulse);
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

    public void FreezeMovement(bool isFreeze)
    {
        if (isFreeze)
        {
            _rb.linearVelocity = Vector3.zero;
        }
        _canMove = !isFreeze;
    }

    // Grappling movement logic
    public void JumpToPosition(Vector3 targetPosition, float trajectoryHeight)
    {
        _velocityToSet = CalculateJumpVelocity(transform.position, targetPosition, trajectoryHeight);
        Invoke(nameof(SetVelocity), 0.1f);
    }

    private Vector3 _velocityToSet;
    private void SetVelocity()
    {
        _rb.linearVelocity = _velocityToSet;
    }
    public Vector3 CalculateJumpVelocity(Vector3 startPoint, Vector3 endPoint, float trajectoryHeight)
    {
        float gravity = Physics.gravity.y;
        float displacementY = endPoint.y - startPoint.y;
        Vector3 displacementXZ = new Vector3(endPoint.x - startPoint.x, 0f, endPoint.z - startPoint.z);

        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2 * gravity * trajectoryHeight);
        Vector3 velocityXZ = displacementXZ / (Mathf.Sqrt(-2 * trajectoryHeight / gravity)
            + Mathf.Sqrt(2 * (displacementY - trajectoryHeight) / gravity));

        return velocityXZ + velocityY;
    }
}
