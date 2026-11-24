using UnityEngine;
using Wizardoodles.Battle;

namespace Wizardoodles.UI
{
    public sealed class EnemyHealthBarView : MonoBehaviour
    {
        [SerializeField] private EnemyHealthController enemyHealthController;
        [SerializeField] private BattleSceneController battleSceneController;
        [SerializeField] private Camera sceneCamera;
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private RectTransform barRect;
        [SerializeField] private UnityEngine.UI.Image barImage;
        [SerializeField] private Sprite[] healthSprites = new Sprite[4];
        [SerializeField, Min(0f)] private float worldVerticalGap = 0.35f;

        public int DisplayedHealth { get; private set; } = -1;
        public Sprite DisplayedSprite => barImage != null ? barImage.sprite : null;
        public Vector2 LastAnchoredPosition { get; private set; }

        private void OnEnable()
        {
            if (enemyHealthController != null)
            {
                enemyHealthController.HealthChanged += HandleHealthChanged;
            }
        }

        private void Start()
        {
            Refresh();
            UpdatePosition();
        }

        private void LateUpdate()
        {
            UpdatePosition();
        }

        private void OnDisable()
        {
            if (enemyHealthController != null)
            {
                enemyHealthController.HealthChanged -= HandleHealthChanged;
            }
        }

        public void Refresh()
        {
            if (enemyHealthController != null)
            {
                SetHealth(enemyHealthController.CurrentHealth);
            }
        }

        private void HandleHealthChanged(int currentHealth, int maximumHealth)
        {
            SetHealth(currentHealth);
        }

        private void SetHealth(int health)
        {
            if (barImage == null || healthSprites == null || healthSprites.Length == 0)
            {
                return;
            }

            int index = Mathf.Clamp(health, 0, healthSprites.Length - 1);
            DisplayedHealth = index;
            barImage.sprite = healthSprites[index];
            barImage.enabled = barImage.sprite != null;
        }

        private void UpdatePosition()
        {
            if (battleSceneController == null || sceneCamera == null ||
                canvasRect == null || barRect == null ||
                battleSceneController.EnemyRenderer == null ||
                battleSceneController.EnemyRenderer.sprite == null)
            {
                return;
            }

            Bounds enemyBounds = battleSceneController.EnemyRenderer.bounds;
            Vector3 worldPosition = new Vector3(
                enemyBounds.center.x,
                enemyBounds.max.y + worldVerticalGap,
                enemyBounds.center.z);
            Vector2 screenPosition = sceneCamera.WorldToScreenPoint(worldPosition);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    screenPosition,
                    null,
                    out Vector2 localPosition))
            {
                barRect.anchoredPosition = localPosition;
                LastAnchoredPosition = localPosition;
            }
        }
    }
}
