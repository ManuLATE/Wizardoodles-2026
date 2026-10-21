using System.Collections.Generic;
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
        private readonly List<Vector2> points = new List<Vector2>();

        public int PointCount => points.Count;
        public IReadOnlyList<Vector2> Points => points;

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
            points.Clear();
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
                points.Add(worldPoint);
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
            points.Add(worldPoint);
        }
    }
}
