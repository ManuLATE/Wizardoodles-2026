using System;
using UnityEngine;

namespace Wizardoodles.Battle
{
    public sealed class TurnTimerController : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float turnDuration = 10f;
        [SerializeField] private PlayerHealthController playerHealthController;
        [SerializeField] private EnemyHealthController enemyHealthController;

        [Header("HUD")]
        [SerializeField] private GameObject timerRoot;
        [SerializeField] private UnityEngine.UI.Image timerImage;
        [SerializeField] private UnityEngine.UI.Text secondsText;
        [SerializeField] private Sprite[] timerFrames = Array.Empty<Sprite>();

        public event Action TurnExpired;

        public float TurnDuration => turnDuration;
        public float RemainingTime { get; private set; }
        public float NormalizedRemaining => turnDuration > 0f
            ? Mathf.Clamp01(RemainingTime / turnDuration)
            : 0f;
        public bool IsRunning { get; private set; }
        public bool IsEvaluationPaused { get; private set; }
        public int ExpirationCount { get; private set; }
        public int DisplayedFrameIndex { get; private set; }

        private void Awake()
        {
            RemainingTime = turnDuration;
            SetTimerVisible(false);
            UpdateVisual();
        }

        private void OnEnable()
        {
            if (enemyHealthController != null)
            {
                enemyHealthController.EnemyDefeated += StopTimer;
            }

            if (playerHealthController != null)
            {
                playerHealthController.PlayerDefeated += StopTimer;
            }
        }

        private void OnDisable()
        {
            if (enemyHealthController != null)
            {
                enemyHealthController.EnemyDefeated -= StopTimer;
            }

            if (playerHealthController != null)
            {
                playerHealthController.PlayerDefeated -= StopTimer;
            }
        }

        private void Update()
        {
            if (!IsRunning || IsEvaluationPaused)
            {
                return;
            }

            RemainingTime = Mathf.Max(0f, RemainingTime - Time.unscaledDeltaTime);
            UpdateVisual();
            if (RemainingTime <= 0f)
            {
                ExpireTurn();
            }
        }

        public void StartTurn()
        {
            if (playerHealthController == null || playerHealthController.IsDefeated ||
                enemyHealthController == null || enemyHealthController.IsDefeated)
            {
                StopTimer();
                return;
            }

            RemainingTime = turnDuration;
            IsEvaluationPaused = false;
            IsRunning = true;
            SetTimerVisible(true);
            UpdateVisual();
        }

        public bool TryPauseForEvaluation()
        {
            if (!IsRunning || IsEvaluationPaused)
            {
                return false;
            }

            IsEvaluationPaused = true;
            return true;
        }

        public void ResumeAfterEvaluation()
        {
            if (!IsRunning || playerHealthController == null ||
                playerHealthController.IsDefeated || enemyHealthController == null ||
                enemyHealthController.IsDefeated)
            {
                return;
            }

            IsEvaluationPaused = false;
        }

        public void StopTimer()
        {
            IsRunning = false;
            IsEvaluationPaused = false;
            SetTimerVisible(false);
        }

        private void ExpireTurn()
        {
            IsRunning = false;
            IsEvaluationPaused = false;
            RemainingTime = 0f;
            ExpirationCount++;
            UpdateVisual();

            playerHealthController?.LoseLifeFromTimeout();
            TurnExpired?.Invoke();

            if (playerHealthController != null && !playerHealthController.IsDefeated &&
                enemyHealthController != null && !enemyHealthController.IsDefeated)
            {
                StartTurn();
            }
            else
            {
                StopTimer();
            }
        }

        private void UpdateVisual()
        {
            if (timerFrames != null && timerFrames.Length > 0 && timerImage != null)
            {
                float progress = 1f - NormalizedRemaining;
                DisplayedFrameIndex = Mathf.Clamp(
                    Mathf.RoundToInt(progress * (timerFrames.Length - 1)),
                    0,
                    timerFrames.Length - 1);
                timerImage.sprite = timerFrames[DisplayedFrameIndex];
                timerImage.enabled = timerImage.sprite != null;
                timerImage.preserveAspect = true;
            }

            if (secondsText != null)
            {
                secondsText.text = Mathf.CeilToInt(RemainingTime).ToString();
            }
        }

        private void SetTimerVisible(bool visible)
        {
            if (timerRoot != null)
            {
                timerRoot.SetActive(visible);
            }
        }
    }
}
