using UnityEngine;
using UnityEngine.EventSystems;
using Wizardoodles.Core;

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
            ShowSelection();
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

            HasSelection = true;
            SelectedMode = InteractionMode.Keyboard;
            selectionPanel.SetActive(false);
            penContent.SetActive(false);
            penModeRoot.SetActive(false);
            keyboardContent.SetActive(true);
            keyboardModeRoot.SetActive(true);
            titleText.text = "Wizardoodles · Modalidad Teclado";
            subtitleText.text = "Presiona la letra correcta para activar el hechizo";
            modeBadgeText.text = "TECLADO";
            ClearUiSelection();
            keyboardController.BeginMode();
        }

        public void SelectPen()
        {
            if (HasSelection)
            {
                return;
            }

            HasSelection = true;
            SelectedMode = InteractionMode.Pen;
            selectionPanel.SetActive(false);
            keyboardContent.SetActive(false);
            keyboardModeRoot.SetActive(false);
            penContent.SetActive(true);
            penModeRoot.SetActive(true);
            titleText.text = "Wizardoodles · Modalidad Lápiz";
            subtitleText.text = "Observa la runa y dibújala con el puntero";
            modeBadgeText.text = "LÁPIZ";
            ClearUiSelection();
            penController.BeginMode();
        }

        private void ShowSelection()
        {
            HasSelection = false;
            selectionPanel.SetActive(true);
            keyboardContent.SetActive(false);
            penContent.SetActive(false);
            keyboardModeRoot.SetActive(false);
            penModeRoot.SetActive(false);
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
