using System.Collections;
using UnityEngine;

public enum MovementType
{
    Default, Crouch, Dash, Slide, Climb, Grapple
}

public class FirstPersonController : MonoBehaviour
{
    #region Variables serializadas
    [Header("General Stats")]
    [SerializeField] private float moveSpeed = 4;
    [SerializeField] private float acceleration = 10;
    [SerializeField] private float aerialAcceleration = 2;
    [SerializeField] private float rotationSpeed = 4;
    [SerializeField] private float jumpForce = 4;
    [SerializeField] MovementType movementType;

    [Header("Dash Stats")]
    [SerializeField] private float dashForce = 10;
    [SerializeField] private float dashDuration = 10;
    [SerializeField] private float dashCooldown = 10;
    [SerializeField] private float afterDashForce = 5;

    [Header("Climb Stats")]
    [SerializeField] private float climbSpeed = 0.2f;

    [Header("Grapple Stats")]
    [SerializeField] private Vector3 endPointOffset;
    [SerializeField] private float grappleImpulseForceHorizontal = 500;
    [SerializeField] private float grappleImpulseForceVertical = 20;
    [SerializeField] private float grappleDuration = 0.2f;

    [Header("Slide And Crouch Stats")]
    [SerializeField] private float crouchSpeedModifier = 0.5f;
    [SerializeField] private float crouchPivotDisplacement = 0.6f;
    [SerializeField] private float slideForce = 2;
    [SerializeField] private float slideMaxTime = 0.2f;
    [SerializeField] private float crouchTransitionSpeed = 0.1f;
    [SerializeField] private Collider defaultCollider, crouchCollider;

    [Header("Refs")]
    [SerializeField] private Transform pivot;
    [SerializeField] private GameObject grapplingHook;
    #endregion

    #region Variables privadas
    private Rigidbody rb;
    private GroundChecker gc;
    private LedgeClimber ledgeClimber;
    private CapsuleCollider col;
    private float pivotRotationX;
    private bool canDash = true;
    private float speedModifier = 1;
    private CeilingChecker ceilingChecker;
    private float defaultPivotHeight;
    #endregion

    #region Variables publicas
    [HideInInspector] public bool isDead;
    [HideInInspector] public Vector3 input;
    #endregion

    #region Métodos por defecto
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        gc = GetComponent<GroundChecker>();
        ledgeClimber = GetComponent<LedgeClimber>();
        col = GetComponent<CapsuleCollider>();
        ceilingChecker = GetComponent<CeilingChecker>();
        defaultPivotHeight = pivot.localPosition.y;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        if (movementType == MovementType.Climb || movementType == MovementType.Grapple || isDead) return;

        input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized; // Capturar input WASD
        input = transform.TransformDirection(input); // Transformar el vector de input para que sea relativo al jugador

        transform.Rotate(new Vector3(0, Input.GetAxisRaw("Mouse X") * rotationSpeed, 0)); // Rotacion en Y (movimiento horizontal del raton)

        pivotRotationX -= Input.GetAxisRaw("Mouse Y") * rotationSpeed; // Guardar rotacion en X (movimiento vertical del raton) en una variable
        pivotRotationX = Mathf.Clamp(pivotRotationX, -90, 90); // Limitar rotacion en X
        pivot.localEulerAngles = new Vector3(pivotRotationX, 0, 0); // Aplicar la rotacion en el eje X

        if (Input.GetButtonDown("Jump") && gc.isGrounded) // Salto
        {
            if (movementType == MovementType.Default)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            }
            else if (movementType == MovementType.Crouch || movementType == MovementType.Slide)
            {
                CrouchAndSlide();
            }
        }

        if (Input.GetButtonDown("Dash") && canDash) // Dash
        {
            if (movementType == MovementType.Crouch || movementType == MovementType.Slide) CrouchAndSlide();
            Dash();
        }

        if (Input.GetButtonDown("Crouch")) // Crouch
        {
            CrouchAndSlide();
        }

        if (Input.GetButtonDown("GrapplingHook")) // Grappling Hook
        {
            grapplingHook.SetActive(true);
        }
    }

    private void FixedUpdate()
    {
        if (movementType == MovementType.Dash || movementType == MovementType.Slide) return;

        // Calcular la velocidad maxima a la que queremos llegar
        Vector3 desiredVelocity = input.normalized * moveSpeed * speedModifier;
        // Calcular la velocidad actual, ignorando eje y
        Vector3 currentVelocity = rb.linearVelocity;
        currentVelocity.y = 0;
        // Calcular la diferencia entre el maximo de velocidad y la que ya tiene
        Vector3 velocityDifference = desiredVelocity - currentVelocity;

        if (gc.isGrounded)
        {
            rb.AddForce(velocityDifference * acceleration, ForceMode.Acceleration);
        }
        else
        {
            rb.AddForce(velocityDifference * aerialAcceleration, ForceMode.Acceleration);
        }
    }
    #endregion

    #region Métodos personalizados
    void Dash()
    {
        rb.linearVelocity = Vector3.zero;
        movementType = MovementType.Dash;
        ChangeSpeedModifier();
        canDash = false;
        rb.useGravity = false;
        Vector3 dashDirection = transform.forward; // Por defecto Dashea hacia delante

        if (input.sqrMagnitude > 0.001f) // Dashea en la direccion de movimiento del personaje
        {
            dashDirection = input;
        }

        rb.AddForce(dashDirection * dashForce, ForceMode.VelocityChange);

        StartCoroutine(IsDashingCrt(dashDirection));
    }

    void CrouchAndSlide()
    {
        LeanTween.cancel(gameObject);
        if ((movementType == MovementType.Crouch || movementType == MovementType.Slide) && !ceilingChecker.hasCeiling) // Ponerse de pie
        {
            movementType = MovementType.Default;
            defaultCollider.enabled = true;
            crouchCollider.enabled = false;
            pivot.LeanMoveLocalY(defaultPivotHeight, crouchTransitionSpeed).setEaseOutBack();
            ChangeSpeedModifier();
        }
        else if (movementType == MovementType.Default && input.sqrMagnitude > 0.001f) // Deslizarse por el suelo (si te estas moviendo)
        {
            Crouch(MovementType.Slide);
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(input * slideForce, ForceMode.VelocityChange);

            Coroutine slidingCoroutine = null;
            if (slidingCoroutine != null)
            {
                StopCoroutine(slidingCoroutine);
                slidingCoroutine = null;
            }
            slidingCoroutine = StartCoroutine(SlidingTimeCrt());
        }
        else if (movementType == MovementType.Default) // Agacharse (si estas quieto)
        {
            Crouch(MovementType.Crouch);
        }
    }

    void Crouch(MovementType movType)
    {
        movementType = movType;
        defaultCollider.enabled = false;
        crouchCollider.enabled = true;
        pivot.LeanMoveLocalY(defaultPivotHeight - crouchPivotDisplacement, crouchTransitionSpeed).setEaseOutBack();
        ChangeSpeedModifier();
    }

    void ChangeSpeedModifier() // Cambiar el modificador de velocidad
    {
        switch (movementType)
        {
            case MovementType.Default:
                speedModifier = 1;
                break;
            case MovementType.Crouch:
                speedModifier = crouchSpeedModifier;
                break;
            case MovementType.Dash:
                speedModifier = 1;
                break;
            case MovementType.Slide:
                speedModifier = crouchSpeedModifier;
                break;
            default:
                break;
        }
    }

    public void Climb(Vector3 climbPoint)
    {
        if (movementType == MovementType.Climb) return;

        movementType = MovementType.Climb;
        input = Vector3.zero;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;

        LeanTween.cancel(gameObject);
        transform.LeanMove(climbPoint, climbSpeed).setEaseInCubic().setOnComplete(EndClimb);
    }

    void EndClimb()
    {
        movementType = MovementType.Default;
        rb.useGravity = true;
    }

    public void Grapple(Transform grapplePoint)
    {
        if (movementType == MovementType.Grapple) return;

        StopCoroutine(SlidingTimeCrt());
        movementType = MovementType.Grapple;
        input = Vector3.zero;
        rb.linearVelocity = Vector3.zero;
        rb.useGravity = false;
        Vector3 directionToPlayer = transform.position - grapplePoint.position;
        Vector3 endPoint = grapplePoint.position + grapplePoint.forward + endPointOffset;
        Vector3 grappleDirection = grapplePoint.forward;

        if (Vector3.Dot(grapplePoint.forward, directionToPlayer.normalized) > 0)
        {
            endPoint = grapplePoint.position + (-grapplePoint.forward) + endPointOffset;
            grappleDirection = -grapplePoint.forward;
        }

        LeanTween.cancel(gameObject);
        transform.LeanMove(endPoint, grappleDuration).setEaseInCubic().setOnComplete(()=> EndGrapple(grappleDirection));

        canDash = true;
    }

    void EndGrapple(Vector3 grappleDirection)
    {
        movementType = MovementType.Default;
        rb.useGravity = true;
        Vector3 impulseDirection = grappleDirection;
        rb.AddForce((impulseDirection * grappleImpulseForceHorizontal) + (Vector3.up * grappleImpulseForceVertical), ForceMode.VelocityChange);
    }
    #endregion

    #region Corrutinas
    IEnumerator IsDashingCrt(Vector3 dashDirection)
    {
        yield return new WaitForSeconds(dashDuration); // Tiempo para terminar el dash
        movementType = MovementType.Default;
        ChangeSpeedModifier();
        rb.useGravity = true;
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(dashDirection * afterDashForce, ForceMode.VelocityChange);

        yield return new WaitForSeconds(dashCooldown - dashDuration); // Tiempo para recargar el dash
        while (!gc.isGrounded)
        {
            yield return null;
        }

        canDash = true;
    }

    IEnumerator SlidingTimeCrt()
    {
        yield return new WaitForSeconds(slideMaxTime);
        if (movementType == MovementType.Slide)
        {
            movementType = MovementType.Crouch;
        }
    }
    #endregion
}
