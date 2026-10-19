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
        public Key ExpectedKey => spellOrchestrator.CurrentSpell != null
            ? spellOrchestrator.CurrentSpell.KeyboardKey
            : Key.None;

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
            spellOrchestrator.Initialize();
            PresentCurrentSpell();
        }

        private void OnDisable()
        {
            if (keyboardInput != null)
            {
                keyboardInput.LetterPressed -= ProcessKey;
                keyboardInput.AdvancePressed -= AdvanceToNextSpell;
            }
        }

        public void ProcessKey(Key pressedKey)
        {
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
            spellOrchestrator.ResolveAttempt(success);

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
            if (!WaitingForAdvance)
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
