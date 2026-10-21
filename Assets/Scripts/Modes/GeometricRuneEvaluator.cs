using System.Collections.Generic;
using UnityEngine;
using Wizardoodles.Drawing;
using Wizardoodles.Spells;

namespace Wizardoodles.Modes
{
    public sealed class GeometricRuneEvaluator : RuneAttemptEvaluator
    {
        [Header("Similarity")]
        [Tooltip("Provisional geometric-similarity threshold. Calibrate it with pilot data; it is not an accuracy percentage.")]
        [SerializeField, Range(0f, 1f)] private float acceptanceThreshold = 0.78f;
        [SerializeField, Range(16, 128)] private int samplesPerStroke = 64;
        [SerializeField] private bool allowReversedStrokeDirection = true;

        [Header("Degenerate drawing rejection")]
        [SerializeField, Min(0f)] private float minimumDrawingSize = 0.35f;
        [SerializeField, Min(0f)] private float minimumPathLength = 0.55f;
        [SerializeField, Min(1.01f)] private float maximumAspectRatioFactor = 2.5f;
        [SerializeField, Range(0f, 0.5f)] private float templateClosureGap = 0.08f;
        [SerializeField, Range(0f, 0.5f)] private float maximumCandidateClosureGap = 0.28f;

        public RuneEvaluationResult LastResult { get; private set; }
        public float AcceptanceThreshold => acceptanceThreshold;

        public override RuneEvaluationResult Evaluate(
            DrawingController drawingController,
            SpellDefinition expectedSpell)
        {
            IReadOnlyList<IReadOnlyList<Vector2>> strokes =
                drawingController != null
                    ? drawingController.CaptureStrokePoints()
                    : null;
            return EvaluateStrokes(strokes, expectedSpell);
        }

        public RuneEvaluationResult EvaluateStrokes(
            IReadOnlyList<IReadOnlyList<Vector2>> strokes,
            SpellDefinition expectedSpell)
        {
            RuneRecognitionSettings settings = new RuneRecognitionSettings(
                acceptanceThreshold,
                samplesPerStroke,
                minimumDrawingSize,
                minimumPathLength,
                maximumAspectRatioFactor,
                templateClosureGap,
                maximumCandidateClosureGap,
                allowReversedStrokeDirection);
            LastResult = GeometricRuneRecognizer.Evaluate(strokes, expectedSpell, settings);
            return LastResult;
        }
    }
}
