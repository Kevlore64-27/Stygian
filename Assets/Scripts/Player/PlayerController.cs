using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.VisualScripting.Member;

[RequireComponent(typeof(SaveableEntity))]
public class PlayerController : MonoBehaviour, ISaveable
{
    static PlayerController instance;
    public static PlayerController Instance
    {
        get
        {
            if (instance == null) instance = FindAnyObjectByType<PlayerController>();
            return instance;
        }
    }


    [Header("References")]
    [SerializeField] public CharacterController characterController;
    [SerializeField] private Camera cam;
    [SerializeField] public PlayerInputHandler playerInputHandler;
    [SerializeField] private TMP_Text hoverText;
    [SerializeField] private AudioDetectionSource playerDetectionSource;
    [SerializeField] public SpellBook playerSpellBook;

    [Header("Resistances")]
    [SerializeField] public float health;
    [SerializeField] private float maxHealth;
    [SerializeField] public int markResist = -1;
    public bool isMarked; 
    [SerializeField] public int silenceResist = -1;
    public bool isSilenced;


    [Header("Detection Parameters")]
    [SerializeField] float walkDetectionVolume;
    [SerializeField] float crouchDetectionVolume;
    [SerializeField] float sprintDetectionVolume;
    [SerializeField] GameObject footstepAudioPrefab;

    [Header("Movement Parameters")]
    [SerializeField] private float walkSpeed = 3.0f;
    [SerializeField] private float sprintMultiplier = 1.5f;

    [Header("Controller Look Parameters")]
    [SerializeField] public bool twinStickMode = false;
    [SerializeField] private float controllerSensitivity = 0.1f;

    [Header("Jump Parameters")]
    [SerializeField] private float jumpForce = 5.0f;
    [SerializeField] private float gravityMultiplier = 1.0f;

    [Header("Crouch Parameters")]
    [SerializeField] private float crouchHeight = 1.0f;
    [SerializeField] private float crouchTransitionSpeed = 10.0f;
    [SerializeField] private float crouchSpeedMultiplier = 0.5f;

    [Header("Interact Parameters")]
    [SerializeField] private float interactDistance = 3.0f;
    [SerializeField] private LayerMask interactLayer;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip footStepSfx;

    [Header("Audio Parameters")]
    [SerializeField] private float walkStepDelay = 0.6f;
    [SerializeField] private float sprintStepDelay = 0.3f;
    [SerializeField] private float crouchStepDelay = 0.9f;

    [Header("Hover Parameters")]
    [SerializeField] private float hoverDistance = 3.0f;
    [SerializeField] private LayerMask hoverLayer;

    [Header("Dialogue Parameters")]
    [SerializeField] GameObject dialogueBox;

    private bool isSprinting = false;
    private bool isCrouching = false;

    private Vector3 currentMovement;
    private float currentSpeed; 
    private float currentDetectionVolume;
    public Vector3 PlayerVelocity { get; private set; }

    private float verticalRotation;

    private float standingHeight;
    private float currentHeight;
    private float targetHeight;


    private Vector3 initCamPos;

    public bool rotationLock = false;
    [SerializeField] GameObject rotationLockTarget;

    private Vector3 lastPos;
    private Coroutine footstepCoroutine;

    //private float mouseXRotation => playerInputHandler.RotationInput.x * mouseSensitivity;
    //private float mouseYRotation => playerInputHandler.RotationInput.y * mouseSensitivity;
    public float controllerXmovement => playerInputHandler.RotationInput.x * controllerSensitivity;
    public float controllerYmovement => playerInputHandler.RotationInput.y * controllerSensitivity;

    #region Initialization

    private void Awake()
    {
        if (hoverText != null)
        {
            hoverText.text = null;
        }

        health = maxHealth;
        currentDetectionVolume = walkDetectionVolume;

    }
    private void Start()
    {
        if (instance == null)
            instance = this;
        Initialize();
    }

    private void Initialize()
    {
        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
        standingHeight = currentHeight = characterController.height;
        targetHeight = standingHeight;
        initCamPos = cam.transform.localPosition; 
        
        if (footstepCoroutine != null)
        {
            StopCoroutine(footstepCoroutine);
            footstepCoroutine = null;
        }
        footstepCoroutine = StartCoroutine(PlayFootSteps());
    }

    #endregion

    #region Spell Interaction

    private void HandleSpellBook()
    {
        if (playerInputHandler.PageNextTriggered)
        {
            playerSpellBook.SelectNextSpell();
            playerInputHandler.PageNextTriggered = false;
        }

        if (playerInputHandler.PagePrevTriggered)
        {
            playerSpellBook.SelectPreviousSpell();
            playerInputHandler.PagePrevTriggered = false;
        }

        if (playerInputHandler.CastTriggered)
        {
            if (playerSpellBook.CheckCooldown())
                return;

            playerSpellBook.CastSelectedSpell(gameObject.transform);
            playerInputHandler.CastTriggered = false;
        }
    }

    public virtual IEnumerator BecomeMarked(int markPower, float markDur)
    {
        if (markPower >= markResist)
        {
            //apply the marked condition for x duration
            isMarked = true;

            yield return new WaitForSeconds(markDur);
        }
        else
        {
            yield return null;
        }
        isMarked = false;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        isMarked = false;
    }

    public bool RegainHealth(float healthToAdd)
    {
        if (health == maxHealth)
            return false;
        
        Debug.Log("Healing " + gameObject.name + " by " + healthToAdd);
        health = Mathf.Clamp(health + healthToAdd, 0, maxHealth);

        //TODO: Add health Hud element update

        return true;
    }

    #endregion

    #region Updates

    private void Update()
    {
        UpdateHoverText();
        HandleInteract();
        HandleCrouch();
        HandleSpellBook();
    }

    private void FixedUpdate()
    {
        PlayerVelocity = (transform.position - lastPos) / Time.deltaTime;
        lastPos = transform.position;

        HandleMovement();
    }

    private void LateUpdate()
    {
        HandleRotation();
    }

    private void UpdateHoverText()
    {
        if (cam == null || hoverText == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, hoverDistance, hoverLayer))
        {
            // TODO: handle hoverables here
            hoverText.text = hit.collider.gameObject.name;
        }
        else
            hoverText.text = "";

    }

    #endregion

    #region Movement

    private void HandleJumping()
    {
        if (characterController.isGrounded)
        {
            currentMovement.y = -0.5f;
            if(playerInputHandler.JumpTriggered && !isCrouching)
            {
                playerInputHandler.JumpTriggered = false;
                currentMovement.y = jumpForce;
            }
        }
        else
        {
            currentMovement.y += Physics.gravity.y * gravityMultiplier * Time.deltaTime;
        }
    }

    private void HandleCrouch()
    {
        if (playerInputHandler.CrouchTriggered && !isSprinting)
        {
            isCrouching = true;
            targetHeight = crouchHeight;
        }
        else
        {
            isCrouching = false;
            var rayCastPos = transform.position + new Vector3(0.0f, currentHeight / 2, 0.0f);
            var rayCastDist = 0.2f;

            if (Physics.Raycast(rayCastPos, Vector3.up, out RaycastHit hit, rayCastDist))
            {
                var distToCeiling = hit.point.y - rayCastPos.y;
                targetHeight = Mathf.Max(currentHeight + distToCeiling - 0.1f, crouchHeight);
            }
            else
            {
                targetHeight = standingHeight;
            }
        }

        currentHeight = Mathf.Lerp(currentHeight, targetHeight, crouchTransitionSpeed * Time.deltaTime);

        var halfHeight = new Vector3(0.0f, (standingHeight - currentHeight) / 2, 0.0f);
        var newCamPos = initCamPos - halfHeight;

        cam.transform.localPosition = newCamPos;
        characterController.height = currentHeight;
    }

    private void HandleMovement()
    {
        if (playerInputHandler.SprintTriggered && !isCrouching)
        {
            isSprinting = true;
            currentSpeed = walkSpeed * sprintMultiplier;
            currentDetectionVolume = sprintDetectionVolume;
        }
        else if (playerInputHandler.CrouchTriggered && !isSprinting)
        {
            currentSpeed = walkSpeed * crouchSpeedMultiplier;
            currentDetectionVolume = crouchDetectionVolume;
        }
        else
        {
            isSprinting = false;
            currentSpeed = walkSpeed;
            currentDetectionVolume = walkDetectionVolume;
        }

        /*
        var worldDir = CalculateWorldDirection();
        currentMovement.x = worldDir.x * currentSpeed;
        currentMovement.z = worldDir.z * currentSpeed;
        */

        currentMovement.x = playerInputHandler.MovementInput.x * currentSpeed;
        currentMovement.z = playerInputHandler.MovementInput.y * currentSpeed;
        HandleJumping();
        characterController.Move(currentMovement * Time.deltaTime);
    }

    private void ApplyHorizontalRotation(float rotationAmount)
    {
        transform.Rotate(0.0f, rotationAmount, 0.0f);
    }

    private void ApplyVerticalRotation(float rotationAmount)
    {
        //verticalRotation = Mathf.Clamp(verticalRotation - rotationAmount, -upDownLookRange, upDownLookRange);
        //cam.transform.localRotation = Quaternion.Euler(verticalRotation, 0.0f, 0.0f);
    }

    private void HandleRotation()
    {
        if (!rotationLock)
        {

            
            //ApplyHorizontalRotation(mouseXRotation);
            //ApplyVerticalRotation(mouseYRotation);
            
        }
        else
        {
            transform.LookAt(rotationLockTarget.transform.position);
        }
    }

    private Vector3 CalculateWorldDirection()
    {
        var inputDir = new Vector3(playerInputHandler.MovementInput.x, 0.0f, playerInputHandler.MovementInput.y);
        var worldDirection = transform.TransformDirection(inputDir);

        return worldDirection.normalized;
    }

    private IEnumerator PlayFootSteps()
    {
        while (true)
        {
            if (playerInputHandler.MovementInput.magnitude > 0.1f)
            {

                AISensorManager.Instance.OnSoundEmitted(gameObject, transform.position, EHeardSoundCategory.FootStep, currentDetectionVolume);

                if (isSprinting)
                {
                    yield return new WaitForSeconds(sprintStepDelay);
                }
                else if (isCrouching)
                {
                    yield return new WaitForSeconds(crouchStepDelay);
                }
                else
                {
                    yield return new WaitForSeconds(walkStepDelay);
                }
            }
            else
                yield return new WaitForSeconds(1f);
        }
    }

    #endregion

    #region Interaction

    private void HandleInteract()
    {
        if (playerInputHandler.InteractTriggered)
        {
            playerInputHandler.InteractTriggered = false;

            var ray = new Ray(cam.transform.position, cam.transform.forward);
            if(Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            {
                // TODO: Handle interactions here
            }
        }
    }

    #endregion

    #region Saving

    public object CaptureState()
    {
        return new SaveData
        {
            health_Save = health,
            maxHealth_Save = maxHealth,

            //isSilenced_Save = isSilenced,

            currentDetectionVolume_Save = currentDetectionVolume,

            posX_Save = gameObject.transform.position.x,
            posY_Save = gameObject.transform.position.y,
            posZ_Save = gameObject.transform.position.z,

            rotX_Save = gameObject.transform.rotation.x,
            rotY_Save = gameObject.transform.rotation.y,
            rotZ_Save = gameObject.transform.rotation.z,
            rotW_Save = gameObject.transform.rotation.w

        };

    }

    public void RestoreState(object state)
    {
        var saveData = (SaveData)state;

        health = saveData.health_Save;
        maxHealth = saveData.maxHealth_Save;

       //isSilenced = saveData.isSilenced_Save;

        currentDetectionVolume = saveData.currentDetectionVolume_Save;

        characterController.enabled = false;
        gameObject.transform.position = new Vector3(saveData.posX_Save, saveData.posY_Save, saveData.posZ_Save);
        gameObject.transform.rotation = new Quaternion(saveData.rotX_Save, saveData.rotY_Save, saveData.rotZ_Save, saveData.rotW_Save);
        characterController.enabled = true;
    }

    [Serializable]
    struct SaveData
    {
        public float health_Save;
        public float maxHealth_Save;

        //public bool isSilenced_Save;

        public float currentDetectionVolume_Save;

        public float posX_Save, posY_Save, posZ_Save;
        public float rotX_Save, rotY_Save, rotZ_Save, rotW_Save;
    }

#endregion
}
