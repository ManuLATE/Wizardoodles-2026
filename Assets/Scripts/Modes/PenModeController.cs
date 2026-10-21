using UnityEngine;
using Wizardoodles.Core;
using Wizardoodles.Drawing;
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
        [SerializeField] private UnityEngine.UI.Button checkButton;
        [SerializeField] private UnityEngine.UI.Button clearButton;

        private bool hasBegun;

        public InteractionMode Mode => InteractionMode.Pen;
        public bool IsRunning => hasBegun && isActiveAndEnabled;
        public bool WaitingForAdvance { get; private set; }
        public bool LastAttemptAccepted { get; private set; }
        public int SuccessCount { get; private set; }

        private void OnEnable()
        {
            if (checkButton != null)
            {
                checkButton.onClick.AddListener(CheckOrAdvance);
            }

            if (clearButton != null)
            {
                clearButton.onClick.AddListener(ClearDrawing);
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
            if (checkButton != null)
            {
                checkButton.onClick.RemoveListener(CheckOrAdvance);
            }

            if (clearButton != null)
            {
                clearButton.onClick.RemoveListener(ClearDrawing);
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
            WaitingForAdvance = false;
            LastAttemptAccepted = false;
            SuccessCount = 0;
            drawingController.ClearDrawing();
            spellOrchestrator.Initialize();
            PresentCurrentSpell();
        }

        public void CheckOrAdvance()
        {
            if (!IsRunning)
            {
                return;
            }

            if (WaitingForAdvance)
            {
                AdvanceToNextSpell();
                return;
            }

            SpellDefinition spell = spellOrchestrator.CurrentSpell;
            if (spell == null || runeEvaluator == null)
            {
                return;
            }

            RuneEvaluationResult result = runeEvaluator.Evaluate(drawingController, spell);
            LastAttemptAccepted = result.Accepted;
            spellOrchestrator.ResolveAttempt(result.Accepted);

            if (result.Accepted)
            {
                WaitingForAdvance = true;
                SuccessCount++;
                view.ShowRecognized(spell, result.Message);
            }
            else
            {
                view.ShowRejected(result.Message);
            }
        }

        public void ClearDrawing()
        {
            drawingController.ClearDrawing();
            if (!WaitingForAdvance)
            {
                view.ShowCleared();
            }
        }

        private void AdvanceToNextSpell()
        {
            if (!spellOrchestrator.TryAdvance())
            {
                return;
            }

            WaitingForAdvance = false;
            LastAttemptAccepted = false;
            drawingController.ClearDrawing();
            PresentCurrentSpell();
        }

        private void PresentCurrentSpell()
        {
            SpellDefinition spell = spellOrchestrator.CurrentSpell;
            if (spell != null)
            {
                view.ShowSpell(spell);
            }
        }
    }
}
