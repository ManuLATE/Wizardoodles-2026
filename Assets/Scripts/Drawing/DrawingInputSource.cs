using UnityEngine;

namespace Wizardoodles.Drawing
{
    public struct DrawingInputFrame
    {
        public Vector2 ScreenPosition;
        public bool IsPressed;
        public bool PressedThisFrame;
        public bool ReleasedThisFrame;
    }

    /// <summary>
    /// Adapter boundary between a pointing device and the drawing logic.
    /// A future tablet-specific source can replace this component without changing DrawingController.
    /// </summary>
    public abstract class DrawingInputSource : MonoBehaviour
    {
        public abstract bool TryReadFrame(out DrawingInputFrame frame);
    }
}
