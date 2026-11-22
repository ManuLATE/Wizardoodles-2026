using System;
using UnityEngine;
using Wizardoodles.Spells;

namespace Wizardoodles.Battle
{
    public sealed class EnemyHealthController : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maximumHealth = 3;
        [SerializeField] private SpellOrchestrator spellOrchestrator;
        [SerializeField] private BattleSceneController battleSceneController;

        public event Action<int, int> HealthChanged;
        public event Action EnemyDefeated;
        public event Action CombatReset;

        public int MaximumHealth => maximumHealth;
        public int CurrentHealth { get; private set; }
        public int SuccessfulHitCount { get; private set; }
        public bool IsDefeated { get; private set; }

        private void Awake()
        {
            ResetCombat();
        }

        private void OnEnable()
        {
            if (spellOrchestrator != null)
            {
                spellOrchestrator.AttemptResolved += HandleAttemptResolved;
            }

            if (battleSceneController != null)
            {
                battleSceneController.EnemyChanged += HandleEnemyChanged;
            }
        }

        private void OnDisable()
        {
            if (spellOrchestrator != null)
            {
                spellOrchestrator.AttemptResolved -= HandleAttemptResolved;
            }

            if (battleSceneController != null)
            {
                battleSceneController.EnemyChanged -= HandleEnemyChanged;
            }
        }

        public void ResetCombat()
        {
            CurrentHealth = maximumHealth;
            SuccessfulHitCount = 0;
            IsDefeated = false;
            spellOrchestrator?.SetResolutionLocked(false);
            HealthChanged?.Invoke(CurrentHealth, maximumHealth);
            CombatReset?.Invoke();
        }

        private void HandleEnemyChanged(Sprite enemySprite, int enemyIndex)
        {
            ResetCombat();
        }

        private void HandleAttemptResolved(SpellDefinition spell, bool success)
        {
            if (!success || IsDefeated || CurrentHealth <= 0)
            {
                return;
            }

            CurrentHealth--;
            SuccessfulHitCount++;
            HealthChanged?.Invoke(CurrentHealth, maximumHealth);

            if (CurrentHealth > 0)
            {
                return;
            }

            IsDefeated = true;
            spellOrchestrator?.SetResolutionLocked(true);
            EnemyDefeated?.Invoke();
        }
    }
}
