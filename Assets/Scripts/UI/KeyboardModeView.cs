using UnityEngine;
using UnityEngine.InputSystem;
using Wizardoodles.Spells;

namespace Wizardoodles.UI
{
    public sealed class KeyboardModeView : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Text spellNameText;
        [SerializeField] private UnityEngine.UI.Text letterText;
        [SerializeField] private UnityEngine.UI.Text feedbackText;
        [SerializeField] private UnityEngine.UI.Text advanceHintText;
        [SerializeField] private UnityEngine.UI.Image feedbackPanel;

        private static readonly Color NeutralColor = new Color(0.16f, 0.20f, 0.32f, 0.96f);
        private static readonly Color SuccessColor = new Color(0.10f, 0.52f, 0.35f, 0.98f);
        private static readonly Color FailureColor = new Color(0.72f, 0.20f, 0.28f, 0.98f);

        public string DisplayedLetter => letterText != null ? letterText.text : string.Empty;
        public string FeedbackMessage => feedbackText != null ? feedbackText.text : string.Empty;

        public void ShowSpell(SpellDefinition spell)
        {
            spellNameText.text = spell.DisplayName;
            letterText.text = spell.KeyboardKey.ToString().ToUpperInvariant();
            letterText.color = spell.EffectColor;
            feedbackText.text = "Presiona la letra que aparece en pantalla";
            advanceHintText.text = "";
            feedbackPanel.color = NeutralColor;
        }

        public void ShowIncorrect(Key pressedKey)
        {
            feedbackText.text = $"¡Casi! Presionaste {pressedKey}. Inténtalo otra vez.";
            advanceHintText.text = "Puedes volver a intentarlo ahora";
            feedbackPanel.color = FailureColor;
        }

        public void ShowSuccess(SpellDefinition spell)
        {
            feedbackText.text = $"¡Correcto! Activaste {spell.DisplayName}.";
            advanceHintText.text = "Pulsa ESPACIO o ENTER para el siguiente hechizo";
            feedbackPanel.color = SuccessColor;
        }

        public void ShowAdvanceRequired()
        {
            advanceHintText.text = "Pulsa ESPACIO o ENTER para continuar";
        }
    }
}
