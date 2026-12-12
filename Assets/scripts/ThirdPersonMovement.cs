using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 2f;

    public float runSpeed = 5f;

    public float turnSpeed = 10f;

    public float gravity = -20f;

    public Key runKey = Key.LeftShift;

    [Header("Jump")]
    public Key jumpKey = Key.Space;

    public float jumpHeight = 1.2f;

    public string groundedParameter = "IsGrounded";

    public float airborneDelay = 0.15f;

    [Header("Crouch")]
    public Key crouchKey = Key.LeftCtrl;

    public float crouchSpeed = 1.2f;

    public float crouchHeight = 1.2f;

    public string crouchParameter = "IsCrouching";

    [Header("Animation")]
    public Animator animator;

    public string speedParameter = "Speed";

    private CharacterController controller;
    private Transform cameraTransform;
    private float verticalVelocity;
    private float airTime;
    private int speedHash;
    private int crouchHash;
    private int groundedHash;

    private float standingHeight;
    private Vector3 standingCenter;
    private bool isCrouching;
    private bool animatorHasCrouchParameter;
    private bool animatorHasGroundedParameter;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        speedHash = Animator.StringToHash(speedParameter);
        crouchHash = Animator.StringToHash(crouchParameter);
        groundedHash = Animator.StringToHash(groundedParameter);

        standingHeight = controller.height;
        standingCenter = controller.center;
        crouchHeight = Mathf.Clamp(crouchHeight, controller.radius * 2f, standingHeight);

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null)
        {
            Debug.LogWarning("ThirdPersonMovement: no Animator found on " + name +
                             ", so animations will not play.", this);
        }
        else
        {

            animator.applyRootMotion = false;

            if (animator.runtimeAnimatorController == null)
            {
                Debug.LogWarning("ThirdPersonMovement: the Animator on " + animator.name +
                                 "has no controller assigned.", animator);
            }
            else
            {
                animatorHasCrouchParameter = HasParameter(crouchHash);
                animatorHasGroundedParameter = HasParameter(groundedHash);

            }
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        if (cameraTransform == null) return;

        if (keyboard[crouchKey].wasPressedThisFrame)
        {
            if (!isCrouching)
            {
                SetCrouch(true);
            }
            else if (CanStandUp())
            {
                SetCrouch(false);
            }
        }

        float horizontal = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                         - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
        float vertical = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
                       - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
        Vector3 input = Vector3.ClampMagnitude(new Vector3(horizontal, 0f, vertical), 1f);

        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();
        Vector3 cameraRight = cameraTransform.right;
        cameraRight.y = 0f;
        cameraRight.Normalize();
        Vector3 moveDirection = cameraForward * input.z + cameraRight * input.x;

        bool attacking = IsAttacking();
        if (attacking) moveDirection = Vector3.zero;

        bool isMoving = moveDirection.sqrMagnitude > 0.001f;
        bool isRunning = !isCrouching && keyboard[runKey].isPressed;

        float moveSpeed;
        if (isCrouching) moveSpeed = crouchSpeed;
        else if (isRunning) moveSpeed = runSpeed;
        else moveSpeed = walkSpeed;

        float targetSpeed = isMoving ? moveSpeed : 0f;

        if (isMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        bool grounded = controller.isGrounded;

        if (grounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (grounded && !isCrouching && !attacking && keyboard[jumpKey].wasPressedThisFrame)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            airTime = airborneDelay;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = moveDirection * targetSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if (animator != null)
        {
            if (!string.IsNullOrEmpty(speedParameter))
            {
                animator.SetFloat(speedHash, targetSpeed, 0.1f, Time.deltaTime);
            }

            if (animatorHasCrouchParameter)
            {
                animator.SetBool(crouchHash, isCrouching);
            }

            if (animatorHasGroundedParameter)
            {

                if (controller.isGrounded) airTime = 0f;
                else airTime += Time.deltaTime;

                animator.SetBool(groundedHash, airTime < airborneDelay);
            }
        }
    }

    private bool IsAttacking()
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;

        return animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack")
            || animator.GetNextAnimatorStateInfo(0).IsTag("Attack");
    }

    private void SetCrouch(bool crouch)
    {
        isCrouching = crouch;

        float newHeight = crouch ? crouchHeight : standingHeight;
        float bottom = standingCenter.y - standingHeight * 0.5f;

        controller.height = newHeight;
        controller.center = new Vector3(standingCenter.x, bottom + newHeight * 0.5f, standingCenter.z);
    }

    private bool CanStandUp()
    {
        float radius = controller.radius;
        float extraHeight = standingHeight - controller.height;
        if (extraHeight <= 0.001f) return true;

        Vector3 origin = transform.TransformPoint(controller.center)
                       + Vector3.up * (controller.height * 0.5f - radius);

        return !Physics.SphereCast(origin, radius * 0.95f, Vector3.up, out _, extraHeight,
                                   ~0, QueryTriggerInteraction.Ignore);
    }

    private bool HasParameter(int hash)
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.nameHash == hash) return true;
        }
        return false;
    }
}
