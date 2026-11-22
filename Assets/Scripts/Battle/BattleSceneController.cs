using System;
using UnityEngine;
using Wizardoodles.Core;

namespace Wizardoodles.Battle
{
    public sealed class BattleSceneController : MonoBehaviour
    {
        [Header("Scene presentation")]
        [SerializeField] private Camera sceneCamera;
        [SerializeField] private SpriteRenderer backgroundRenderer;
        [SerializeField] private SpriteRenderer enemyRenderer;

        [Header("Available art")]
        [SerializeField] private Sprite[] backgrounds;
        [SerializeField] private Sprite[] enemies;

        [Header("Enemy placement")]
        [SerializeField, Min(0.1f)] private float keyboardEnemyWorldHeight = 5.5f;
        [SerializeField] private Vector2 keyboardEnemyWorldPosition = new Vector2(1.8f, -0.1f);
        [SerializeField, Min(0.1f)] private float penEnemyWorldHeight = 4.9f;
        [SerializeField] private Vector2 penEnemyWorldPosition = new Vector2(3.7f, -0.25f);

        private float activeEnemyWorldHeight;
        private Vector2 activeEnemyWorldPosition;
        private bool hasModePlacement;

        public event Action<Sprite, int> EnemyChanged;

        public int SelectedBackgroundIndex { get; private set; } = -1;
        public int SelectedEnemyIndex { get; private set; } = -1;
        public Sprite SelectedBackground => backgroundRenderer != null
            ? backgroundRenderer.sprite
            : null;
        public Sprite SelectedEnemy => enemyRenderer != null ? enemyRenderer.sprite : null;
        public SpriteRenderer EnemyRenderer => enemyRenderer;

        private void Awake()
        {
            if (!hasModePlacement)
            {
                ApplyEnemyPlacement(InteractionMode.Keyboard);
            }

            StartNewBattle();
        }

        public void SetMode(InteractionMode mode)
        {
            ApplyEnemyPlacement(mode);
            FitEnemy();
        }

        public void StartNewBattle()
        {
            if (backgrounds == null || backgrounds.Length == 0 ||
                enemies == null || enemies.Length == 0)
            {
                Debug.LogError(
                    "BattleSceneController requires at least one background and one enemy.",
                    this);
                return;
            }

            int backgroundIndex = UnityEngine.Random.Range(0, backgrounds.Length);
            int enemyIndex = UnityEngine.Random.Range(0, enemies.Length);
            SelectCombination(backgroundIndex, enemyIndex);
        }

        public void SelectCombination(int backgroundIndex, int enemyIndex)
        {
            if (!IsValidIndex(backgrounds, backgroundIndex) ||
                !IsValidIndex(enemies, enemyIndex))
            {
                Debug.LogError("Invalid battle art combination.", this);
                return;
            }

            SelectedBackgroundIndex = backgroundIndex;
            SelectedEnemyIndex = enemyIndex;

            backgroundRenderer.sprite = backgrounds[backgroundIndex];
            enemyRenderer.sprite = enemies[enemyIndex];
            FitBackgroundToCamera();
            FitEnemy();
            EnemyChanged?.Invoke(enemyRenderer.sprite, enemyIndex);
        }

        public void RefreshEnemyFit()
        {
            FitEnemy();
        }

        private void FitBackgroundToCamera()
        {
            if (sceneCamera == null || backgroundRenderer == null ||
                backgroundRenderer.sprite == null)
            {
                return;
            }

            float cameraHeight = sceneCamera.orthographicSize * 2f;
            float cameraWidth = cameraHeight * sceneCamera.aspect;
            Vector2 spriteSize = backgroundRenderer.sprite.bounds.size;
            float uniformScale = Mathf.Max(
                cameraWidth / Mathf.Max(spriteSize.x, 0.001f),
                cameraHeight / Mathf.Max(spriteSize.y, 0.001f));

            backgroundRenderer.transform.localScale =
                new Vector3(uniformScale, uniformScale, 1f);
            Vector3 cameraPosition = sceneCamera.transform.position;
            backgroundRenderer.transform.position =
                new Vector3(cameraPosition.x, cameraPosition.y, 0f);
        }

        private void FitEnemy()
        {
            if (enemyRenderer == null || enemyRenderer.sprite == null)
            {
                return;
            }

            float spriteHeight = Mathf.Max(enemyRenderer.sprite.bounds.size.y, 0.001f);
            float uniformScale = activeEnemyWorldHeight / spriteHeight;
            enemyRenderer.transform.localScale =
                new Vector3(uniformScale, uniformScale, 1f);

            // Keep the visual centre anchored even when an animation uses a
            // bottom-centre pivot. This lets clips with different canvas sizes
            // share the same on-screen placement without a visible jump.
            Vector3 scaledBoundsCenter =
                enemyRenderer.sprite.bounds.center * uniformScale;
            enemyRenderer.transform.position =
                new Vector3(
                    activeEnemyWorldPosition.x - scaledBoundsCenter.x,
                    activeEnemyWorldPosition.y - scaledBoundsCenter.y,
                    0f);
        }

        private void ApplyEnemyPlacement(InteractionMode mode)
        {
            bool penMode = mode == InteractionMode.Pen;
            activeEnemyWorldHeight = penMode
                ? penEnemyWorldHeight
                : keyboardEnemyWorldHeight;
            activeEnemyWorldPosition = penMode
                ? penEnemyWorldPosition
                : keyboardEnemyWorldPosition;
            hasModePlacement = true;
        }

        private static bool IsValidIndex(Sprite[] sprites, int index)
        {
            return sprites != null && index >= 0 && index < sprites.Length &&
                   sprites[index] != null;
        }
    }
}
