using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Wizardoodles.Core;

namespace Wizardoodles.UI
{
    public sealed class CombatInstructionController : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private UnityEngine.UI.Image instructionImage;
        [SerializeField] private Sprite keyboardInstructionSprite;
        [SerializeField] private Sprite penInstructionSprite;
        [SerializeField] private UnityEngine.UI.Button continueButton;

        private Action continueAction;

        public bool IsVisible { get; private set; }
        public InteractionMode VisibleMode { get; private set; }
        public int ShowCount { get; private set; }
        public int DismissCount { get; private set; }

        private void OnEnable()
        {
            continueButton?.onClick.AddListener(Continue);
        }

        private void OnDisable()
        {
            continueButton?.onClick.RemoveListener(Continue);
        }

        public void Show(InteractionMode mode, Action onContinue)
        {
            VisibleMode = mode;
            continueAction = onContinue;
            IsVisible = true;
            ShowCount++;

            if (instructionImage != null)
            {
                instructionImage.sprite = mode == InteractionMode.Keyboard
                    ? keyboardInstructionSprite
                    : penInstructionSprite;
                instructionImage.preserveAspect = true;
            }

            GameObject root = panelRoot != null ? panelRoot : gameObject;
            root.SetActive(true);
            root.transform.SetAsLastSibling();
            continueButton?.Select();
        }

        public void Continue()
        {
            if (!IsVisible)
            {
                return;
            }

            IsVisible = false;
            DismissCount++;
            Action action = continueAction;
            continueAction = null;

            GameObject root = panelRoot != null ? panelRoot : gameObject;
            root.SetActive(false);
            action?.Invoke();
        }

        public void HideImmediately()
        {
            IsVisible = false;
            continueAction = null;
            GameObject root = panelRoot != null ? panelRoot : gameObject;
            root.SetActive(false);

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
}
