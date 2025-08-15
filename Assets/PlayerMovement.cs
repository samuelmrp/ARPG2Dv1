using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float _moveSpeed = 5f;
    private Rigidbody2D _rigidbody;
    private Vector2 _movementInput;
    private Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        _rigidbody.linearVelocity = _movementInput * _moveSpeed;
    }

    public void Move(InputAction.CallbackContext context)
    {
        _animator.SetBool("IsWalking", true);

        if (context.canceled)
        {
            _animator.SetBool("IsWalking", false);
            _animator.SetFloat("LastInputX", _movementInput.x);
            _animator.SetFloat("LastInputY", _movementInput.y);
        }
        _movementInput = context.ReadValue<Vector2>();
        _animator.SetFloat("InputX", _movementInput.x);
        _animator.SetFloat("InputY", _movementInput.y);
    }
}
