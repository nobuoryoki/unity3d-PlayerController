using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    void Update()
    {
        for (int i = 0; i < Gamepad.all.Count; i++)
        {
            Gamepad gamepad = Gamepad.all[i];
            Vector2 stick = gamepad.leftStick.ReadValue();

            Debug.Log($"Gamepad {i}: {stick.x} {stick.y}");
        }
    }
}
