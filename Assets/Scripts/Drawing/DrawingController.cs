using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Wizardoodles.Drawing
{
    [DefaultExecutionOrder(-100)]
    public sealed class DrawingController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private DrawingInputSource inputSource;
        [SerializeField] private Camera drawingCamera;

        [Header("Capture Area")]
        [SerializeField] private bool captureAnywhereOnScreen;
        [SerializeField] private Collider2D drawingArea;
        [SerializeField] private RectTransform[] blockedUiRegions =
            Array.Empty<RectTransform>();

        [Header("Stroke Storage and Preview")]
        [SerializeField] private Transform strokesRoot;
        [SerializeField] private DrawingPreviewRenderer previewRenderer;

        [Header("Stroke Appearance")]
        [SerializeField] private Material strokeMaterial;
        [SerializeField] private Color strokeColor =
            new Color(0.36f, 0.23f, 0.54f, 1f);
        [SerializeField, Min(0.01f)] private float strokeWidth = 0.14f;
        [SerializeField, Min(0.001f)] private float minimumPointDistance = 0.035f;

        private readonly List<DrawingStroke> strokes = new List<DrawingStroke>();
        private readonly List<RaycastResult> uiRaycastResults = new List<RaycastResult>();
        private DrawingStroke activeStroke;

        public event Action StrokeCompleted;

        public int StrokeCount => strokes.Count;
        public bool IsDrawing => activeStroke != null;
        public bool CaptureAnywhereOnScreen => captureAnywhereOnScreen;
        public DrawingPreviewRenderer PreviewRenderer => previewRenderer;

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
                BeginStrokeAtScreen(frame.ScreenPosition);
            }

            if (frame.IsPressed && activeStroke != null)
            {
                AddPointAtScreen(frame.ScreenPosition);
            }

            if (frame.ReleasedThisFrame)
            {
                FinishStroke(true);
            }
        }

        private void OnDisable()
        {
            FinishStroke(false);
        }

        public bool BeginStrokeAtScreen(Vector2 screenPosition)
        {
            if (!IsScreenPositionAllowed(screenPosition) ||
                !TryScreenToCapturePoint(screenPosition, out Vector2 capturePoint))
            {
                return false;
            }

            return BeginStrokeAtWorld(capturePoint);
        }

        public void AddPointAtScreen(Vector2 screenPosition)
        {
            if (activeStroke == null ||
                !TryScreenToCapturePoint(screenPosition, out Vector2 capturePoint))
            {
                return;
            }

            AddPointAtWorld(capturePoint);
        }

        public bool BeginStrokeAtWorld(Vector2 worldPoint)
        {
            FinishStroke(false);

            if (!captureAnywhereOnScreen &&
                (drawingArea == null || !drawingArea.OverlapPoint(worldPoint)))
            {
                return false;
            }

            GameObject strokeObject = new GameObject($"Stroke_{strokes.Count + 1:00}");
            strokeObject.transform.SetParent(strokesRoot != null ? strokesRoot : transform, false);

            DrawingStroke stroke = strokeObject.AddComponent<DrawingStroke>();
            stroke.Initialize(
                strokeMaterial,
                strokeColor,
                strokeWidth,
                minimumPointDistance,
                previewRenderer == null);
            stroke.AddPoint(worldPoint);

            activeStroke = stroke;
            strokes.Add(stroke);
            RefreshPreview();
            return true;
        }

        public void AddPointAtWorld(Vector2 worldPoint)
        {
            if (activeStroke == null)
            {
                return;
            }

            if (!captureAnywhereOnScreen &&
                (drawingArea == null || !drawingArea.OverlapPoint(worldPoint)))
            {
                return;
            }

            if (activeStroke.AddPoint(worldPoint))
            {
                RefreshPreview();
            }
        }

        public void EndStroke()
        {
            FinishStroke(true);
        }

        public void CancelActiveStroke()
        {
            if (activeStroke == null)
            {
                return;
            }

            DrawingStroke cancelledStroke = activeStroke;
            activeStroke = null;
            strokes.Remove(cancelledStroke);
            if (cancelledStroke != null)
            {
                Destroy(cancelledStroke.gameObject);
            }

            previewRenderer?.Clear();
        }

        public void ClearDrawing()
        {
            FinishStroke(false);

            foreach (DrawingStroke stroke in strokes)
            {
                if (stroke != null)
                {
                    Destroy(stroke.gameObject);
                }
            }

            strokes.Clear();
            previewRenderer?.Clear();
        }

        public bool IsScreenPositionAllowed(Vector2 screenPosition)
        {
            if (screenPosition.x < 0f || screenPosition.y < 0f ||
                screenPosition.x > Screen.width || screenPosition.y > Screen.height)
            {
                return false;
            }

            if (!captureAnywhereOnScreen)
            {
                return true;
            }

            foreach (RectTransform blockedRegion in blockedUiRegions)
            {
                if (blockedRegion != null && blockedRegion.gameObject.activeInHierarchy &&
                    RectTransformUtility.RectangleContainsScreenPoint(blockedRegion, screenPosition))
                {
                    return false;
                }
            }

            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return true;
            }

            PointerEventData pointerEvent = new PointerEventData(eventSystem)
            {
                position = screenPosition
            };
            uiRaycastResults.Clear();
            eventSystem.RaycastAll(pointerEvent, uiRaycastResults);
            foreach (RaycastResult result in uiRaycastResults)
            {
                Selectable selectable = result.gameObject.GetComponentInParent<Selectable>();
                if (selectable != null && selectable.gameObject.activeInHierarchy)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Returns the original captured points. Preview translation and scaling never
        /// alter this data, so rune recognition remains independent of screen position.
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

        private void FinishStroke(bool notifyCompletion)
        {
            bool hadActiveStroke = activeStroke != null;
            activeStroke = null;
            if (notifyCompletion && hadActiveStroke)
            {
                StrokeCompleted?.Invoke();
            }
        }

        private bool TryScreenToCapturePoint(Vector2 screenPosition, out Vector2 capturePoint)
        {
            if (drawingCamera == null)
            {
                capturePoint = default;
                return false;
            }

            float distanceFromCamera = Mathf.Abs(drawingCamera.transform.position.z);
            Vector3 worldPoint = drawingCamera.ScreenToWorldPoint(
                new Vector3(screenPosition.x, screenPosition.y, distanceFromCamera));
            capturePoint = new Vector2(worldPoint.x, worldPoint.y);

            return captureAnywhereOnScreen ||
                (drawingArea != null && drawingArea.OverlapPoint(capturePoint));
        }

        private void RefreshPreview()
        {
            if (previewRenderer != null && activeStroke != null)
            {
                previewRenderer.RenderStroke(activeStroke.Points);
            }
        }
    }
}
