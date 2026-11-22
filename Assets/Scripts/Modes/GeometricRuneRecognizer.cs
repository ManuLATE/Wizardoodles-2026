using System.Collections.Generic;
using UnityEngine;
using Wizardoodles.Runes;
using Wizardoodles.Spells;

namespace Wizardoodles.Modes
{
    /// <summary>
    /// Deterministic path recognizer inspired by the $1 family. It keeps stroke boundaries and
    /// order, uses uniform scaling (never independent X/Y scaling), and does not normalize
    /// rotation. The returned score is a geometric similarity in [0, 1], not an accuracy rate:
    /// 72% ordered path agreement, 14% aspect-ratio agreement, and 14% relative path complexity.
    /// Ordered path agreement itself combines normalized point distance (75%) and direction
    /// agreement (25%).
    /// </summary>
    public static class GeometricRuneRecognizer
    {
        private const float PointEpsilon = 0.0001f;
        private const float HalfUnitSquareDiagonal = 0.70710678f;

        public static RuneEvaluationResult Evaluate(
            IReadOnlyList<IReadOnlyList<Vector2>> attempt,
            SpellDefinition expectedSpell,
            RuneRecognitionSettings settings)
        {
            return EvaluateTemplate(attempt, expectedSpell, settings);
        }

        public static RuneEvaluationResult Evaluate(
            IReadOnlyList<IReadOnlyList<Vector2>> attempt,
            RuneDefinition expectedRune,
            RuneRecognitionSettings settings)
        {
            return EvaluateTemplate(attempt, expectedRune, settings);
        }

        private static RuneEvaluationResult EvaluateTemplate(
            IReadOnlyList<IReadOnlyList<Vector2>> attempt,
            IRuneTemplate expectedRune,
            RuneRecognitionSettings settings)
        {
            float threshold = settings.AcceptanceThreshold;
            if (expectedRune == null || expectedRune.RuneStrokeCount == 0)
            {
                return Result(false, 0f, threshold,
                    "La runa esperada no tiene una plantilla válida.");
            }

            if (attempt == null || attempt.Count == 0)
            {
                return Result(false, 0f, threshold,
                    "Dibuja la runa antes de comprobar.");
            }

            if (attempt.Count != expectedRune.RuneStrokeCount)
            {
                return Result(false, 0f, threshold,
                    $"Esta runa requiere {expectedRune.RuneStrokeCount} trazo(s) en orden; " +
                    $"se detectaron {attempt.Count}.");
            }

            List<List<Vector2>> candidate = CleanAttempt(attempt);
            List<List<Vector2>> template = CopyTemplate(expectedRune);
            if (!AllStrokesUsable(candidate))
            {
                return Result(false, 0f, threshold,
                    "Hay un trazo vacío o demasiado corto. Dibuja cada trazo completo.");
            }

            if (!AllStrokesUsable(template))
            {
                return Result(false, 0f, threshold,
                    "La plantilla de esta runa contiene un trazo no válido.");
            }

            RuneMeasurements candidateMeasurements = Measure(candidate);
            RuneMeasurements templateMeasurements = Measure(template);
            if (candidateMeasurements.BoundingDiagonal < settings.MinimumDrawingSize)
            {
                return Result(false, 0f, threshold,
                    "El dibujo es demasiado pequeño. Usa una parte mayor del área de dibujo.");
            }

            if (candidateMeasurements.PathLength < settings.MinimumPathLength)
            {
                return Result(false, 0f, threshold,
                    "El recorrido es demasiado corto. Completa la runa antes de comprobar.");
            }

            float aspectFactor = RatioFactor(
                candidateMeasurements.AspectRatio,
                templateMeasurements.AspectRatio);
            if (aspectFactor > settings.MaximumAspectRatioFactor)
            {
                return Result(false, 0f, threshold,
                    "La proporción del dibujo es claramente distinta de la runa de referencia.");
            }

            Normalize(candidate, candidateMeasurements);
            Normalize(template, templateMeasurements);

            float weightedPathScore = 0f;
            float totalTemplateWeight = 0f;
            float candidateNormalizedLength = 0f;
            float templateNormalizedLength = 0f;

            for (int strokeIndex = 0; strokeIndex < template.Count; strokeIndex++)
            {
                List<Vector2> templateStroke = template[strokeIndex];
                List<Vector2> candidateStroke = candidate[strokeIndex];
                bool templateClosed = IsClosed(templateStroke, settings.TemplateClosureGap);

                if (templateClosed &&
                    !IsClosed(candidateStroke, settings.MaximumCandidateClosureGap))
                {
                    return Result(false, 0f, threshold,
                        $"El trazo {strokeIndex + 1} debe quedar cerrado como en la referencia.");
                }

                float templateLength = PathLength(templateStroke, templateClosed);
                float candidateLength = PathLength(candidateStroke, templateClosed);
                templateNormalizedLength += templateLength;
                candidateNormalizedLength += candidateLength;

                List<Vector2> sampledTemplate = Resample(
                    templateStroke,
                    settings.SamplesPerStroke,
                    templateClosed);
                List<Vector2> sampledCandidate = Resample(
                    candidateStroke,
                    settings.SamplesPerStroke,
                    templateClosed);

                float strokeScore = BestPathScore(
                    sampledTemplate,
                    sampledCandidate,
                    templateClosed,
                    settings.AllowReversedStrokeDirection);
                float weight = Mathf.Max(templateLength, PointEpsilon);
                weightedPathScore += strokeScore * weight;
                totalTemplateWeight += weight;
            }

            float pathScore = totalTemplateWeight > PointEpsilon
                ? weightedPathScore / totalTemplateWeight
                : 0f;
            float aspectScore = 1f - Mathf.Clamp01(
                Mathf.Log(Mathf.Max(1f, aspectFactor)) /
                Mathf.Log(settings.MaximumAspectRatioFactor));
            float complexityScore = SimilarityRatio(
                candidateNormalizedLength,
                templateNormalizedLength);

            float similarity = Mathf.Clamp01(
                pathScore * 0.72f +
                aspectScore * 0.14f +
                complexityScore * 0.14f);
            bool accepted = similarity >= threshold;

            string message = accepted
                ? $"Runa reconocida. Similitud geométrica {similarity:0.000}; " +
                  $"umbral provisional {threshold:0.000}."
                : $"La forma aún no coincide. Similitud geométrica {similarity:0.000}; " +
                  $"umbral provisional {threshold:0.000}. Puedes corregirla o limpiar y reintentar.";

            return Result(accepted, similarity, threshold, message);
        }

        private static RuneEvaluationResult Result(
            bool accepted,
            float score,
            float threshold,
            string message)
        {
            return new RuneEvaluationResult(accepted, score, threshold, message);
        }

        private static List<List<Vector2>> CleanAttempt(
            IReadOnlyList<IReadOnlyList<Vector2>> attempt)
        {
            List<List<Vector2>> cleaned = new List<List<Vector2>>(attempt.Count);
            for (int index = 0; index < attempt.Count; index++)
            {
                cleaned.Add(RemoveConsecutiveDuplicates(attempt[index]));
            }

            return cleaned;
        }

        private static List<List<Vector2>> CopyTemplate(IRuneTemplate rune)
        {
            List<List<Vector2>> strokes = new List<List<Vector2>>(rune.RuneStrokeCount);
            for (int index = 0; index < rune.RuneStrokeCount; index++)
            {
                strokes.Add(RemoveConsecutiveDuplicates(rune.GetRuneStroke(index)));
            }

            return strokes;
        }

        private static List<Vector2> RemoveConsecutiveDuplicates(
            IReadOnlyList<Vector2> source)
        {
            List<Vector2> cleaned = new List<Vector2>();
            if (source == null)
            {
                return cleaned;
            }

            for (int index = 0; index < source.Count; index++)
            {
                Vector2 point = source[index];
                if (cleaned.Count == 0 ||
                    (point - cleaned[cleaned.Count - 1]).sqrMagnitude >
                    PointEpsilon * PointEpsilon)
                {
                    cleaned.Add(point);
                }
            }

            return cleaned;
        }

        private static bool AllStrokesUsable(IReadOnlyList<List<Vector2>> strokes)
        {
            if (strokes == null || strokes.Count == 0)
            {
                return false;
            }

            for (int index = 0; index < strokes.Count; index++)
            {
                if (strokes[index] == null || strokes[index].Count < 2 ||
                    PathLength(strokes[index], false) <= PointEpsilon)
                {
                    return false;
                }
            }

            return true;
        }

        private static RuneMeasurements Measure(IReadOnlyList<List<Vector2>> strokes)
        {
            Vector2 minimum = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            Vector2 maximum = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            float pathLength = 0f;

            for (int strokeIndex = 0; strokeIndex < strokes.Count; strokeIndex++)
            {
                List<Vector2> stroke = strokes[strokeIndex];
                pathLength += PathLength(stroke, false);
                for (int pointIndex = 0; pointIndex < stroke.Count; pointIndex++)
                {
                    Vector2 point = stroke[pointIndex];
                    minimum = Vector2.Min(minimum, point);
                    maximum = Vector2.Max(maximum, point);
                }
            }

            return new RuneMeasurements(minimum, maximum, pathLength);
        }

        private static void Normalize(
            IReadOnlyList<List<Vector2>> strokes,
            RuneMeasurements measurements)
        {
            float scale = Mathf.Max(measurements.Width, measurements.Height);
            if (scale <= PointEpsilon)
            {
                return;
            }

            Vector2 center = (measurements.Minimum + measurements.Maximum) * 0.5f;
            for (int strokeIndex = 0; strokeIndex < strokes.Count; strokeIndex++)
            {
                List<Vector2> stroke = strokes[strokeIndex];
                for (int pointIndex = 0; pointIndex < stroke.Count; pointIndex++)
                {
                    stroke[pointIndex] = (stroke[pointIndex] - center) / scale;
                }
            }
        }

        private static List<Vector2> Resample(
            IReadOnlyList<Vector2> source,
            int sampleCount,
            bool closed)
        {
            List<Vector2> path = new List<Vector2>(source.Count);
            for (int index = 0; index < source.Count; index++)
            {
                path.Add(source[index]);
            }

            if (closed && path.Count > 2 &&
                Vector2.Distance(path[0], path[path.Count - 1]) <= PointEpsilon)
            {
                path.RemoveAt(path.Count - 1);
            }

            float totalLength = PathLength(path, closed);
            List<Vector2> samples = new List<Vector2>(sampleCount);
            if (totalLength <= PointEpsilon)
            {
                for (int index = 0; index < sampleCount; index++)
                {
                    samples.Add(path[0]);
                }

                return samples;
            }

            int segmentCount = closed ? path.Count : path.Count - 1;
            float step = closed
                ? totalLength / sampleCount
                : totalLength / (sampleCount - 1);
            int segmentIndex = 0;
            float segmentStartDistance = 0f;
            float segmentLength = SegmentLength(path, segmentIndex, closed);

            for (int sampleIndex = 0; sampleIndex < sampleCount; sampleIndex++)
            {
                float targetDistance = closed
                    ? sampleIndex * step
                    : sampleIndex == sampleCount - 1 ? totalLength : sampleIndex * step;

                while (segmentIndex < segmentCount - 1 &&
                       targetDistance > segmentStartDistance + segmentLength)
                {
                    segmentStartDistance += segmentLength;
                    segmentIndex++;
                    segmentLength = SegmentLength(path, segmentIndex, closed);
                }

                int nextIndex = closed
                    ? (segmentIndex + 1) % path.Count
                    : segmentIndex + 1;
                float progress = segmentLength > PointEpsilon
                    ? (targetDistance - segmentStartDistance) / segmentLength
                    : 0f;
                samples.Add(Vector2.LerpUnclamped(
                    path[segmentIndex],
                    path[nextIndex],
                    Mathf.Clamp01(progress)));
            }

            return samples;
        }

        private static float BestPathScore(
            IReadOnlyList<Vector2> reference,
            IReadOnlyList<Vector2> candidate,
            bool closed,
            bool allowReverse)
        {
            float best = AlignmentScore(reference, candidate, 0, closed);
            if (closed)
            {
                for (int shift = 1; shift < candidate.Count; shift++)
                {
                    best = Mathf.Max(best, AlignmentScore(reference, candidate, shift, true));
                }
            }

            if (!allowReverse)
            {
                return best;
            }

            List<Vector2> reversed = new List<Vector2>(candidate.Count);
            for (int index = candidate.Count - 1; index >= 0; index--)
            {
                reversed.Add(candidate[index]);
            }

            int shiftCount = closed ? reversed.Count : 1;
            for (int shift = 0; shift < shiftCount; shift++)
            {
                best = Mathf.Max(best, AlignmentScore(reference, reversed, shift, closed));
            }

            return best;
        }

        private static float AlignmentScore(
            IReadOnlyList<Vector2> reference,
            IReadOnlyList<Vector2> candidate,
            int shift,
            bool closed)
        {
            float distanceSum = 0f;
            for (int index = 0; index < reference.Count; index++)
            {
                int candidateIndex = closed ? (index + shift) % candidate.Count : index;
                distanceSum += Vector2.Distance(reference[index], candidate[candidateIndex]);
            }

            float positionScore = Mathf.Clamp01(
                1f - (distanceSum / reference.Count) / HalfUnitSquareDiagonal);

            int directionCount = closed ? reference.Count : reference.Count - 1;
            float directionScoreSum = 0f;
            for (int index = 0; index < directionCount; index++)
            {
                int referenceNext = (index + 1) % reference.Count;
                int candidateIndex = closed ? (index + shift) % candidate.Count : index;
                int candidateNext = closed
                    ? (candidateIndex + 1) % candidate.Count
                    : candidateIndex + 1;
                Vector2 referenceDirection =
                    (reference[referenceNext] - reference[index]).normalized;
                Vector2 candidateDirection =
                    (candidate[candidateNext] - candidate[candidateIndex]).normalized;
                directionScoreSum += (Vector2.Dot(referenceDirection, candidateDirection) + 1f) * 0.5f;
            }

            float directionScore = directionCount > 0
                ? directionScoreSum / directionCount
                : 0f;
            return Mathf.Clamp01(positionScore * 0.75f + directionScore * 0.25f);
        }

        private static float PathLength(IReadOnlyList<Vector2> points, bool closed)
        {
            float length = 0f;
            for (int index = 1; index < points.Count; index++)
            {
                length += Vector2.Distance(points[index - 1], points[index]);
            }

            if (closed && points.Count > 2)
            {
                length += Vector2.Distance(points[points.Count - 1], points[0]);
            }

            return length;
        }

        private static float SegmentLength(
            IReadOnlyList<Vector2> points,
            int segmentIndex,
            bool closed)
        {
            int nextIndex = closed ? (segmentIndex + 1) % points.Count : segmentIndex + 1;
            return Vector2.Distance(points[segmentIndex], points[nextIndex]);
        }

        private static bool IsClosed(IReadOnlyList<Vector2> points, float maximumGap)
        {
            return points.Count > 2 &&
                   Vector2.Distance(points[0], points[points.Count - 1]) <= maximumGap;
        }

        private static float RatioFactor(float first, float second)
        {
            float safeFirst = Mathf.Max(first, PointEpsilon);
            float safeSecond = Mathf.Max(second, PointEpsilon);
            return Mathf.Max(safeFirst / safeSecond, safeSecond / safeFirst);
        }

        private static float SimilarityRatio(float first, float second)
        {
            float maximum = Mathf.Max(first, second);
            return maximum <= PointEpsilon ? 0f : Mathf.Min(first, second) / maximum;
        }

        private readonly struct RuneMeasurements
        {
            public RuneMeasurements(Vector2 minimum, Vector2 maximum, float pathLength)
            {
                Minimum = minimum;
                Maximum = maximum;
                PathLength = pathLength;
            }

            public Vector2 Minimum { get; }
            public Vector2 Maximum { get; }
            public float PathLength { get; }
            public float Width => Maximum.x - Minimum.x;
            public float Height => Maximum.y - Minimum.y;
            public float BoundingDiagonal => Vector2.Distance(Minimum, Maximum);
            public float AspectRatio => Mathf.Max(Width, PointEpsilon) /
                                        Mathf.Max(Height, PointEpsilon);
        }
    }

    public readonly struct RuneRecognitionSettings
    {
        public RuneRecognitionSettings(
            float acceptanceThreshold,
            int samplesPerStroke,
            float minimumDrawingSize,
            float minimumPathLength,
            float maximumAspectRatioFactor,
            float templateClosureGap,
            float maximumCandidateClosureGap,
            bool allowReversedStrokeDirection)
        {
            AcceptanceThreshold = Mathf.Clamp01(acceptanceThreshold);
            SamplesPerStroke = Mathf.Max(8, samplesPerStroke);
            MinimumDrawingSize = Mathf.Max(0f, minimumDrawingSize);
            MinimumPathLength = Mathf.Max(0f, minimumPathLength);
            MaximumAspectRatioFactor = Mathf.Max(1.01f, maximumAspectRatioFactor);
            TemplateClosureGap = Mathf.Max(0f, templateClosureGap);
            MaximumCandidateClosureGap = Mathf.Max(0f, maximumCandidateClosureGap);
            AllowReversedStrokeDirection = allowReversedStrokeDirection;
        }

        public float AcceptanceThreshold { get; }
        public int SamplesPerStroke { get; }
        public float MinimumDrawingSize { get; }
        public float MinimumPathLength { get; }
        public float MaximumAspectRatioFactor { get; }
        public float TemplateClosureGap { get; }
        public float MaximumCandidateClosureGap { get; }
        public bool AllowReversedStrokeDirection { get; }
    }
}
