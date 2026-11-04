using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private Animator animator;

    [Header("Modelo")]
    [SerializeField] private Transform modelTransform;

    [Header("Carriles")]
    private float[] lanes = { -4f, 0f, 4f };
    private int currentLane = 1;

    [Header("Movimiento")]
    public float forwardSpeed = 8f;
    public float laneSpeed = 8f;
    public float maxSpeed = 30f;

    [Header("Salto")]
    public float jumpForce = 15f;
    public float gravity = -25f;

    private float verticalVelocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (GameManager.instance != null &&
            !GameManager.instance.juegoIniciado)
        {
            return;
        }

        CheckLaneInput();
        HandleJump();
        MovePlayer();
        UpdateAnimations();

        if (forwardSpeed < maxSpeed)
        {
            forwardSpeed += 0.2f * Time.deltaTime;
        }
    }

    void CheckLaneInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (currentLane > 0)
            {
                currentLane--;
            }
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentLane < 2)
            {
                currentLane++;
            }
        }
    }

    void HandleJump()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded)
        {
            verticalVelocity = jumpForce;

            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }
        }

        verticalVelocity += gravity * Time.deltaTime;
    }

    void MovePlayer()
    {
        float targetX = lanes[currentLane];
        float distance = targetX - transform.position.x;

        Vector3 lateralMovement =
            transform.right * distance * laneSpeed;

        Vector3 forwardMovement =
            transform.forward * forwardSpeed;

        Vector3 verticalMovement =
            transform.up * verticalVelocity;

        Vector3 finalMove =
            lateralMovement +
            forwardMovement +
            verticalMovement;

        controller.Move(finalMove * Time.deltaTime);

        if (modelTransform != null)
        {
            modelTransform.forward = transform.forward;
        }
    }

    void UpdateAnimations()
    {
        if (animator == null)
            return;

        bool isRunning = true;

        animator.SetBool("IsMoving", isRunning);
        animator.SetBool("IsRunning", isRunning);
        animator.SetBool("IsGrounded", controller.isGrounded);
        animator.SetFloat("VerticalVelocity", verticalVelocity);
    }
}