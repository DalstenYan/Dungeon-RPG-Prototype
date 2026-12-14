using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField]
    private GameObject aoeAttack;

    private float previousScrollDirection;

    private void Test(InputAction.CallbackContext obj)
    {
        if(obj.started)
        Debug.Log("Scroll Up");
    }

    /// <summary>
    /// Captures attack input
    /// </summary>
    /// <param name="context"></param>
    public void AttackInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Player Pressed Attack Button");
        }
    }
    /// <summary>
    /// Captures the selection of the first slot
    /// </summary>
    /// <param name="context"></param>
    public void NextSlotInput(InputAction.CallbackContext context)
    {
        if (context.performed && IsNotSameScroll(context.ReadValue<float>()))
        {
            Debug.Log("Player Pressed Next Slot");
        }
    }
    /// <summary>
    /// Captures the selection of the second slot
    /// </summary>
    /// <param name="context"></param>
    public void PrevSlotInput(InputAction.CallbackContext context)
    {
        if (context.performed && IsNotSameScroll(context.ReadValue<float>()))
        {
            Debug.Log("Player Pressed Prev Slot");
        }
    }

    /// <summary>
    /// Checks for repeated scrolls from PC players
    /// </summary>
    /// <param name="currentScrollDirection"></param>
    /// <returns></returns>
    private bool IsNotSameScroll(float currentScrollDirection) 
    {
        if (currentScrollDirection != previousScrollDirection) 
        {
            previousScrollDirection = currentScrollDirection;
            return true;
        }
        return false;
    }

}
