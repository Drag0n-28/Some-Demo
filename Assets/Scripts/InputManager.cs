using System.Collections.Generic;
using UnityEngine.InputSystem;

public static class InputManager
{
    public static Dictionary<string, InputAction> inputs = new();

    static InputManager()
    {
        foreach(InputAction action in InputSystem.actions)
        {
            inputs.Add(action.name, action);
        }
    }
}
