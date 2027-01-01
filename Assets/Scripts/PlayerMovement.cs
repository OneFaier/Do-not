using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform cameraTransform;

    [Header("Déplacement Sol & Air")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float groundAcceleration = 15f;
    [Range(0f, 10f)]
    [SerializeField] private float airControl = 0.3f;

    [Header("Gravité du joueur")]
    [Tooltip("1 = normale. Active uniquement hors escalade.")]
    [Min(0f)]
    [SerializeField] private float gravityMultiplier = 1.5f;

    [Header("Détection Sol")]
    [SerializeField] private float groundCheckDistance = 1.1f;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private float coyoteTime = 0.2f;

    [Header("Caméra")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxPitch = 85f;

    [Header("Contrôle aérien du vault")]
    [Tooltip("Durée pendant laquelle la direction de l'éjection est protégée du contrôle aérien.")]
    [Min(0f)]
    [SerializeField] private float vaultBoostDuration = 0.3f;

    [Header("Rebond des surfaces")]
    [Tooltip("Durée pendant laquelle ZQSD ne remplace pas la vitesse du rebond.")]
    [Min(0f)]
    [SerializeField] private float bounceControlDelay = 0.25f;

    private PlayerClimbingControler climbing;

    private float cameraPitch;
    private bool isGrounded;
    private MovingPlatform groundPlatform;
    private bool isAscendingFromJump;
    private float coyoteTimeCounter;

    private float vaultBoostRemaining;

    private float bounceTimer;

    private bool IsClimbing
    {
        get
        {
            return climbing != null
                ? climbing.IsClimbing
                : !rb.useGravity;
        }
    }

    private void Start()
    {
        if (!rb)
            rb = GetComponent<Rigidbody>();

        climbing = GetComponent<PlayerClimbingControler>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleMouseLook();

        if (isGrounded && !IsClimbing && bounceTimer <= 0f)
            coyoteTimeCounter = coyoteTime;
        else
            coyoteTimeCounter = Mathf.Max(0f, coyoteTimeCounter - Time.deltaTime);

        if ((isGrounded || coyoteTimeCounter > 0f)
            && Input.GetButtonDown("Jump")
            && !IsClimbing
            && rb.useGravity
            && bounceTimer <= 0f)
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        CheckGrounded();
        HandleMovement();
        ApplyExtraGravity();

        if (bounceTimer > 0f)
        {
            bounceTimer = Mathf.Max(
                0f,
                bounceTimer - Time.fixedDeltaTime);
        }
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxPitch, maxPitch);

        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private Vector3 GetInputDirection()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        return (transform.right * moveX + transform.forward * moveZ).normalized;
    }

    private void HandleMovement()
    {
        if (IsClimbing || !rb.useGravity)
        {
            CancelVaultBoost();
            return;
        }

        if (bounceTimer > 0f)
            return;

        if (isGrounded)
            CancelVaultBoost();
        else if (vaultBoostRemaining > 0f)
        {
            vaultBoostRemaining = Mathf.Max(0f, vaultBoostRemaining - Time.fixedDeltaTime);
            return;
        }

        Vector3 inputDir = GetInputDirection();
        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);

        Vector3 finalHorizontalVelocity;

        if (isGrounded)
        {
            // Freiner et marcher dans le référentiel du plateau.
            if (groundPlatform)
                horizontalVelocity -= Vector3.ProjectOnPlane(groundPlatform.PreviousVelocity, Vector3.up);

            Vector3 targetVelocity = inputDir * moveSpeed;

            finalHorizontalVelocity = Vector3.Lerp(
                horizontalVelocity,
                targetVelocity,
                groundAcceleration * Time.fixedDeltaTime);

            if (groundPlatform)
                finalHorizontalVelocity += Vector3.ProjectOnPlane(groundPlatform.Velocity, Vector3.up);
        }
        else
        {
            // --- EN L'AIR : Réorientation (Steering) sans accélération infinie ---
            if (inputDir.magnitude > 0.1f)
            {
                float currentMag = horizontalVelocity.magnitude;
                // Si la vitesse actuelle est supérieure à moveSpeed (ex: après un swing), 
                // on la conserve comme référence pour ne pas l'écraser ni l'amplifier.
                float targetMag = Mathf.Max(moveSpeed, currentMag);
                Vector3 targetVelocity = inputDir * targetMag;

                horizontalVelocity = Vector3.Lerp(
                    horizontalVelocity,
                    targetVelocity,
                    airControl * Time.fixedDeltaTime);
            }

            finalHorizontalVelocity = horizontalVelocity;
        }

        rb.linearVelocity = new Vector3(
            finalHorizontalVelocity.x,
            currentVelocity.y,
            finalHorizontalVelocity.z);
    }

    private void ApplyExtraGravity()
    {
        if (IsClimbing || !rb.useGravity)
            return;

        Vector3 extraGravity =
            Physics.gravity
            * (Mathf.Max(0f, gravityMultiplier) - 1f);

        rb.AddForce(extraGravity, ForceMode.Acceleration);
    }

    public void ApplyVaultImpulse(Vector3 impulse, float momentumRetention = 1f)
    {
        if (!rb)
            rb = GetComponent<Rigidbody>();

        bounceTimer = 0f;

        Vector3 vaultVelocity = impulse / rb.mass;
        momentumRetention = Mathf.Clamp01(momentumRetention);

        vaultBoostRemaining = Mathf.Max(0f, vaultBoostDuration);
        Vector3 currentVel = rb.linearVelocity;
        Vector3 velocity = new Vector3(
            currentVel.x * momentumRetention + vaultVelocity.x,
            vaultVelocity.y,
            currentVel.z * momentumRetention + vaultVelocity.z);

        rb.linearVelocity = velocity;
        isGrounded = false;
        isAscendingFromJump = vaultVelocity.y > 0f;

        coyoteTimeCounter = 0f;
    }

    public void CancelVaultBoost()
    {
        vaultBoostRemaining = 0f;
    }

    public void NotifyGrabbed()
    {
        CancelVaultBoost();
        bounceTimer = 0f;
        coyoteTimeCounter = 0f;
    }

    private void CheckGrounded()
    {
        groundPlatform = null;
        // Le détecteur peut encore voir le sol alors que le joueur vient de décoller.
        if (isAscendingFromJump && rb.linearVelocity.y > 0f)
        {
            isGrounded = false;
            return;
        }

        isAscendingFromJump = false;
        isGrounded = Physics.SphereCast(
            transform.position,
            groundCheckRadius,
            Vector3.down,
            out RaycastHit groundHit,
            groundCheckDistance);

        if (isGrounded && groundHit.normal.y > 0.6f && groundHit.rigidbody &&
            groundHit.rigidbody.isKinematic)
        {
            MovingPlatform platform = groundHit.rigidbody.GetComponentInParent<MovingPlatform>();
            if (platform && platform.isActiveAndEnabled && platform.Body == groundHit.rigidbody)
                groundPlatform = platform;
        }
    }

    private void Jump()
    {
        isGrounded = false;
        isAscendingFromJump = jumpForce > 0f;
        coyoteTimeCounter = 0f;
        rb.linearVelocity = new Vector3(
            rb.linearVelocity.x,
            jumpForce,
            rb.linearVelocity.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        ClimbableSurface surface =
            collision.collider.GetComponentInParent<ClimbableSurface>();

        if (surface == null)
            return;

        SurfaceTypeSO type = surface.SurfaceType;

        if (type == null || !type.hasBounce)
            return;

        if (collision.contactCount == 0)
            return;

        if (climbing)
            climbing.ReleaseForBounce();

        CancelVaultBoost();

        Vector3 contactNormal = collision.GetContact(0).normal;

        rb.useGravity = true;
        rb.linearVelocity = Vector3.zero;

        rb.AddForce(
            contactNormal * Mathf.Max(0f, type.bounceForce),
            ForceMode.Impulse);

        bounceTimer = Mathf.Max(0f, bounceControlDelay);
        coyoteTimeCounter = 0f;
        isGrounded = false;
    }
}
