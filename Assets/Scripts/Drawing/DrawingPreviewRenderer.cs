using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wizardoodles.Drawing
{
    /// <summary>
    /// Renders captured world-space points inside a fixed preview without changing
    /// the points that are sent to rune recognition.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LineRenderer))]
    public sealed class DrawingPreviewRenderer : MonoBehaviour
    {
        [SerializeField] private Camera captureCamera;
        [SerializeField] private LineRenderer previewLine;
        [SerializeField] private Material strokeMaterial;
        [SerializeField] private Color strokeColor = new Color(0.74f, 0.50f, 1f, 1f);
        [SerializeField] private Vector2 previewSize = new Vector2(4f, 1.5f);
        [SerializeField, Min(0f)] private float padding = 0.12f;
        [SerializeField, Min(0.01f)] private float strokeWidth = 0.09f;

        public int RenderedPointCount => previewLine != null
            ? previewLine.positionCount
            : 0;
        public Vector2 PreviewSize => previewSize;

        private void Awake()
        {
            ConfigureLine();
            Clear();
        }

        private void OnValidate()
        {
            previewSize.x = Mathf.Max(0.1f, previewSize.x);
            previewSize.y = Mathf.Max(0.1f, previewSize.y);
            padding = Mathf.Max(0f, padding);
            strokeWidth = Mathf.Max(0.01f, strokeWidth);
            ConfigureLine();
        }

        public void RenderStroke(IReadOnlyList<Vector2> capturePoints)
        {
            if (previewLine == null)
            {
                ConfigureLine();
            }

            if (previewLine == null || capturePoints == null || capturePoints.Count == 0)
            {
                Clear();
                return;
            }

            float scale = CalculateUniformScale();
            Vector2 origin = capturePoints[0];
            int renderedCount = capturePoints.Count == 1 ? 2 : capturePoints.Count;
            previewLine.positionCount = renderedCount;

            for (int index = 0; index < renderedCount; index++)
            {
                int sourceIndex = Mathf.Min(index, capturePoints.Count - 1);
                Vector2 offset = (capturePoints[sourceIndex] - origin) * scale;
                previewLine.SetPosition(index, new Vector3(offset.x, offset.y, -0.2f));
            }

            previewLine.enabled = true;
        }

        public Vector2 MapCaptureOffset(Vector2 captureOffset)
        {
            return captureOffset * CalculateUniformScale();
        }

        public void Clear()
        {
            if (previewLine == null)
            {
                previewLine = GetComponent<LineRenderer>();
            }

            if (previewLine != null)
            {
                previewLine.positionCount = 0;
                previewLine.enabled = false;
            }
        }

        private float CalculateUniformScale()
        {
            if (captureCamera == null || !captureCamera.orthographic)
            {
                return 0.1f;
            }

            float cameraHeight = captureCamera.orthographicSize * 2f;
            float cameraWidth = cameraHeight * captureCamera.aspect;
            float innerWidth = Mathf.Max(0.05f, previewSize.x - padding * 2f);
            float innerHeight = Mathf.Max(0.05f, previewSize.y - padding * 2f);

            // Half of the available size guarantees that a displacement spanning the
            // complete screen still fits when the first point is anchored at the center.
            return 0.5f * Mathf.Min(innerWidth / cameraWidth, innerHeight / cameraHeight);
        }

        private void ConfigureLine()
        {
            if (previewLine == null)
            {
                previewLine = GetComponent<LineRenderer>();
            }

            if (previewLine == null)
            {
                return;
            }

            previewLine.sharedMaterial = strokeMaterial;
            previewLine.useWorldSpace = false;
            previewLine.alignment = LineAlignment.View;
            previewLine.textureMode = LineTextureMode.Stretch;
            previewLine.widthMultiplier = strokeWidth;
            previewLine.startColor = strokeColor;
            previewLine.endColor = strokeColor;
            previewLine.numCapVertices = 8;
            previewLine.numCornerVertices = 6;
            previewLine.sortingOrder = 20;
            previewLine.shadowCastingMode = ShadowCastingMode.Off;
            previewLine.receiveShadows = false;
        }
    }
}
