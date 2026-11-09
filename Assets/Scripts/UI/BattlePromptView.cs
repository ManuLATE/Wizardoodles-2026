using UnityEngine;
using Wizardoodles.Core;
using Wizardoodles.Spells;

namespace Wizardoodles.UI
{
    public sealed class BattlePromptView : MonoBehaviour
    {
        [SerializeField] private SpellOrchestrator spellOrchestrator;
        [SerializeField] private GameObject promptRoot;
        [SerializeField] private UnityEngine.UI.Text letterText;
        [SerializeField] private RuneGraphic runeGraphic;
        [SerializeField] private UnityEngine.UI.Text spellNameText;
        [SerializeField] private Color letterColor = new Color(0.19f, 0.09f, 0.04f, 1f);

        private bool hasMode;
        private InteractionMode mode;

        public bool IsShowingLetter => hasMode && mode == InteractionMode.Keyboard &&
                                       letterText != null && letterText.gameObject.activeSelf;
        public bool IsShowingRune => hasMode && mode == InteractionMode.Pen &&
                                     runeGraphic != null && runeGraphic.gameObject.activeSelf;
        public string DisplayedLetter => letterText != null ? letterText.text : string.Empty;
        public int RenderedRuneStrokeCount => runeGraphic != null
            ? runeGraphic.RenderedStrokeCount
            : 0;

        private void OnEnable()
        {
            if (spellOrchestrator != null)
            {
                spellOrchestrator.SpellChanged += HandleSpellChanged;
            }
        }

        private void OnDisable()
        {
            if (spellOrchestrator != null)
            {
                spellOrchestrator.SpellChanged -= HandleSpellChanged;
            }
        }

        public void SetMode(InteractionMode selectedMode)
        {
            mode = selectedMode;
            hasMode = true;
            promptRoot?.SetActive(true);

            if (spellOrchestrator != null && spellOrchestrator.CurrentSpell != null)
            {
                HandleSpellChanged(spellOrchestrator.CurrentSpell);
            }
        }

        public void HidePrompt()
        {
            hasMode = false;
            promptRoot?.SetActive(false);
        }

        private void HandleSpellChanged(SpellDefinition spell)
        {
            if (!hasMode || spell == null)
            {
                return;
            }

            bool keyboardMode = mode == InteractionMode.Keyboard;
            if (letterText != null)
            {
                letterText.gameObject.SetActive(keyboardMode);
                letterText.text = keyboardMode
                    ? spell.KeyboardKey.ToString().ToUpperInvariant()
                    : string.Empty;
                letterText.color = letterColor;
            }

            if (runeGraphic != null)
            {
                runeGraphic.gameObject.SetActive(!keyboardMode);
                runeGraphic.SetSpell(keyboardMode ? null : spell);
            }

            if (spellNameText != null)
            {
                spellNameText.text = spell.DisplayName;
            }
        }
    }
}
