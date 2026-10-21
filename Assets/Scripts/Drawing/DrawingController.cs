using System.Collections.Generic;
using UnityEngine;

namespace Wizardoodles.Drawing
{
    public sealed class DrawingController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private DrawingInputSource inputSource;
        [SerializeField] private Camera drawingCamera;

        [Header("Drawing Area")]
        [SerializeField] private Collider2D drawingArea;
        [SerializeField] private Transform strokesRoot;

        [Header("Stroke Appearance")]
        [SerializeField] private Material strokeMaterial;
        [SerializeField] private Color strokeColor = new Color(0.36f, 0.23f, 0.54f, 1f);
        [SerializeField, Min(0.01f)] private float strokeWidth = 0.14f;
        [SerializeField, Min(0.001f)] private float minimumPointDistance = 0.035f;

        private readonly List<DrawingStroke> strokes = new List<DrawingStroke>();
        private DrawingStroke activeStroke;

        public int StrokeCount => strokes.Count;

        public int TotalPointCount
        {
            get
            {
                int total = 0;
                foreach (DrawingStroke stroke in strokes)
                {
                    if (stroke != null)
                    {
                        total += stroke.PointCount;
                    }
                }

                return total;
            }
        }

        private void Update()
        {
            if (inputSource == null || !inputSource.TryReadFrame(out DrawingInputFrame frame))
            {
                return;
            }

            if (frame.PressedThisFrame)
            {
                if (TryScreenToDrawingPoint(frame.ScreenPosition, out Vector3 worldPoint))
                {
                    BeginStrokeAtWorld(worldPoint);
                }
            }

            if (frame.IsPressed && activeStroke != null)
            {
                if (TryScreenToDrawingPoint(frame.ScreenPosition, out Vector3 worldPoint))
                {
                    AddPointAtWorld(worldPoint);
                }
                else
                {
                    EndStroke();
                }
            }

            if (frame.ReleasedThisFrame)
            {
                EndStroke();
            }
        }

        private void OnDisable()
        {
            EndStroke();
        }

        public bool BeginStrokeAtWorld(Vector2 worldPoint)
        {
            EndStroke();

            if (drawingArea == null || !drawingArea.OverlapPoint(worldPoint))
            {
                return false;
            }

            GameObject strokeObject = new GameObject($"Stroke_{strokes.Count + 1:00}");
            strokeObject.transform.SetParent(strokesRoot != null ? strokesRoot : transform, false);

            strokeObject.AddComponent<LineRenderer>();
            DrawingStroke stroke = strokeObject.AddComponent<DrawingStroke>();
            stroke.Initialize(strokeMaterial, strokeColor, strokeWidth, minimumPointDistance);
            stroke.AddPoint(new Vector3(worldPoint.x, worldPoint.y, -0.2f));

            activeStroke = stroke;
            strokes.Add(stroke);
            return true;
        }

        public void AddPointAtWorld(Vector2 worldPoint)
        {
            if (activeStroke == null || drawingArea == null || !drawingArea.OverlapPoint(worldPoint))
            {
                return;
            }

            activeStroke.AddPoint(new Vector3(worldPoint.x, worldPoint.y, -0.2f));
        }

        public void EndStroke()
        {
            activeStroke = null;
        }

        public void ClearDrawing()
        {
            EndStroke();

            foreach (DrawingStroke stroke in strokes)
            {
                if (stroke != null)
                {
                    Destroy(stroke.gameObject);
                }
            }

            strokes.Clear();
        }

        /// <summary>
        /// Returns a snapshot of sampled points while preserving stroke boundaries and order.
        /// Input devices remain responsible only for supplying pointer frames.
        /// </summary>
        public IReadOnlyList<IReadOnlyList<Vector2>> CaptureStrokePoints()
        {
            List<IReadOnlyList<Vector2>> snapshot =
                new List<IReadOnlyList<Vector2>>(strokes.Count);

            foreach (DrawingStroke stroke in strokes)
            {
                if (stroke == null)
                {
                    continue;
                }

                List<Vector2> strokeCopy = new List<Vector2>(stroke.PointCount);
                foreach (Vector2 point in stroke.Points)
                {
                    strokeCopy.Add(point);
                }

                snapshot.Add(strokeCopy);
            }

            return snapshot;
        }

        private bool TryScreenToDrawingPoint(Vector2 screenPosition, out Vector3 worldPoint)
        {
            if (drawingCamera == null || drawingArea == null)
            {
                worldPoint = default;
                return false;
            }

            float distanceFromCamera = Mathf.Abs(drawingCamera.transform.position.z);
            worldPoint = drawingCamera.ScreenToWorldPoint(
                new Vector3(screenPosition.x, screenPosition.y, distanceFromCamera));
            worldPoint.z = -0.2f;
            return drawingArea.OverlapPoint(worldPoint);
        }
    }
}
