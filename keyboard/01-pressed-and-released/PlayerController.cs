using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            Debug.Log("wasPressedThisFrame");
        }

        if (Keyboard.current.aKey.isPressed)
        {
            Debug.Log("isPressed");
        }

        if (Keyboard.current.aKey.wasReleasedThisFrame)
        {
            Debug.Log("wasReleasedThisFrame");
        }
    }
}
