using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    #region Serialized Variables
    [Header("Movement Variables")]

    [SerializeField]
    private float moveSpeed = 2.5f;

    [SerializeField]
    private float sprintSpeed = 6.0f;

    [SerializeField]
    private float rotationSpeed = 12f;

    [SerializeField]
    private float dashDistance = 10f;

    [SerializeField]
    private float dashDuration = 0.75f;

    [SerializeField]
    private float playerStamina = 100f;

    #endregion

    #region GetComponent Variables
    private Rigidbody rigidbody;

    #endregion

    #region Manually Calculated Variables

    private bool canControlPlayer;

    private Vector2 movementDirection;
    private float currentMoveSpeed = 1f;

    #endregion

    private Coroutine activeDashCoroutine;

    /// <summary>
    /// Grabs necessary components from GameObjects
    /// </summary>
    private void Awake() 
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// Starts necessary coroutines on this script
    /// </summary>
    private void Start()
    {
        StartCoroutine(MovePlayer());
    }

    /// <summary>
    /// Captures and handles dash input
    /// </summary>
    /// <param name="context"></param>
    public void DashInput(InputAction.CallbackContext context)
    {
        if (context.started) 
        {
            activeDashCoroutine ??= StartCoroutine(DashPlayer());
        }
    }

    /// <summary>
    /// Captures move input
    /// </summary>
    /// <param name="context"></param>
    public void MoveInput(InputAction.CallbackContext context)
    {
        if (context.started || context.performed) 
        {
            movementDirection = context.ReadValue<Vector2>();
        }
        else if (context.canceled) 
        {
            movementDirection = Vector2.zero;
        }
    }

    
    /// <summary>
    /// Captures sprint input and switches current player speed
    /// </summary>
    /// <param name="context"></param>
    public void SprintInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            currentMoveSpeed = sprintSpeed;
        }
        else if (context.canceled) 
        {
            currentMoveSpeed = moveSpeed;
        }
    }

    
    /// <summary>
    /// Moves the player based on player input and current sprint state
    /// </summary>
    /// <returns></returns>
    private IEnumerator MovePlayer() 
    {
        canControlPlayer = true;
        currentMoveSpeed = moveSpeed;

        while (true) 
        {
            if (!canControlPlayer) 
                yield return new WaitUntil(() => canControlPlayer);
            

            Vector3 moveDirection = new(movementDirection.x, 0, movementDirection.y);
            rigidbody.linearVelocity = moveDirection * currentMoveSpeed;
            if (moveDirection != Vector3.zero) 
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                rigidbody.rotation = Quaternion.Slerp(rigidbody.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            }
            yield return new WaitForFixedUpdate();
        }
    }

    /// <summary>
    /// Pauses player control to perform a forward dash that gradually slows down
    /// </summary>
    /// <returns></returns>
    private IEnumerator DashPlayer() 
    {
        canControlPlayer = false;
        float currentDashDuration = 0;
        float currentDashForce = (2 * dashDistance) / (dashDuration * dashDuration);

        while (currentDashDuration < dashDuration) 
        {
            rigidbody.AddForce(transform.forward * currentDashForce, ForceMode.VelocityChange);

            yield return new WaitForFixedUpdate();
            currentDashDuration += Time.fixedDeltaTime;
            currentDashForce /= 2;
        }

        canControlPlayer = true;
        activeDashCoroutine = null;
    }
}
