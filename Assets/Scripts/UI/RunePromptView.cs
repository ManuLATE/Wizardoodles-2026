using UnityEngine;
using Wizardoodles.Runes;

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

        public void ShowRune(RuneDefinition rune)
        {
            spellNameText.text = rune.DisplayName;
            feedbackText.text = "Dibuja la runa de un solo trazo";
            validationNoticeText.text =
                "Se evaluará automáticamente al levantar el lápiz o soltar el ratón";
            checkButtonText.text = "";
            feedbackPanel.color = NeutralColor;
            ShowingRecognitionSuccess = false;
            RenderRune(rune);
        }

        public void ShowRejected(string message)
        {
            feedbackText.text = message;
            validationNoticeText.text =
                "El trazo se limpió. Puedes intentarlo otra vez sin perder vida";
            checkButtonText.text = "";
            feedbackPanel.color = FailureColor;
            ShowingRecognitionSuccess = false;
        }

        public void ShowRecognized(RuneDefinition rune, string detail)
        {
            string spellName = rune.EffectSpell != null
                ? rune.EffectSpell.DisplayName
                : rune.DisplayName;
            feedbackText.text = $"¡Hechizo activado: {spellName}!";
            validationNoticeText.text = "Nueva runa preparada y reloj reiniciado";
            checkButtonText.text = "";
            feedbackPanel.color = SuccessColor;
            ShowingRecognitionSuccess = true;
        }

        public void ShowCleared()
        {
            feedbackText.text = "Área limpia. Dibuja la runa cuando estés listo.";
            validationNoticeText.text = "El temporizador continúa mientras dibujas";
            feedbackPanel.color = NeutralColor;
            ShowingRecognitionSuccess = false;
        }

        public void ShowTimeout()
        {
            feedbackText.text = "Se acabó el tiempo. Intenta la misma runa otra vez.";
            validationNoticeText.text = "El área se limpió y el reloj volvió a empezar";
            checkButtonText.text = "";
            feedbackPanel.color = FailureColor;
            ShowingRecognitionSuccess = false;
        }

        private void RenderRune(RuneDefinition rune)
        {
            if (referenceLine == null)
            {
                return;
            }

            var points = rune.GetRuneStroke(0);
            int count = points.Count;
            referenceLine.positionCount = count;
            Color effectColor = rune.EffectSpell != null
                ? rune.EffectSpell.EffectColor
                : Color.magenta;
            referenceLine.startColor = effectColor;
            referenceLine.endColor = effectColor;

            for (int index = 0; index < count; index++)
            {
                Vector2 point = points[index] * runeScale;
                referenceLine.SetPosition(index, new Vector3(point.x, point.y, -0.1f));
            }
        }
    }
}
