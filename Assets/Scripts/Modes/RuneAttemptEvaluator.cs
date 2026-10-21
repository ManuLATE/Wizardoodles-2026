using Wizardoodles.Drawing;
using Wizardoodles.Spells;

namespace Wizardoodles.Modes
{
    public readonly struct RuneEvaluationResult
    {
        public RuneEvaluationResult(
            bool accepted,
            float similarityScore,
            float acceptanceThreshold,
            string message)
        {
            Accepted = accepted;
            SimilarityScore = UnityEngine.Mathf.Clamp01(similarityScore);
            AcceptanceThreshold = UnityEngine.Mathf.Clamp01(acceptanceThreshold);
            Message = message;
        }

        public bool Accepted { get; }
        public float SimilarityScore { get; }
        public float AcceptanceThreshold { get; }
        public string Message { get; }
    }

    /// <summary>
    /// Strategy boundary so the pen flow does not depend on one recognizer implementation.
    /// </summary>
    public abstract class RuneAttemptEvaluator : UnityEngine.MonoBehaviour
    {
        public abstract RuneEvaluationResult Evaluate(
            DrawingController drawingController,
            SpellDefinition expectedSpell);
    }
}
