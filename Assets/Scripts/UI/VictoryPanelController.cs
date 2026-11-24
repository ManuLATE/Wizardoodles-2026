using System.Collections;
using UnityEngine;
using Wizardoodles.Battle;

namespace Wizardoodles.UI
{
    public sealed class VictoryPanelController : MonoBehaviour
    {
        [SerializeField] private EnemyHealthController enemyHealthController;
        [SerializeField] private PlayerHealthController playerHealthController;
        [SerializeField] private TurnTimerController turnTimerController;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private UnityEngine.UI.Button replayButton;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;
        [SerializeField] private GameObject keyboardModeRoot;
        [SerializeField] private GameObject penModeRoot;
        [SerializeField] private GameObject keyboardContentRoot;
        [SerializeField] private GameObject penContentRoot;
        [SerializeField, Min(0f)] private float revealDelay = 1.45f;

        private Coroutine revealRoutine;

        public bool IsVisible => panelRoot != null && panelRoot.activeSelf;
        public int ShowCount { get; private set; }

        private void Awake()
        {
            panelRoot?.SetActive(false);
        }

        private void OnEnable()
        {
            if (enemyHealthController != null)
            {
                enemyHealthController.EnemyDefeated += HandleEnemyDefeated;
            }

            replayButton?.onClick.AddListener(Replay);
            mainMenuButton?.onClick.AddListener(ReturnToMainMenu);
        }

        private void OnDisable()
        {
            if (enemyHealthController != null)
            {
                enemyHealthController.EnemyDefeated -= HandleEnemyDefeated;
            }

            replayButton?.onClick.RemoveListener(Replay);
            mainMenuButton?.onClick.RemoveListener(ReturnToMainMenu);
        }

        public void Replay()
        {
            if (revealRoutine != null)
            {
                StopCoroutine(revealRoutine);
                revealRoutine = null;
            }

            panelRoot?.SetActive(false);
            playerHealthController?.RestartBattle();
        }

        public void ReturnToMainMenu()
        {
            playerHealthController?.ReturnToMainMenu();
        }

        private void HandleEnemyDefeated()
        {
            turnTimerController?.StopTimer();
            keyboardModeRoot?.SetActive(false);
            penModeRoot?.SetActive(false);
            keyboardContentRoot?.SetActive(false);
            penContentRoot?.SetActive(false);

            if (revealRoutine != null)
            {
                StopCoroutine(revealRoutine);
            }

            revealRoutine = StartCoroutine(RevealAfterDelay());
        }

        private IEnumerator RevealAfterDelay()
        {
            yield return new WaitForSecondsRealtime(revealDelay);
            if (panelRoot != null)
            {
                panelRoot.transform.SetAsLastSibling();
                panelRoot.SetActive(true);
            }

            ShowCount++;
            replayButton?.Select();
            revealRoutine = null;
        }
    }
}
