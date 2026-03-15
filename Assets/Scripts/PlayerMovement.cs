using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    [SerializeField] private float gravity = -9.81f;

    private CharacterController controller;
    private PlayerControls inputActions;
    private Vector3 velocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputActions = new PlayerControls();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update()
    {
        HandleMovement();
        ApplyGravity();
    }

    private void HandleMovement()
    {
        // 读取输入 (Vector2: x=左右，y=前后)
        Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        
        // 将输入转换为世界坐标方向
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        
        // 应用移动
        controller.Move(move * moveSpeed * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        // 简单的重力处理，确保玩家贴地
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // 轻微向下力，防止漂浮
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);
    }
}