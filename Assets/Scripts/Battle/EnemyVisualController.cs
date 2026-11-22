using System;
using UnityEngine;

namespace Wizardoodles.Battle
{
    [Serializable]
    public sealed class EnemyAnimationProfile
    {
        [SerializeField] private Sprite enemySprite;
        [SerializeField] private RuntimeAnimatorController animatorController;
        [SerializeField] private string defeatTrigger = "Defeat";

        public Sprite EnemySprite => enemySprite;
        public RuntimeAnimatorController AnimatorController => animatorController;
        public string DefeatTrigger => defeatTrigger;
    }

    public sealed class EnemyVisualController : MonoBehaviour
    {
        [SerializeField] private BattleSceneController battleSceneController;
        [SerializeField] private EnemyHealthController enemyHealthController;
        [SerializeField] private SpriteRenderer enemyRenderer;
        [SerializeField] private Animator enemyAnimator;
        [SerializeField] private EnemyAnimationProfile[] animationProfiles =
            Array.Empty<EnemyAnimationProfile>();

        private EnemyAnimationProfile activeProfile;

        public bool HasActiveAnimation => activeProfile != null &&
                                          enemyAnimator != null &&
                                          enemyAnimator.enabled;
        public bool DefeatTriggered { get; private set; }
        public int DefeatTriggerCount { get; private set; }
        public string ActiveEnemyName => enemyRenderer != null && enemyRenderer.sprite != null
            ? enemyRenderer.sprite.name
            : string.Empty;

        private void OnEnable()
        {
            if (battleSceneController != null)
            {
                battleSceneController.EnemyChanged += HandleEnemyChanged;
            }

            if (enemyHealthController != null)
            {
                enemyHealthController.EnemyDefeated += HandleEnemyDefeated;
                enemyHealthController.CombatReset += HandleCombatReset;
            }
        }

        private void Start()
        {
            if (battleSceneController != null && battleSceneController.SelectedEnemy != null)
            {
                ApplyEnemy(battleSceneController.SelectedEnemy);
            }
        }

        private void OnDisable()
        {
            if (battleSceneController != null)
            {
                battleSceneController.EnemyChanged -= HandleEnemyChanged;
            }

            if (enemyHealthController != null)
            {
                enemyHealthController.EnemyDefeated -= HandleEnemyDefeated;
                enemyHealthController.CombatReset -= HandleCombatReset;
            }
        }

        private void HandleEnemyChanged(Sprite enemySprite, int enemyIndex)
        {
            ApplyEnemy(enemySprite);
        }

        private void HandleCombatReset()
        {
            DefeatTriggered = false;
            DefeatTriggerCount = 0;
        }

        private void ApplyEnemy(Sprite selectedSprite)
        {
            DefeatTriggered = false;
            DefeatTriggerCount = 0;
            activeProfile = FindProfile(selectedSprite);

            if (activeProfile == null || activeProfile.AnimatorController == null)
            {
                if (enemyAnimator != null)
                {
                    enemyAnimator.enabled = false;
                    enemyAnimator.runtimeAnimatorController = null;
                }

                if (enemyRenderer != null)
                {
                    enemyRenderer.sprite = selectedSprite;
                }

                battleSceneController?.RefreshEnemyFit();
                return;
            }

            enemyAnimator.enabled = false;
            enemyAnimator.runtimeAnimatorController = activeProfile.AnimatorController;
            enemyAnimator.enabled = true;
            enemyAnimator.Rebind();
            enemyAnimator.Update(0f);
            battleSceneController?.RefreshEnemyFit();
        }

        private void HandleEnemyDefeated()
        {
            if (activeProfile == null || enemyAnimator == null ||
                !enemyAnimator.enabled || DefeatTriggered)
            {
                return;
            }

            DefeatTriggered = true;
            DefeatTriggerCount++;
            enemyAnimator.ResetTrigger(activeProfile.DefeatTrigger);
            enemyAnimator.SetTrigger(activeProfile.DefeatTrigger);
        }

        private EnemyAnimationProfile FindProfile(Sprite selectedSprite)
        {
            if (selectedSprite == null || animationProfiles == null)
            {
                return null;
            }

            for (int index = 0; index < animationProfiles.Length; index++)
            {
                EnemyAnimationProfile profile = animationProfiles[index];
                if (profile != null && profile.EnemySprite == selectedSprite)
                {
                    return profile;
                }
            }

            return null;
        }
    }
}
