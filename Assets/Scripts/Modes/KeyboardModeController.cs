using UnityEngine;
using UnityEngine.InputSystem;
using Wizardoodles.Core;
using Wizardoodles.Input;
using Wizardoodles.Spells;
using Wizardoodles.UI;

namespace Wizardoodles.Modes
{
    public sealed class KeyboardModeController : MonoBehaviour
    {
        [SerializeField] private KeyboardSpellInput keyboardInput;
        [SerializeField] private SpellOrchestrator spellOrchestrator;
        [SerializeField] private KeyboardModeView view;

        public InteractionMode Mode => InteractionMode.Keyboard;
        public bool WaitingForAdvance { get; private set; }
        public bool LastAttemptSucceeded { get; private set; }
        public int SuccessCount { get; private set; }
        public bool IsRunning => hasBegun && isActiveAndEnabled;
        public Key ExpectedKey => spellOrchestrator.CurrentSpell != null
            ? spellOrchestrator.CurrentSpell.KeyboardKey
            : Key.None;

        private bool hasBegun;

        private void OnEnable()
        {
            if (keyboardInput != null)
            {
                keyboardInput.LetterPressed += ProcessKey;
                keyboardInput.AdvancePressed += AdvanceToNextSpell;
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
                keyboardInput.AdvancePressed -= AdvanceToNextSpell;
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
            LastAttemptSucceeded = false;
            SuccessCount = 0;
            spellOrchestrator.Initialize(InteractionMode.Keyboard);
            PresentCurrentSpell();
        }

        public void ProcessKey(Key pressedKey)
        {
            if (!IsRunning)
            {
                return;
            }

            SpellDefinition spell = spellOrchestrator.CurrentSpell;
            if (spell == null)
            {
                return;
            }

            if (WaitingForAdvance)
            {
                view.ShowAdvanceRequired();
                return;
            }

            bool success = pressedKey == spell.KeyboardKey;
            LastAttemptSucceeded = success;
            if (!spellOrchestrator.ResolveAttempt(success))
            {
                return;
            }

            if (success)
            {
                WaitingForAdvance = true;
                SuccessCount++;
                view.ShowSuccess(spell);
            }
            else
            {
                view.ShowIncorrect(pressedKey);
            }
        }

        public void AdvanceToNextSpell()
        {
            if (!IsRunning || !WaitingForAdvance)
            {
                return;
            }

            if (spellOrchestrator.TryAdvance())
            {
                WaitingForAdvance = false;
                LastAttemptSucceeded = false;
                PresentCurrentSpell();
            }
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
