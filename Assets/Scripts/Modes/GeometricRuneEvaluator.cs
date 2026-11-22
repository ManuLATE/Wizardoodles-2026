using System.Collections.Generic;
using UnityEngine;
using Wizardoodles.Drawing;
using Wizardoodles.Runes;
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
            RuneDefinition expectedRune)
        {
            IReadOnlyList<IReadOnlyList<Vector2>> strokes =
                drawingController != null
                    ? drawingController.CaptureStrokePoints()
                    : null;
            return EvaluateStrokes(strokes, expectedRune);
        }

        public RuneEvaluationResult EvaluateStrokes(
            IReadOnlyList<IReadOnlyList<Vector2>> strokes,
            RuneDefinition expectedRune)
        {
            float threshold = expectedRune != null
                ? expectedRune.AcceptanceThreshold
                : acceptanceThreshold;
            RuneRecognitionSettings settings = CreateSettings(threshold);
            LastResult = GeometricRuneRecognizer.Evaluate(strokes, expectedRune, settings);
            return LastResult;
        }

        public RuneEvaluationResult EvaluateLegacySpell(
            IReadOnlyList<IReadOnlyList<Vector2>> strokes,
            SpellDefinition expectedSpell)
        {
            RuneRecognitionSettings settings = CreateSettings(acceptanceThreshold);
            LastResult = GeometricRuneRecognizer.Evaluate(strokes, expectedSpell, settings);
            return LastResult;
        }

        private RuneRecognitionSettings CreateSettings(float threshold)
        {
            RuneRecognitionSettings settings = new RuneRecognitionSettings(
                threshold,
                samplesPerStroke,
                minimumDrawingSize,
                minimumPathLength,
                maximumAspectRatioFactor,
                templateClosureGap,
                maximumCandidateClosureGap,
                allowReversedStrokeDirection);
            return settings;
        }
    }
}
