using System.Collections;
using UnityEngine;

namespace Wizardoodles.Spells
{
    public sealed class SpellEffectPlayer : MonoBehaviour
    {
        [SerializeField] private SpellOrchestrator spellOrchestrator;
        [SerializeField] private UnityEngine.UI.Image flashImage;
        [SerializeField, Min(0.1f)] private float duration = 0.75f;

        private Coroutine activeEffect;

        public int PlayCount { get; private set; }
        public bool IsPlaying => activeEffect != null;

        private void Awake()
        {
            if (flashImage != null)
            {
                flashImage.gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (spellOrchestrator != null)
            {
                spellOrchestrator.AttemptResolved += HandleAttemptResolved;
            }
        }

        private void OnDisable()
        {
            if (spellOrchestrator != null)
            {
                spellOrchestrator.AttemptResolved -= HandleAttemptResolved;
            }
        }

        private void HandleAttemptResolved(SpellDefinition spell, bool success)
        {
            if (!success || flashImage == null)
            {
                return;
            }

            if (activeEffect != null)
            {
                StopCoroutine(activeEffect);
            }

            activeEffect = StartCoroutine(PlayFlash(spell));
        }

        private IEnumerator PlayFlash(SpellDefinition spell)
        {
            PlayCount++;
            RectTransform flashTransform = flashImage.rectTransform;
            Color spellColor = spell.EffectColor;
            float elapsed = 0f;

            flashImage.gameObject.SetActive(true);
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                float eased = Mathf.SmoothStep(0f, 1f, progress);

                flashTransform.localScale = Vector3.one * Mathf.Lerp(0.25f, 2.2f, eased);
                flashTransform.localEulerAngles = new Vector3(0f, 0f, progress * 120f);
                spellColor.a = Mathf.Lerp(0.9f, 0f, progress);
                flashImage.color = spellColor;
                yield return null;
            }

            flashImage.gameObject.SetActive(false);
            activeEffect = null;
        }
    }
}
