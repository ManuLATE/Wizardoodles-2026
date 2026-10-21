using UnityEngine;
using Wizardoodles.Spells;

namespace Wizardoodles.UI
{
    public sealed class RunePromptView : MonoBehaviour
    {
        [SerializeField] private LineRenderer referenceLine;
        [SerializeField] private UnityEngine.UI.Text spellNameText;
        [SerializeField] private UnityEngine.UI.Text feedbackText;
        [SerializeField] private UnityEngine.UI.Text validationNoticeText;
        [SerializeField] private UnityEngine.UI.Text checkButtonText;
        [SerializeField] private UnityEngine.UI.Image feedbackPanel;
        [SerializeField, Min(0.1f)] private float runeScale = 1.35f;

        private static readonly Color NeutralColor = new Color(0.16f, 0.20f, 0.32f, 0.96f);
        private static readonly Color SuccessColor = new Color(0.10f, 0.52f, 0.35f, 0.98f);
        private static readonly Color FailureColor = new Color(0.72f, 0.20f, 0.28f, 0.98f);

        public string FeedbackMessage => feedbackText != null ? feedbackText.text : string.Empty;
        public int RenderedRunePointCount => referenceLine != null ? referenceLine.positionCount : 0;
        public bool ShowingRecognitionSuccess { get; private set; }

        public void ShowSpell(SpellDefinition spell)
        {
            spellNameText.text = spell.DisplayName;
            feedbackText.text = "Reproduce la runa en el área de dibujo";
            validationNoticeText.text =
                "Reconocimiento geométrico con umbral provisional sujeto a calibración";
            checkButtonText.text = "Comprobar";
            feedbackPanel.color = NeutralColor;
            ShowingRecognitionSuccess = false;
            RenderRune(spell);
        }

        public void ShowRejected(string message)
        {
            feedbackText.text = message;
            validationNoticeText.text = "Puedes corregir el dibujo o limpiarlo y volver a intentar";
            checkButtonText.text = "Comprobar";
            feedbackPanel.color = FailureColor;
            ShowingRecognitionSuccess = false;
        }

        public void ShowRecognized(SpellDefinition spell, string detail)
        {
            feedbackText.text = $"¡Hechizo activado: {spell.DisplayName}!";
            validationNoticeText.text = detail;
            checkButtonText.text = "Siguiente runa";
            feedbackPanel.color = SuccessColor;
            ShowingRecognitionSuccess = true;
        }

        public void ShowCleared()
        {
            feedbackText.text = "Área limpia. Dibuja la runa cuando estés listo.";
            validationNoticeText.text =
                "Reconocimiento geométrico con umbral provisional sujeto a calibración";
            feedbackPanel.color = NeutralColor;
            ShowingRecognitionSuccess = false;
        }

        private void RenderRune(SpellDefinition spell)
        {
            if (referenceLine == null)
            {
                return;
            }

            int count = spell.RuneReferencePoints.Count;
            referenceLine.positionCount = count;
            referenceLine.startColor = spell.EffectColor;
            referenceLine.endColor = spell.EffectColor;

            for (int index = 0; index < count; index++)
            {
                Vector2 point = spell.RuneReferencePoints[index] * runeScale;
                referenceLine.SetPosition(index, new Vector3(point.x, point.y, -0.1f));
            }
        }
    }
}
