using UnityEngine;
using UnityEngine.EventSystems;
using Wizardoodles.Battle;
using Wizardoodles.Core;
using Wizardoodles.UI;

namespace Wizardoodles.Modes
{
    public sealed class InteractionModeSelector : MonoBehaviour
    {
        [Header("Mode Roots")]
        [SerializeField] private GameObject selectionPanel;
        [SerializeField] private GameObject keyboardContent;
        [SerializeField] private GameObject penContent;
        [SerializeField] private GameObject keyboardModeRoot;
        [SerializeField] private GameObject penModeRoot;

        [Header("Controllers")]
        [SerializeField] private KeyboardModeController keyboardController;
        [SerializeField] private PenModeController penController;
        [SerializeField] private BattlePromptView battlePromptView;
        [SerializeField] private BattleSceneController battleSceneController;

        [Header("Selection UI")]
        [SerializeField] private UnityEngine.UI.Button keyboardButton;
        [SerializeField] private UnityEngine.UI.Button penButton;
        [SerializeField] private UnityEngine.UI.Text titleText;
        [SerializeField] private UnityEngine.UI.Text subtitleText;
        [SerializeField] private UnityEngine.UI.Text modeBadgeText;

        public bool HasSelection { get; private set; }
        public InteractionMode SelectedMode { get; private set; }

        private void Awake()
        {
            if (GameSessionConfig.TryConsumeMode(out InteractionMode mode))
            {
                ApplySelection(mode);
            }
            else
            {
                ShowSelection();
            }
        }

        private void OnEnable()
        {
            keyboardButton.onClick.AddListener(SelectKeyboard);
            penButton.onClick.AddListener(SelectPen);
        }

        private void OnDisable()
        {
            keyboardButton.onClick.RemoveListener(SelectKeyboard);
            penButton.onClick.RemoveListener(SelectPen);
        }

        public void SelectKeyboard()
        {
            if (HasSelection)
            {
                return;
            }

            ApplySelection(InteractionMode.Keyboard);
        }

        public void SelectPen()
        {
            if (HasSelection)
            {
                return;
            }

            ApplySelection(InteractionMode.Pen);
        }

        private void ApplySelection(InteractionMode mode)
        {
            HasSelection = true;
            SelectedMode = mode;
            bool keyboardSelected = mode == InteractionMode.Keyboard;

            selectionPanel.SetActive(false);
            keyboardContent.SetActive(keyboardSelected);
            keyboardModeRoot.SetActive(keyboardSelected);
            penContent.SetActive(!keyboardSelected);
            penModeRoot.SetActive(!keyboardSelected);
            battlePromptView?.SetMode(mode);
            battleSceneController?.SetMode(mode);

            if (keyboardSelected)
            {
                titleText.text = "Wizardoodles · Modalidad Teclado";
                subtitleText.text = "Presiona la letra correcta para activar el hechizo";
                modeBadgeText.text = "TECLADO";
                keyboardController.BeginMode();
            }
            else
            {
                titleText.text = "Wizardoodles · Modalidad Lápiz";
                subtitleText.text = "Observa la runa y dibújala con el puntero";
                modeBadgeText.text = "LÁPIZ";
                penController.BeginMode();
            }

            ClearUiSelection();
        }

        private void ShowSelection()
        {
            HasSelection = false;
            selectionPanel.SetActive(true);
            keyboardContent.SetActive(false);
            penContent.SetActive(false);
            keyboardModeRoot.SetActive(false);
            penModeRoot.SetActive(false);
            battlePromptView?.HidePrompt();
            titleText.text = "Wizardoodles";
            subtitleText.text = "Elige cómo quieres activar los hechizos";
            modeBadgeText.text = "INICIO";
        }

        private static void ClearUiSelection()
        {
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
}
