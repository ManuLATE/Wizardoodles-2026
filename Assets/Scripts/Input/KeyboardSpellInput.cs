using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Wizardoodles.Input
{
    /// <summary>
    /// Keyboard-only adapter built entirely on the new Input System.
    /// Gameplay letters and advancing are kept outside the UI navigation system.
    /// </summary>
    public sealed class KeyboardSpellInput : MonoBehaviour
    {
        private static readonly Key[] LetterKeys =
        {
            Key.A, Key.B, Key.C, Key.D, Key.E, Key.F, Key.G, Key.H, Key.I,
            Key.J, Key.K, Key.L, Key.M, Key.N, Key.O, Key.P, Key.Q, Key.R,
            Key.S, Key.T, Key.U, Key.V, Key.W, Key.X, Key.Y, Key.Z
        };

        private InputAction letterAction;
        private InputAction advanceAction;

        public event Action<Key> LetterPressed;
        public event Action AdvancePressed;

        public bool ActionsEnabled => letterAction != null && letterAction.enabled;

        private void Awake()
        {
            EnsureActionsCreated();
        }

        private void OnEnable()
        {
            EnsureActionsCreated();
            letterAction.Enable();
            advanceAction.Enable();
        }

        private void EnsureActionsCreated()
        {
            if (letterAction != null)
            {
                return;
            }

            letterAction = new InputAction("SubmitLetter", InputActionType.Button);
            foreach (Key key in LetterKeys)
            {
                letterAction.AddBinding($"<Keyboard>/{key.ToString().ToLowerInvariant()}");
            }

            advanceAction = new InputAction("AdvanceSpell", InputActionType.Button);
            advanceAction.AddBinding("<Keyboard>/space");
            advanceAction.AddBinding("<Keyboard>/enter");
            advanceAction.AddBinding("<Keyboard>/numpadEnter");

            letterAction.performed += HandleLetterPerformed;
            advanceAction.performed += HandleAdvancePerformed;
        }

        private void OnDisable()
        {
            letterAction?.Disable();
            advanceAction?.Disable();
        }

        private void OnDestroy()
        {
            if (letterAction != null)
            {
                letterAction.performed -= HandleLetterPerformed;
                letterAction.Dispose();
            }

            if (advanceAction != null)
            {
                advanceAction.performed -= HandleAdvancePerformed;
                advanceAction.Dispose();
            }
        }

        private void HandleLetterPerformed(InputAction.CallbackContext context)
        {
            if (context.control is KeyControl keyControl)
            {
                LetterPressed?.Invoke(keyControl.keyCode);
            }
        }

        private void HandleAdvancePerformed(InputAction.CallbackContext context)
        {
            AdvancePressed?.Invoke();
        }
    }
}
