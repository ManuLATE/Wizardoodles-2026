using UnityEngine;
using UnityEngine.Rendering;

namespace Wizardoodles.Drawing
{
    [RequireComponent(typeof(LineRenderer))]
    public sealed class DrawingStroke : MonoBehaviour
    {
        private LineRenderer lineRenderer;
        private float minimumPointDistance;
        private Vector3 lastPoint;
        private bool hasPoint;

        public int PointCount { get; private set; }

        public void Initialize(Material material, Color color, float width, float pointDistance)
        {
            lineRenderer = GetComponent<LineRenderer>();
            lineRenderer.sharedMaterial = material;
            lineRenderer.useWorldSpace = true;
            lineRenderer.alignment = LineAlignment.View;
            lineRenderer.textureMode = LineTextureMode.Stretch;
            lineRenderer.widthMultiplier = width;
            lineRenderer.startColor = color;
            lineRenderer.endColor = color;
            lineRenderer.numCapVertices = 8;
            lineRenderer.numCornerVertices = 6;
            lineRenderer.sortingOrder = 10;
            lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
            lineRenderer.receiveShadows = false;
            lineRenderer.positionCount = 0;

            minimumPointDistance = Mathf.Max(0.001f, pointDistance);
            PointCount = 0;
            hasPoint = false;
        }

        public void AddPoint(Vector3 worldPoint)
        {
            if (!hasPoint)
            {
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, worldPoint);
                lineRenderer.SetPosition(1, worldPoint);
                lastPoint = worldPoint;
                hasPoint = true;
                PointCount = 1;
                return;
            }

            if ((worldPoint - lastPoint).sqrMagnitude < minimumPointDistance * minimumPointDistance)
            {
                return;
            }

            int nextIndex = lineRenderer.positionCount;
            lineRenderer.positionCount = nextIndex + 1;
            lineRenderer.SetPosition(nextIndex, worldPoint);
            lastPoint = worldPoint;
            PointCount++;
        }
    }
}
