using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Gravity")]
    [SerializeField] private float gravity = -20f;

    private CharacterController _controller;
    private PlayerInputReader _input;
    private PlayerController _playerController;
    private Transform _cameraTransform;
    private Vector3 _velocity;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _input = GetComponent<PlayerInputReader>();
        _playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        _cameraTransform = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        HandleGravity();
        HandleMovement();
    }

    private void HandleGravity()
    {
        if (_controller.isGrounded && _velocity.y < 0)
            _velocity.y = -2f;

        _velocity.y += gravity * Time.deltaTime;
        _controller.Move(new Vector3(0, _velocity.y, 0) * Time.deltaTime);
    }

    private void HandleMovement()
    {
        // Если State Machine сама управляет движением (ролл и т. п.) — пропускаем
        if (_playerController != null
            && _playerController.StateMachine.CurrentState is DodgeState)
            return;

        Vector2 input = _input.MoveInput;
        Vector3 move = new Vector3(input.x, 0, input.y);
        move = _cameraTransform.forward * move.z + _cameraTransform.right * move.x;
        move.y = 0;

        if (move.sqrMagnitude > 0.01f)
        {
            float speed = _input.SprintHeld ? runSpeed : walkSpeed;
            _controller.Move(move.normalized * speed * Time.deltaTime);

            Quaternion targetRot = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// Прямое перемещение в обход обычной логики ходьбы.
    /// Используется роллом, откидыванием, рывком и т. п.
    /// </summary>
    public void MoveBy(Vector3 velocity, float dt)
    {
        _controller.Move(velocity * dt);
    }
}