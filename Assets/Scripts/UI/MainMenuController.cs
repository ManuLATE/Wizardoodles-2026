using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using Wizardoodles.Core;

namespace Wizardoodles.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Button modeButton;
        [SerializeField] private UnityEngine.UI.Button creditsButton;
        [SerializeField] private UnityEngine.UI.Button exitButton;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private UnityEngine.UI.Button closeCreditsButton;

        public bool CreditsVisible => creditsPanel != null && creditsPanel.activeSelf;

        private void Awake()
        {
            GameSessionConfig.Clear();
            if (creditsPanel != null)
            {
                creditsPanel.SetActive(false);
            }

            SetMainButtonsInteractable(true);
        }

        private void OnEnable()
        {
            modeButton?.onClick.AddListener(OpenModeSelection);
            creditsButton?.onClick.AddListener(ShowCredits);
            exitButton?.onClick.AddListener(QuitGame);
            closeCreditsButton?.onClick.AddListener(HideCredits);
        }

        private void OnDisable()
        {
            modeButton?.onClick.RemoveListener(OpenModeSelection);
            creditsButton?.onClick.RemoveListener(ShowCredits);
            exitButton?.onClick.RemoveListener(QuitGame);
            closeCreditsButton?.onClick.RemoveListener(HideCredits);
        }

        public void OpenModeSelection()
        {
            GameSessionConfig.Clear();
            SceneManager.LoadScene("ModeSelection");
        }

        public void ShowCredits()
        {
            if (creditsPanel != null)
            {
                SetMainButtonsInteractable(false);
                creditsPanel.SetActive(true);
                closeCreditsButton?.Select();
            }
        }

        public void HideCredits()
        {
            if (creditsPanel != null)
            {
                creditsPanel.SetActive(false);
                SetMainButtonsInteractable(true);
                creditsButton?.Select();
            }
        }

        private void SetMainButtonsInteractable(bool interactable)
        {
            if (modeButton != null)
            {
                modeButton.interactable = interactable;
            }

            if (creditsButton != null)
            {
                creditsButton.interactable = interactable;
            }

            if (exitButton != null)
            {
                exitButton.interactable = interactable;
            }

            if (!interactable && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
