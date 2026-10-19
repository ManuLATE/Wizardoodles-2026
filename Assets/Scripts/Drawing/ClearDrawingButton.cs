using UnityEngine;

namespace Wizardoodles.Drawing
{
    [RequireComponent(typeof(UnityEngine.UI.Button))]
    public sealed class ClearDrawingButton : MonoBehaviour
    {
        [SerializeField] private DrawingController drawingController;

        private UnityEngine.UI.Button button;

        private void Awake()
        {
            button = GetComponent<UnityEngine.UI.Button>();
            button.onClick.AddListener(HandleClick);
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(HandleClick);
            }
        }

        private void HandleClick()
        {
            if (drawingController != null)
            {
                drawingController.ClearDrawing();
            }
        }
    }
}
