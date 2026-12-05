using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ShipMovement : MonoBehaviour
{
    [SerializeField] float shipSpeed = 4.0f, shipRotateSpeed = 3.0f;
    [SerializeField] GameObject lazerObject;

    InputAction moveAction, attackAction, jumpAction;

    GameObject leftFire, rightFire, targetFire;

    int cycleState = 0;
    float moveSpeed, dashAmount;
    Matrix2x2 dirFace;
    Vector3 normalSize, initialPosition;
    Vector2 moveDirection;

    private void Start()
    {
        leftFire = transform.Find("LeftCannon").gameObject;
        rightFire = transform.Find("RightCannon").gameObject;
        targetFire = transform.Find("ShootTarget").gameObject;

        dirFace = PhysicsMath.RotationMatrix(transform.eulerAngles.z);
        normalSize = transform.localScale;

        initialPosition = transform.position;
    }

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
        attackAction = InputSystem.actions.FindAction("Player/Attack");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
    }

    private void Update()
    {
        moveDirection = moveAction.ReadValue<Vector2>();

        if (attackAction.WasPressedThisFrame())
        {
            if (cycleState == 0)
            {
                Instantiate(lazerObject, leftFire.transform.position, PhysicsMath.PointDirection(leftFire.transform.position, targetFire.transform.position));
                cycleState = 1;
            }
            else
            {
                Instantiate(lazerObject, rightFire.transform.position, PhysicsMath.PointDirection(rightFire.transform.position, targetFire.transform.position));
                cycleState = 0;
            }
        }
    }

    private void FixedUpdate()
    {
        float moveForce = moveDirection.y;
        moveSpeed = PhysicsMath.Lerp(moveSpeed, moveForce, 6.0f * Time.deltaTime);

        // Get the force we wanna turn, and rotate
        Matrix2x2 rotMat = PhysicsMath.RotationMatrix(-moveDirection.x * shipRotateSpeed * Time.deltaTime);
        dirFace = PhysicsMath.Multiply(rotMat, dirFace);

        Quaternion2D q = PhysicsMath.FromMatrix(dirFace);
        transform.rotation = new Quaternion(0f, 0f, q.z, q.w);

        // Dashing stuff
        float dashMultiply = 1f;
        float dashTarget = 0f;
        if (jumpAction.IsPressed())
        {
            dashMultiply = 4.5f;
            dashTarget = 1f;
        }
        dashAmount = PhysicsMath.Lerp(dashAmount, dashTarget, 10.0f * Time.deltaTime);

        // Scale the ship using Matrixs math
        float scaleX = PhysicsMath.Lerp(1f, 1.5f, dashAmount);
        float scaleY = PhysicsMath.Lerp(1f, 0.5f, dashAmount);
        Matrix2x2 squish = PhysicsMath.ScaleMatrix(scaleX, scaleY);
        Vector2 squished = PhysicsMath.Multiply(squish, new Vector2(normalSize.x, normalSize.y));
        transform.localScale = new Vector3(squished.x, squished.y, normalSize.z);

        // Move the Ship
        Vector2 velocity = PhysicsMath.Multiply(dirFace, Vector2.right) * moveSpeed * shipSpeed * dashMultiply;
        Vector2 newPos = (Vector2) transform.position + velocity * Time.deltaTime;
        transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);
    }

    private void OnEnable()
    {
        moveAction.Enable();
        attackAction.Enable();
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        attackAction.Disable();
        jumpAction.Disable();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Hit");
        if (collision.transform.tag == "Enemy")
        {
            transform.position = initialPosition;
        }
    }
}
