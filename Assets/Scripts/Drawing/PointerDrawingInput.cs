using UnityEngine;
using UnityEngine.InputSystem;

namespace Wizardoodles.Drawing
{
    /// <summary>
    /// Reads the primary press from the new Input System's Pointer abstraction.
    /// For a mouse this is the left button; pen tips and touch contacts use the same path.
    /// </summary>
    public sealed class PointerDrawingInput : DrawingInputSource
    {
        public override bool TryReadFrame(out DrawingInputFrame frame)
        {
            Pointer pointer = Pointer.current;
            if (pointer == null)
            {
                frame = default;
                return false;
            }

            frame = new DrawingInputFrame
            {
                ScreenPosition = pointer.position.ReadValue(),
                IsPressed = pointer.press.isPressed,
                PressedThisFrame = pointer.press.wasPressedThisFrame,
                ReleasedThisFrame = pointer.press.wasReleasedThisFrame
            };

            return true;
        }
    }
}
