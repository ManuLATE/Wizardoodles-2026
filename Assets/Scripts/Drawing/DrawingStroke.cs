using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wizardoodles.Drawing
{
    public sealed class DrawingStroke : MonoBehaviour
    {
        private LineRenderer lineRenderer;
        private float minimumPointDistance;
        private Vector2 lastPoint;
        private bool hasPoint;
        private readonly List<Vector2> points = new List<Vector2>();

        public int PointCount => points.Count;
        public IReadOnlyList<Vector2> Points => points;

        public void Initialize(
            Material material,
            Color color,
            float width,
            float pointDistance,
            bool renderDirectly)
        {
            if (renderDirectly)
            {
                lineRenderer = GetComponent<LineRenderer>();
                if (lineRenderer == null)
                {
                    lineRenderer = gameObject.AddComponent<LineRenderer>();
                }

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
            }
            else
            {
                lineRenderer = null;
            }

            minimumPointDistance = Mathf.Max(0.001f, pointDistance);
            points.Clear();
            hasPoint = false;
        }

        public bool AddPoint(Vector2 capturePoint)
        {
            if (!hasPoint)
            {
                if (lineRenderer != null)
                {
                    Vector3 renderPoint = new Vector3(capturePoint.x, capturePoint.y, -0.2f);
                    lineRenderer.positionCount = 2;
                    lineRenderer.SetPosition(0, renderPoint);
                    lineRenderer.SetPosition(1, renderPoint);
                }

                lastPoint = capturePoint;
                hasPoint = true;
                points.Add(capturePoint);
                return true;
            }

            if ((capturePoint - lastPoint).sqrMagnitude <
                minimumPointDistance * minimumPointDistance)
            {
                return false;
            }

            if (lineRenderer != null)
            {
                int nextIndex = lineRenderer.positionCount;
                lineRenderer.positionCount = nextIndex + 1;
                lineRenderer.SetPosition(
                    nextIndex,
                    new Vector3(capturePoint.x, capturePoint.y, -0.2f));
            }

            lastPoint = capturePoint;
            points.Add(capturePoint);
            return true;
        }
    }
}
