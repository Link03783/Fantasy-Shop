using UnityEngine;

public class PlayerLocomotionManager : CharacterLocomotionManager
{
    PlayerManager player;

    [HideInInspector] public float verticalMovement;
    [HideInInspector] public float horizontalMovement;
    [HideInInspector] public float moveAmount;

    [Header("Movement Settings")]
    private Vector3 moveDirection;
    private Vector3 targetRotationDirection;
    [SerializeField] float rotationSpeed = 15;
    [SerializeField] float walkingSpeed =2;
    [SerializeField] float runningSpeed=5;
    [SerializeField] float sprintingSpeed = 6.5f;
    [SerializeField] int sprintingStaminaCost = 2;
    

    [Header("Dodge")]
    private Vector3 rollDirection;
    [SerializeField] float dodgeStaminaCost = 10;

    [Header("Jump")]
    [SerializeField] float jumpStaminaCost = 10;
    [SerializeField] float jumpHeight = 2.5f;
    [SerializeField] float jumpForwardSpeed = 5;
    [SerializeField] float freeFallSpeed = 2;
    private Vector3 jumpDirection;

    protected override void Awake()
    {
        base.Awake();
        player = GetComponent<PlayerManager>();
    }
    protected override void Update()
    {
        base.Update();
        if (player.IsOwner)
        {
            player.characterNetworkManager.animatorVerticalParameter.Value = verticalMovement;
            player.characterNetworkManager.animatorHorizontalParameter.Value = horizontalMovement;
            player.characterNetworkManager.networkMoveAmount.Value = moveAmount;
        }
        else
        {
            verticalMovement =player.characterNetworkManager.animatorVerticalParameter.Value;
            horizontalMovement =player.characterNetworkManager.animatorHorizontalParameter.Value;
            moveAmount = player.characterNetworkManager.networkMoveAmount.Value;

            player.playerAnimatorManager.UpdateAnimatorMovementParameters(0, moveAmount, player.playerNetworkManager.isSprinting.Value);
        }
    }
    public void HandleAllMovement()
    { 
        HandleGroundedMovement();
        HandleRotation();
        HandleJumpingMovement();
        HandleFreeFallMovement();
    }
    private void GetVerticalAndHorizontalInputs()
    {
        verticalMovement = PlayerInputManager.instance.verticalInput;
        horizontalMovement = PlayerInputManager.instance.horizontalInput;
        moveAmount = PlayerInputManager.instance.moveAmount;
    }
    public void HandleGroundedMovement()
    {
        if (!player.canMove)  return; 

        GetVerticalAndHorizontalInputs();
                
        moveDirection = PlayerCamera.instance.transform.forward * verticalMovement;
        moveDirection= moveDirection + PlayerCamera.instance.transform.right * horizontalMovement;
        moveDirection.Normalize();
        moveDirection.y = 0;

        if (player.playerNetworkManager.isSprinting.Value)
        {
            player.characterController.Move(moveDirection * sprintingSpeed * Time.deltaTime);
        }
        else
        {
            if (PlayerInputManager.instance.moveAmount > 0.5f)
            {
                player.characterController.Move(moveDirection * runningSpeed * Time.deltaTime);
            }
            else if (PlayerInputManager.instance.moveAmount <= 0.5f)
            {
                player.characterController.Move(moveDirection * walkingSpeed * Time.deltaTime);
            }
        }
        
    }
    private void HandleJumpingMovement()
    {
        if (player.isJumping) {player.characterController.Move(jumpDirection*jumpForwardSpeed * Time.deltaTime); }
    }
    private void HandleFreeFallMovement()
    {
        if (!player.isGrounded)
        {
            Vector3 freeFallDirection;

            freeFallDirection = PlayerCamera.instance.transform.forward * PlayerInputManager.instance.verticalInput;
            freeFallDirection = freeFallDirection + PlayerCamera.instance.transform.right * PlayerInputManager.instance.horizontalInput;
            freeFallDirection.y = 0;

            player.characterController.Move(freeFallDirection * freeFallSpeed * Time.deltaTime);
        }
    }
    private void HandleRotation()
    {
        if (!player.canRotate)  return; 

        targetRotationDirection = Vector3.zero;
        targetRotationDirection = PlayerCamera.instance.cameraObject.transform.forward * verticalMovement;
        targetRotationDirection = targetRotationDirection + PlayerCamera.instance.cameraObject.transform.right * horizontalMovement;
        targetRotationDirection.Normalize();
        targetRotationDirection.y = 0;

        if(targetRotationDirection == Vector3.zero)
        {
            targetRotationDirection= transform.forward;
        }

        Quaternion newRotation = Quaternion.LookRotation(targetRotationDirection);
        Quaternion targetRotation = Quaternion.Slerp(transform.rotation, newRotation, rotationSpeed* Time.deltaTime);
        transform.rotation = targetRotation;
    }
    public void AttemptToPerformDodge()
    {
        if (player.isPerformingAction) { return; }
        if(player.playerNetworkManager.currentStamina.Value <= 0) { return; }
        if (PlayerInputManager.instance.moveAmount > 0) //moving -> roll
        {
            rollDirection = PlayerCamera.instance.cameraObject.transform.forward * PlayerInputManager.instance.verticalInput;
            rollDirection += PlayerCamera.instance.cameraObject.transform.right * PlayerInputManager.instance.horizontalInput;

            rollDirection.y = 0;
            rollDirection.Normalize();
            Quaternion playerRotation = Quaternion.LookRotation(rollDirection);
            player.transform.rotation = playerRotation;

            player.playerAnimatorManager.PlayTargetActionAnimation("Roll_Forward01", true, true);
        }
        else //Not moving -> Backstep
        {
            player.playerAnimatorManager.PlayTargetActionAnimation("Back_Step01", true, true);
        }
        player.playerNetworkManager.currentStamina.Value -= dodgeStaminaCost;
    }
    public void HandleSprintInput()
    {
        if (player.isPerformingAction)
        {
            player.playerNetworkManager.isSprinting.Value = false;

        }

        if(player.playerNetworkManager.currentStamina.Value <= 0)
        {
            player.playerNetworkManager.isSprinting.Value = false;
            return;
        }

        if (moveAmount >= 0.5)
        {
            player.playerNetworkManager.isSprinting.Value = true;
        }
        else
        {
            player.playerNetworkManager.isSprinting.Value = false;
        }

        if (player.playerNetworkManager.isSprinting.Value)
        {
            player.playerNetworkManager.currentStamina.Value -= sprintingStaminaCost * Time.deltaTime;
        }
    }
    public void AttemptToPerformJump()
    {
        if (player.isPerformingAction) { return; }
        if (player.playerNetworkManager.currentStamina.Value <= 0) { return; }

        if (player.isJumping) { return; }
        if (!player.isGrounded) { return; }

        if(player.playerNetworkManager.isSprinting.Value == true)
        {
            player.playerAnimatorManager.PlayTargetActionAnimation("Sprint_Jump_Start", false);
        }
        else
        {
            player.playerAnimatorManager.PlayTargetActionAnimation("Jump_Start", false); 
        }
        player.isJumping = true;

        player.playerNetworkManager.currentStamina.Value -= jumpStaminaCost;

        jumpDirection = PlayerCamera.instance.cameraObject.transform.forward * PlayerInputManager.instance.verticalInput;
        jumpDirection += PlayerCamera.instance.cameraObject.transform.right * PlayerInputManager.instance.horizontalInput;

        jumpDirection.y = 0;

        if (jumpDirection != Vector3.zero)
        {
            if (player.playerNetworkManager.isSprinting.Value) { jumpDirection *= 1.5f; }
            else if (PlayerInputManager.instance.moveAmount > 0.5) { jumpDirection *= 1f; }
            else if (PlayerInputManager.instance.moveAmount <= 0.5) { jumpDirection *= 0.5f; }
        }
        
    }
    public void ApplyJumpingVelocity()
    {
        yVelocity.y = Mathf.Sqrt(jumpHeight * -2 * gravityForce);
    }
}
