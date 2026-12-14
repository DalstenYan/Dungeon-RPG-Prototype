using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerEntity : MonoBehaviour
{
    /// <summary>
    /// Captures interaction input
    /// </summary>
    /// <param name="context"></param>
    public void InteractInput(InputAction.CallbackContext context) 
    {
        if (context.started) 
        {
            Debug.Log("Player Pressed Interact Button");
        }
    }
}
