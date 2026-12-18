using System;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float crouchSpeed = 1.2f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Jump and gravity")]
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpDelay = 0.2f; 

    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1.2f;

    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private Transform cameraTransform; 

    private CharacterController controller;
    private float verticalVelocity;
    private float standingHeight;
    private float jumpTimer = -1f;

    public float CurrentSpeed { get; private set; }
    public bool IsCrouching { get; private set; }
    public bool IsGrounded => controller.isGrounded;
    public float VerticalVelocity => verticalVelocity;

    public event Action JumpStarted;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
    }

    private void OnEnable()
    {
        input.JumpPressed += OnJumpPressed;
        input.CrouchPressed += OnCrouchPressed;
    }

    private void OnDisable()
    {
        input.JumpPressed -= OnJumpPressed;
        input.CrouchPressed -= OnCrouchPressed;
    }

    private void Update()
    {
        Vector3 moveDirection = GetMoveDirection();
        float targetSpeed = GetTargetSpeed();

        // TODO
        CurrentSpeed = targetSpeed * moveDirection.magnitude;

        RotateTowards(moveDirection);
        UpdateJumpPreparation();
        ApplyGravity();

        // TODO
        Vector3 moveTo = moveDirection * targetSpeed;
        moveTo.y = verticalVelocity;
        controller.Move(moveTo * Time.deltaTime);

    }

    private Vector3 GetMoveDirection()
    {
        //Sacar vector normalizado
        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0;
        cameraForward.Normalize();

        // Se tiene que hacer algo:
        Vector3 cameraRight = cameraTransform.right;
        cameraRight.y = 0;
		cameraRight.Normalize();

		Vector3 b = new Vector3(cameraForward.x + cameraRight.x, 0f, cameraForward.z + cameraRight.z);
        b.Normalize();

        Vector3 moveDirection = new Vector3(b.x * input.MoveInput.x, 0f, b.z * input.MoveInput.y);
        moveDirection.Normalize();

        return Vector3.ClampMagnitude(moveDirection, 1f);
    }

    private float GetTargetSpeed()
    {
        // TODO
        if (IsCrouching) return crouchSpeed;
        if (input.SprintHeld) return runSpeed;
        return walkSpeed;
    }

    private void RotateTowards(Vector3 direction)
    {
        // TODO

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed);

    }

    private void OnJumpPressed()
    {
		// TODO
		if (jumpTimer > 0 || !controller.isGrounded) return;
        jumpTimer = jumpDelay;
		JumpStarted?.Invoke();
	}

    private void UpdateJumpPreparation()
    {
        
        // TODO
        jumpTimer -= Time.deltaTime;
        if (jumpTimer < 0 && controller.isGrounded)
        {
            verticalVelocity = jumpHeight * -2 * gravity;
        }
        
    }

    private void ApplyGravity()
    {
        // TODO
        if (controller.isGrounded || verticalVelocity < -2)
        {
            verticalVelocity = -2;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
    }

    private void OnCrouchPressed()
    {
        // TODO
        if (!controller.isGrounded) return;

        IsCrouching = !IsCrouching;
        float newHeight = IsCrouching ? crouchHeight : standingHeight;
        controller.height = newHeight;
    }
}
