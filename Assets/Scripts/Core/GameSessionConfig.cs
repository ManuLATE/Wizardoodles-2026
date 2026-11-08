namespace Wizardoodles.Core
{
    /// <summary>
    /// Carries a one-shot mode choice between the menu scenes and InteractionPrototype.
    /// The choice is consumed on arrival so direct scene play keeps the development selector.
    /// </summary>
    public static class GameSessionConfig
    {
        public static bool HasPendingMode { get; private set; }
        public static InteractionMode PendingMode { get; private set; }

        public static void SetMode(InteractionMode mode)
        {
            PendingMode = mode;
            HasPendingMode = true;
        }

        public static bool TryConsumeMode(out InteractionMode mode)
        {
            mode = PendingMode;
            if (!HasPendingMode)
            {
                return false;
            }

            Clear();
            return true;
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(
            UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlaySessionStart()
        {
            Clear();
        }

        public static void Clear()
        {
            HasPendingMode = false;
            PendingMode = default;
        }
    }
}
