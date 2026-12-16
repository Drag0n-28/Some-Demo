using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines.Interpolators;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float walkSpeed;
    [SerializeField] float runSpeed;
    [SerializeField] float stoppingForce;
    [SerializeField] float jumpForce;
    float currentSpeed;
    public bool isGrounded;
    Vector2 walkDir;
    Camera cam;
    InputAction move;
    InputAction jump;
    InputAction sprint;
    Rigidbody rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cam = GetComponentInChildren<Camera>();
        move = InputManager.inputs["Move"];
        jump = InputManager.inputs["Jump"];
        sprint = InputManager.inputs["Sprint"];
        currentSpeed = walkSpeed;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        InputManager.inputs["Exit"].performed += PlayerController_performed;
    }

    private void PlayerController_performed(InputAction.CallbackContext obj)
    {
        Application.Quit();
    }

    private void FixedUpdate()
    {

        transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0);
        Vector2 moveDirRaw = move.ReadValue<Vector2>();
        Vector3 moveDir = transform.TransformDirection(new Vector3(moveDirRaw.x, 0, moveDirRaw.y));
        float stopForceX = -(rb.linearVelocity.x * stoppingForce - moveDir.x * rb.linearVelocity.x);
        float stopForceZ = -(rb.linearVelocity.z * stoppingForce - moveDir.z * rb.linearVelocity.z);
        if (sprint.IsPressed() && rb.linearVelocity.magnitude > 0.1f)
        {
            if(currentSpeed < runSpeed)
            {
                currentSpeed += Time.deltaTime;
            }
        }
        else
        {
            currentSpeed = walkSpeed;
        }

        if (isGrounded)
        {
            
            rb.AddForce(moveDir*currentSpeed, ForceMode.VelocityChange);
            rb.AddForce(new Vector3(stopForceX, 0, stopForceZ), ForceMode.Acceleration);
            if (jump.IsPressed())
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
                rb.AddForce(moveDir * jumpForce, ForceMode.VelocityChange);
                isGrounded = false;
            }
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if(Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo, 1.2f) && Vector3.Angle(Vector3.up, hitInfo.normal) < 45)
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}
