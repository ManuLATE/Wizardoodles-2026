using UnityEngine;
using UnityEngine.InputSystem;
using Wizardoodles.Battle;
using Wizardoodles.Core;
using Wizardoodles.Input;
using Wizardoodles.Spells;
using Wizardoodles.UI;

namespace Wizardoodles.Modes
{
    public sealed class KeyboardModeController : MonoBehaviour
    {
        private static readonly Key[] LetterKeys =
        {
            Key.A, Key.B, Key.C, Key.D, Key.E, Key.F, Key.G, Key.H, Key.I,
            Key.J, Key.K, Key.L, Key.M, Key.N, Key.O, Key.P, Key.Q, Key.R,
            Key.S, Key.T, Key.U, Key.V, Key.W, Key.X, Key.Y, Key.Z
        };

        [SerializeField] private KeyboardSpellInput keyboardInput;
        [SerializeField] private SpellOrchestrator spellOrchestrator;
        [SerializeField] private KeyboardModeView view;
        [SerializeField] private BattlePromptView battlePromptView;
        [SerializeField] private TurnTimerController turnTimerController;
        [SerializeField] private EnemyHealthController enemyHealthController;

        public InteractionMode Mode => InteractionMode.Keyboard;
        public bool WaitingForAdvance => false;
        public bool LastAttemptSucceeded { get; private set; }
        public int SuccessCount { get; private set; }
        public bool IsRunning => hasBegun && isActiveAndEnabled;
        public Key ExpectedKey { get; private set; } = Key.None;

        private bool hasBegun;

        private void OnEnable()
        {
            if (keyboardInput != null)
            {
                keyboardInput.LetterPressed += ProcessKey;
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
            if (keyboardInput != null)
            {
                keyboardInput.LetterPressed -= ProcessKey;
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
            LastAttemptSucceeded = false;
            SuccessCount = 0;
            spellOrchestrator.Initialize(InteractionMode.Keyboard);
            SelectNextLetter();
            PresentCurrentSpell();
            turnTimerController?.StartTurn();
        }

        public void ProcessKey(Key pressedKey)
        {
            if (!IsRunning)
            {
                return;
            }

            if (turnTimerController != null &&
                !turnTimerController.TryPauseForEvaluation())
            {
                return;
            }

            SpellDefinition spell = spellOrchestrator.CurrentSpell;
            if (spell == null)
            {
                turnTimerController?.ResumeAfterEvaluation();
                return;
            }

            bool success = pressedKey == ExpectedKey;
            LastAttemptSucceeded = success;
            if (!spellOrchestrator.ResolveAttempt(success))
            {
                turnTimerController?.ResumeAfterEvaluation();
                return;
            }

            if (!success)
            {
                view.ShowIncorrect(pressedKey);
                turnTimerController?.ResumeAfterEvaluation();
                return;
            }

            SuccessCount++;
            if (enemyHealthController != null && enemyHealthController.IsDefeated)
            {
                view.ShowSuccess(spell);
                turnTimerController?.StopTimer();
                return;
            }

            if (!spellOrchestrator.TryAdvance())
            {
                turnTimerController?.ResumeAfterEvaluation();
                return;
            }

            SelectNextLetter();
            PresentCurrentSpell();
            view.ShowSuccess(spell);
            turnTimerController?.StartTurn();
        }

        private void HandleTurnExpired()
        {
            LastAttemptSucceeded = false;
            view.ShowTimeout();
        }

        private void PresentCurrentSpell()
        {
            SpellDefinition spell = spellOrchestrator.CurrentSpell;
            if (spell != null)
            {
                view.ShowSpell(spell, ExpectedKey);
                battlePromptView?.ShowKeyboardTarget(ExpectedKey, spell);
            }
        }

        private void SelectNextLetter()
        {
            Key previousKey = ExpectedKey;
            int index = Random.Range(0, LetterKeys.Length);
            if (LetterKeys.Length > 1 && LetterKeys[index] == previousKey)
            {
                index = (index + 1) % LetterKeys.Length;
            }

            ExpectedKey = LetterKeys[index];
            LastAttemptSucceeded = false;
        }
    }
}
