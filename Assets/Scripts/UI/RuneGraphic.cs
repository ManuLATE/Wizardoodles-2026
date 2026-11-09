using UnityEngine;
using Wizardoodles.Spells;

namespace Wizardoodles.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RuneGraphic : UnityEngine.UI.MaskableGraphic
    {
        [SerializeField, Min(1f)] private float lineThickness = 11f;
        [SerializeField, Min(0f)] private float padding = 24f;

        private SpellDefinition spell;

        public int RenderedStrokeCount { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = false;
        }

        public void SetSpell(SpellDefinition value)
        {
            spell = value;
            RenderedStrokeCount = spell != null ? spell.RuneStrokeCount : 0;

            if (spell != null)
            {
                Color runeColor = spell.EffectColor;
                runeColor.a = 1f;
                color = runeColor;
            }

            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vertexHelper)
        {
            vertexHelper.Clear();
            if (spell == null || spell.RuneStrokeCount == 0)
            {
                return;
            }

            if (!TryGetTemplateBounds(out Vector2 minimum, out Vector2 maximum))
            {
                return;
            }

            Rect rect = rectTransform.rect;
            float availableWidth = Mathf.Max(1f, rect.width - padding * 2f);
            float availableHeight = Mathf.Max(1f, rect.height - padding * 2f);
            float templateWidth = Mathf.Max(0.001f, maximum.x - minimum.x);
            float templateHeight = Mathf.Max(0.001f, maximum.y - minimum.y);
            float scale = Mathf.Min(
                availableWidth / templateWidth,
                availableHeight / templateHeight);
            Vector2 templateCenter = (minimum + maximum) * 0.5f;
            Vector2 targetCenter = rect.center;

            for (int strokeIndex = 0; strokeIndex < spell.RuneStrokeCount; strokeIndex++)
            {
                var points = spell.GetRuneStroke(strokeIndex);
                for (int pointIndex = 1; pointIndex < points.Count; pointIndex++)
                {
                    Vector2 start = (points[pointIndex - 1] - templateCenter) * scale +
                                    targetCenter;
                    Vector2 end = (points[pointIndex] - templateCenter) * scale +
                                  targetCenter;
                    AddSegment(vertexHelper, start, end);
                }
            }
        }

        private bool TryGetTemplateBounds(out Vector2 minimum, out Vector2 maximum)
        {
            minimum = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            maximum = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            bool foundPoint = false;

            for (int strokeIndex = 0; strokeIndex < spell.RuneStrokeCount; strokeIndex++)
            {
                var points = spell.GetRuneStroke(strokeIndex);
                for (int pointIndex = 0; pointIndex < points.Count; pointIndex++)
                {
                    Vector2 point = points[pointIndex];
                    minimum = Vector2.Min(minimum, point);
                    maximum = Vector2.Max(maximum, point);
                    foundPoint = true;
                }
            }

            return foundPoint;
        }

        private void AddSegment(
            UnityEngine.UI.VertexHelper vertexHelper,
            Vector2 start,
            Vector2 end)
        {
            Vector2 direction = end - start;
            if (direction.sqrMagnitude < 0.000001f)
            {
                return;
            }

            Vector2 normal = new Vector2(-direction.y, direction.x).normalized *
                             (lineThickness * 0.5f);
            int firstVertex = vertexHelper.currentVertCount;
            AddVertex(vertexHelper, start - normal);
            AddVertex(vertexHelper, start + normal);
            AddVertex(vertexHelper, end + normal);
            AddVertex(vertexHelper, end - normal);
            vertexHelper.AddTriangle(firstVertex, firstVertex + 1, firstVertex + 2);
            vertexHelper.AddTriangle(firstVertex, firstVertex + 2, firstVertex + 3);
        }

        private void AddVertex(UnityEngine.UI.VertexHelper vertexHelper, Vector2 position)
        {
            UnityEngine.UIVertex vertex = UnityEngine.UIVertex.simpleVert;
            vertex.position = position;
            vertex.color = color;
            vertexHelper.AddVert(vertex);
        }
    }
}
