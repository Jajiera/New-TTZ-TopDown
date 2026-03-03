using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class PlayerMVP : MonoBehaviour
{
    private CharacterController controller;
    private Animator animator;
    private InputSystem_Actions inputs;
    [Header("Stats")]
    public float moveSpeed = 6f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;

    // Estado interno básico
    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool isDashing = false;
    private bool isAttacking = false;
    private float dashTimer = 0f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        inputs = new InputSystem_Actions();

        // Conectar Inputs
        inputs.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputs.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        inputs.Player.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        inputs.Player.Look.canceled += ctx => lookInput = Vector2.zero;

        inputs.Player.Attack.performed += ctx => Attack();
        inputs.Player.Dodge.performed += ctx => Dash();
    }

    private void OnEnable() => inputs.Enable();
    private void OnDisable() => inputs.Disable();

    private void Update()
    {
        HandleDashTimer();
        if (isDashing || isAttacking) return; // Bloquear movimiento normal si ataca o hace dash

        Move();
        Rotate();
    }

    private void Move()
    {
        Vector3 moveDir = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
        controller.Move(moveDir * moveSpeed * Time.deltaTime);

        // Movimiento por código en el Animator
        animator.SetFloat("Speed", moveDir.magnitude);
        Debug.Log("is moving");
    }

    private void Rotate()
    {
        if (Gamepad.current != null && lookInput.sqrMagnitude > 0.1f)
        {
            // Rotación por Gamepad Stick Derecho
            Vector3 lookDir = new Vector3(lookInput.x, 0f, lookInput.y);
            transform.rotation = Quaternion.LookRotation(lookDir);
            
        }
        else if (Mouse.current != null)
        {
            // Rotación por Mouse
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
            if (groundPlane.Raycast(ray, out float hitDist))
            {
                Vector3 targetPoint = ray.GetPoint(hitDist);
                Vector3 lookDir = targetPoint - transform.position;
                lookDir.y = 0f;
                if (lookDir != Vector3.zero) transform.rotation = Quaternion.LookRotation(lookDir);
                Debug.Log("is rotating");

            }
        }
    }

    private void Attack()
       {
        if (isAttacking) return;
        isAttacking = true;
        animator.SetTrigger("Attack1"); // El evento de fin de animación debe poner isAttacking = false
        Debug.Log("is attacking");
    }

    private void Dash()
    {
        if (isDashing) return;
        isDashing = true;
        animator.SetTrigger("Dodge");
        dashTimer = dashDuration;
        // Invulnerabilidad iría aquí (desactivar colliders de daño)
    }

    private void HandleDashTimer()
    {
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            controller.Move(transform.forward * dashSpeed * Time.deltaTime);
            if (dashTimer <= 0) isDashing = false;
        }
    }

    // Método que llamaremos desde un Animation Event al terminar el ataque
    public void EndAttack() => isAttacking = false;
}