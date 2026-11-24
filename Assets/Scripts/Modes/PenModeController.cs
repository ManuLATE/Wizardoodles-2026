using UnityEngine;
using Wizardoodles.Battle;
using Wizardoodles.Core;
using Wizardoodles.Drawing;
using Wizardoodles.Runes;
using Wizardoodles.Spells;
using Wizardoodles.UI;

namespace Wizardoodles.Modes
{
    public sealed class PenModeController : MonoBehaviour
    {
        [SerializeField] private DrawingController drawingController;
        [SerializeField] private RuneAttemptEvaluator runeEvaluator;
        [SerializeField] private SpellOrchestrator spellOrchestrator;
        [SerializeField] private RunePromptView view;
        [SerializeField] private UnityEngine.UI.Button clearButton;
        [SerializeField] private TurnTimerController turnTimerController;
        [SerializeField] private EnemyHealthController enemyHealthController;

        private bool hasBegun;

        public InteractionMode Mode => InteractionMode.Pen;
        public bool IsRunning => hasBegun && isActiveAndEnabled;
        public bool WaitingForAdvance => false;
        public bool LastAttemptAccepted { get; private set; }
        public int SuccessCount { get; private set; }

        private void OnEnable()
        {
            if (drawingController != null)
            {
                drawingController.StrokeCompleted += HandleStrokeCompleted;
            }

            if (clearButton != null)
            {
                clearButton.onClick.AddListener(ClearDrawing);
            }

            if (turnTimerController != null)
            {
                turnTimerController.TurnExpired += HandleTurnExpired;
            }
        }

        private void Start()
        {
            if (!hasBegun)
            {
                BeginMode();
            }
        }

        private void OnDisable()
        {
            if (drawingController != null)
            {
                drawingController.StrokeCompleted -= HandleStrokeCompleted;
            }

            if (clearButton != null)
            {
                clearButton.onClick.RemoveListener(ClearDrawing);
            }

            if (turnTimerController != null)
            {
                turnTimerController.TurnExpired -= HandleTurnExpired;
                turnTimerController.StopTimer();
            }

            hasBegun = false;
        }

        public void BeginMode()
        {
            if (hasBegun)
            {
                return;
            }

            hasBegun = true;
            LastAttemptAccepted = false;
            SuccessCount = 0;
            drawingController.ClearDrawing();
            spellOrchestrator.Initialize(InteractionMode.Pen);
            PresentCurrentSpell();
            turnTimerController?.StartTurn();
        }

        public void CheckOrAdvance()
        {
            EvaluateCurrentStroke();
        }

        private void HandleStrokeCompleted()
        {
            EvaluateCurrentStroke();
        }

        private void EvaluateCurrentStroke()
        {
            if (!IsRunning || drawingController == null ||
                drawingController.StrokeCount == 0)
            {
                return;
            }

            if (turnTimerController != null &&
                !turnTimerController.TryPauseForEvaluation())
            {
                return;
            }

            RuneDefinition rune = spellOrchestrator.CurrentRune;
            if (rune == null || runeEvaluator == null)
            {
                turnTimerController?.ResumeAfterEvaluation();
                return;
            }

            RuneEvaluationResult result = runeEvaluator.Evaluate(drawingController, rune);
            LastAttemptAccepted = result.Accepted;
            if (!spellOrchestrator.ResolveAttempt(result.Accepted))
            {
                turnTimerController?.ResumeAfterEvaluation();
                return;
            }

            if (!result.Accepted)
            {
                view.ShowRejected(result.Message);
                drawingController.ClearDrawing();
                turnTimerController?.ResumeAfterEvaluation();
                return;
            }

            SuccessCount++;
            drawingController.ClearDrawing();
            if (enemyHealthController != null && enemyHealthController.IsDefeated)
            {
                view.ShowRecognized(rune, result.Message);
                turnTimerController?.StopTimer();
                return;
            }

            if (!spellOrchestrator.TryAdvance())
            {
                turnTimerController?.ResumeAfterEvaluation();
                return;
            }

            PresentCurrentSpell();
            view.ShowRecognized(rune, result.Message);
            turnTimerController?.StartTurn();
        }

        public void ClearDrawing()
        {
            drawingController.ClearDrawing();
            view.ShowCleared();
        }

        private void HandleTurnExpired()
        {
            LastAttemptAccepted = false;
            drawingController.ClearDrawing();
            view.ShowTimeout();
        }

        private void PresentCurrentSpell()
        {
            RuneDefinition rune = spellOrchestrator.CurrentRune;
            if (rune != null)
            {
                view.ShowRune(rune);
            }
        }
    }
}
