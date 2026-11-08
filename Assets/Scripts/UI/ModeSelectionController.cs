using UnityEngine;
using UnityEngine.SceneManagement;
using Wizardoodles.Core;

namespace Wizardoodles.UI
{
    public sealed class ModeSelectionController : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private UnityEngine.UI.Button keyboardButton;
        [SerializeField] private UnityEngine.UI.Button tabletButton;
        [SerializeField] private UnityEngine.UI.Button playButton;
        [SerializeField] private UnityEngine.UI.Button backButton;

        [Header("Selection feedback")]
        [SerializeField] private UnityEngine.UI.Outline keyboardHighlight;
        [SerializeField] private UnityEngine.UI.Outline tabletHighlight;
        [SerializeField] private UnityEngine.UI.Image playButtonImage;
        [SerializeField, Range(1f, 1.2f)] private float selectedScale = 1.06f;
        [SerializeField] private Color enabledPlayColor = Color.white;
        [SerializeField] private Color disabledPlayColor = new Color(0.55f, 0.55f, 0.55f, 0.65f);

        private bool hasSelection;
        private InteractionMode selectedMode;

        public bool HasSelection => hasSelection;
        public InteractionMode SelectedMode => selectedMode;
        public bool CanPlay => playButton != null && playButton.interactable;

        private void Awake()
        {
            GameSessionConfig.Clear();
            hasSelection = false;
            SetSelectionVisuals(false, false);
            SetPlayAvailable(false);
        }

        private void OnEnable()
        {
            keyboardButton?.onClick.AddListener(SelectKeyboard);
            tabletButton?.onClick.AddListener(SelectTablet);
            playButton?.onClick.AddListener(StartGame);
            backButton?.onClick.AddListener(ReturnToMainMenu);
        }

        private void OnDisable()
        {
            keyboardButton?.onClick.RemoveListener(SelectKeyboard);
            tabletButton?.onClick.RemoveListener(SelectTablet);
            playButton?.onClick.RemoveListener(StartGame);
            backButton?.onClick.RemoveListener(ReturnToMainMenu);
        }

        public void SelectKeyboard()
        {
            SelectMode(InteractionMode.Keyboard);
        }

        public void SelectTablet()
        {
            SelectMode(InteractionMode.Pen);
        }

        public void StartGame()
        {
            if (!hasSelection)
            {
                return;
            }

            GameSessionConfig.SetMode(selectedMode);
            SceneManager.LoadScene("InteractionPrototype");
        }

        public void ReturnToMainMenu()
        {
            GameSessionConfig.Clear();
            SceneManager.LoadScene("MainMenu");
        }

        private void SelectMode(InteractionMode mode)
        {
            hasSelection = true;
            selectedMode = mode;
            bool keyboardSelected = mode == InteractionMode.Keyboard;
            SetSelectionVisuals(keyboardSelected, !keyboardSelected);
            SetPlayAvailable(true);
        }

        private void SetSelectionVisuals(bool keyboardSelected, bool tabletSelected)
        {
            if (keyboardHighlight != null)
            {
                keyboardHighlight.enabled = keyboardSelected;
            }

            if (tabletHighlight != null)
            {
                tabletHighlight.enabled = tabletSelected;
            }

            if (keyboardButton != null)
            {
                keyboardButton.transform.localScale =
                    Vector3.one * (keyboardSelected ? selectedScale : 1f);
            }

            if (tabletButton != null)
            {
                tabletButton.transform.localScale =
                    Vector3.one * (tabletSelected ? selectedScale : 1f);
            }
        }

        private void SetPlayAvailable(bool available)
        {
            if (playButton != null)
            {
                playButton.interactable = available;
            }

            if (playButtonImage != null)
            {
                playButtonImage.color = available ? enabledPlayColor : disabledPlayColor;
            }
        }
    }
}
