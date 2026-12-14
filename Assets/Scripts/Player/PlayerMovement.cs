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

    #endregion

    #region GetComponent Variables
    private Rigidbody rigidbody;

    #endregion

    #region Manually Calculated Variables

    private Vector2 movementDirection;
    private float currentSprintSpeed = 1f;

    #endregion

    private void Awake() 
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        StartCoroutine(MovePlayer());
    }


    private void OnMove(InputValue inputVector)
    {
        movementDirection = inputVector.Get<Vector2>();
    }

    private IEnumerator MovePlayer() 
    {
        while (true) 
        {
            Vector3 moveDirection = new(movementDirection.x, 0, movementDirection.y);
            rigidbody.linearVelocity = moveDirection * moveSpeed;
            if (moveDirection != Vector3.zero) 
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                rigidbody.rotation = Quaternion.Slerp(rigidbody.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            }
            yield return new WaitForFixedUpdate();
        }
    }
}
