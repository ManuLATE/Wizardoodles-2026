using UnityEngine;
using UnityEngine.InputSystem;
using Wizardoodles.Core;
using Wizardoodles.Runes;
using Wizardoodles.Spells;

namespace Wizardoodles.UI
{
    public sealed class BattlePromptView : MonoBehaviour
    {
        [SerializeField] private SpellOrchestrator spellOrchestrator;
        [SerializeField] private GameObject promptRoot;
        [SerializeField] private UnityEngine.UI.Text letterText;
        [SerializeField] private RuneGraphic runeGraphic;
        [SerializeField] private UnityEngine.UI.Image runeImage;
        [SerializeField] private UnityEngine.UI.Text spellNameText;
        [SerializeField] private Color letterColor = new Color(0.19f, 0.09f, 0.04f, 1f);

        private bool hasMode;
        private InteractionMode mode;

        public bool IsShowingLetter => hasMode && mode == InteractionMode.Keyboard &&
                                       letterText != null && letterText.gameObject.activeSelf;
        public bool IsShowingRune => hasMode && mode == InteractionMode.Pen &&
                                     runeImage != null && runeImage.gameObject.activeSelf;
        public string DisplayedLetter => letterText != null ? letterText.text : string.Empty;
        public string DisplayedRuneId { get; private set; } = string.Empty;
        public int RenderedRuneStrokeCount => IsShowingRune &&
                                              spellOrchestrator?.CurrentRune != null
            ? spellOrchestrator.CurrentRune.RuneStrokeCount
            : 0;

        private void OnEnable()
        {
            if (spellOrchestrator != null)
            {
                spellOrchestrator.SpellChanged += HandleSpellChanged;
                spellOrchestrator.RuneChanged += HandleRuneChanged;

                if (hasMode && mode == InteractionMode.Pen &&
                    spellOrchestrator.CurrentRune != null)
                {
                    HandleRuneChanged(spellOrchestrator.CurrentRune);
                }
                else if (hasMode && spellOrchestrator.CurrentSpell != null)
                {
                    HandleSpellChanged(spellOrchestrator.CurrentSpell);
                }
            }
        }

        private void OnDisable()
        {
            if (spellOrchestrator != null)
            {
                spellOrchestrator.SpellChanged -= HandleSpellChanged;
                spellOrchestrator.RuneChanged -= HandleRuneChanged;
            }
        }

        public void SetMode(InteractionMode selectedMode)
        {
            mode = selectedMode;
            hasMode = true;
            promptRoot?.SetActive(true);

            if (selectedMode == InteractionMode.Pen &&
                spellOrchestrator != null && spellOrchestrator.CurrentRune != null)
            {
                HandleRuneChanged(spellOrchestrator.CurrentRune);
            }
            else if (spellOrchestrator != null && spellOrchestrator.CurrentSpell != null)
            {
                HandleSpellChanged(spellOrchestrator.CurrentSpell);
            }
        }

        public void HidePrompt()
        {
            hasMode = false;
            DisplayedRuneId = string.Empty;
            promptRoot?.SetActive(false);
        }

        public void ShowKeyboardTarget(Key expectedKey, SpellDefinition spell)
        {
            if (!hasMode || mode != InteractionMode.Keyboard || spell == null)
            {
                return;
            }

            promptRoot?.SetActive(true);
            if (letterText != null)
            {
                letterText.gameObject.SetActive(true);
                letterText.text = expectedKey.ToString().ToUpperInvariant();
                letterText.color = letterColor;
            }

            if (runeGraphic != null)
            {
                runeGraphic.gameObject.SetActive(false);
                runeGraphic.SetSpell(null);
            }

            if (runeImage != null)
            {
                runeImage.gameObject.SetActive(false);
                runeImage.sprite = null;
            }

            DisplayedRuneId = string.Empty;
            if (spellNameText != null)
            {
                spellNameText.text = spell.DisplayName;
            }
        }

        private void HandleSpellChanged(SpellDefinition spell)
        {
            if (!hasMode || spell == null || mode != InteractionMode.Keyboard)
            {
                return;
            }

            ShowKeyboardTarget(spell.KeyboardKey, spell);
        }

        private void HandleRuneChanged(RuneDefinition rune)
        {
            if (!hasMode || rune == null || mode != InteractionMode.Pen)
            {
                return;
            }

            if (letterText != null)
            {
                letterText.gameObject.SetActive(false);
                letterText.text = string.Empty;
            }

            if (runeGraphic != null)
            {
                runeGraphic.gameObject.SetActive(false);
                runeGraphic.SetSpell(null);
            }

            if (runeImage != null)
            {
                runeImage.gameObject.SetActive(true);
                runeImage.sprite = rune.ReferenceSprite;
                runeImage.color = Color.white;
                runeImage.preserveAspect = true;
            }

            DisplayedRuneId = rune.RuneId;
            if (spellNameText != null)
            {
                spellNameText.text = rune.DisplayName;
            }
        }
    }
}
