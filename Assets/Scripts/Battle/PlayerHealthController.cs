using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Wizardoodles.Core;
using Wizardoodles.Modes;

namespace Wizardoodles.Battle
{
    public sealed class PlayerHealthController : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maximumLives = 3;
        [SerializeField] private UnityEngine.UI.Image[] lifeFlasks;

        [Header("Defeat")]
        [SerializeField] private GameObject defeatPanel;
        [SerializeField] private UnityEngine.UI.Button restartButton;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;

        [Header("Active mode")]
        [SerializeField] private InteractionModeSelector modeSelector;
        [SerializeField] private GameObject keyboardModeRoot;
        [SerializeField] private GameObject penModeRoot;

        public int CurrentLives { get; private set; }
        public int DamageEventCount { get; private set; }
        public bool IsDefeated { get; private set; }

        public event Action PlayerDefeated;

        private void Awake()
        {
            ResetHealth();
        }

        private void OnEnable()
        {
            restartButton?.onClick.AddListener(RestartBattle);
            mainMenuButton?.onClick.AddListener(ReturnToMainMenu);
        }

        private void OnDisable()
        {
            restartButton?.onClick.RemoveListener(RestartBattle);
            mainMenuButton?.onClick.RemoveListener(ReturnToMainMenu);
        }

        public void ResetHealth()
        {
            CurrentLives = maximumLives;
            DamageEventCount = 0;
            IsDefeated = false;
            UpdateFlasks();

            if (defeatPanel != null)
            {
                defeatPanel.SetActive(false);
            }
        }

        public void RestartBattle()
        {
            if (modeSelector != null && modeSelector.HasSelection)
            {
                GameSessionConfig.SetMode(modeSelector.SelectedMode);
            }
            else
            {
                GameSessionConfig.Clear();
            }

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void ReturnToMainMenu()
        {
            GameSessionConfig.Clear();
            SceneManager.LoadScene("MainMenu");
        }

        public bool LoseLifeFromTimeout()
        {
            if (IsDefeated || CurrentLives <= 0)
            {
                return false;
            }

            CurrentLives--;
            DamageEventCount++;
            UpdateFlasks();

            if (CurrentLives == 0)
            {
                EnterDefeatState();
            }

            return true;
        }

        private void UpdateFlasks()
        {
            if (lifeFlasks == null)
            {
                return;
            }

            for (int index = 0; index < lifeFlasks.Length; index++)
            {
                if (lifeFlasks[index] != null)
                {
                    lifeFlasks[index].gameObject.SetActive(index < CurrentLives);
                }
            }
        }

        private void EnterDefeatState()
        {
            IsDefeated = true;
            keyboardModeRoot?.SetActive(false);
            penModeRoot?.SetActive(false);

            if (defeatPanel != null)
            {
                defeatPanel.SetActive(true);
            }

            PlayerDefeated?.Invoke();
        }
    }
}
