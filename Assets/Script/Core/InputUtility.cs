using UnityEngine.InputSystem;

public static class InputUtility
{
    public static bool AnyKeyPressedThisFrame()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            return true;
        }

        if (Mouse.current != null &&
            (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame))
        {
            return true;
        }

        Gamepad pad = Gamepad.current;
        if (pad != null &&
            (pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame ||
             pad.buttonWest.wasPressedThisFrame || pad.buttonNorth.wasPressedThisFrame ||
             pad.startButton.wasPressedThisFrame))
        {
            return true;
        }

        return false;
    }
}