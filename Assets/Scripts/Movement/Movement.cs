using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] float speed = 4.5f;
    [SerializeField] float runSpeed = 8f;

    PlayerInput playerInput;
    InputAction moveAction;
    InputAction sprintAction;
    Animator animator;

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions.FindAction("Move");
        sprintAction = playerInput.actions.FindAction("Sprint");
        
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        movePlayer();
    }
    void movePlayer()
    {
        Vector2 direction = moveAction.ReadValue<Vector2>();
        Vector3 move = new Vector3(direction.x, 0, direction.y);

        bool isMoving = move.magnitude > 0.1f;
        bool isRunning = sprintAction.IsPressed() && isMoving;

        float currentSpeed = isRunning ? runSpeed : speed;

        transform.position += move * currentSpeed * Time.deltaTime;

        if (animator != null)
        {
            animator.SetFloat("Speed", move.magnitude);
            animator.SetBool("isRunning", isRunning);
        }

        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);


        }
    }
}