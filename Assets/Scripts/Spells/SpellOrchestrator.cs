using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wizardoodles.Spells
{
    /// <summary>
    /// Owns the active spell and resolves attempts independently of the interaction modality.
    /// A future PenModeController can submit its result through ResolveAttempt.
    /// </summary>
    public sealed class SpellOrchestrator : MonoBehaviour
    {
        [SerializeField] private List<SpellDefinition> spells = new List<SpellDefinition>();

        public event Action<SpellDefinition> SpellChanged;
        public event Action<SpellDefinition, bool> AttemptResolved;

        public int CurrentIndex { get; private set; }
        public int AttemptCount { get; private set; }
        public bool CurrentSpellCompleted { get; private set; }
        public SpellDefinition CurrentSpell =>
            spells.Count > 0 && CurrentIndex >= 0 && CurrentIndex < spells.Count
                ? spells[CurrentIndex]
                : null;

        public void Initialize()
        {
            CurrentIndex = 0;
            AttemptCount = 0;
            CurrentSpellCompleted = false;

            if (CurrentSpell == null)
            {
                Debug.LogError("SpellOrchestrator requires at least one SpellDefinition.", this);
                return;
            }

            SpellChanged?.Invoke(CurrentSpell);
        }

        public void ResolveAttempt(bool success)
        {
            SpellDefinition spell = CurrentSpell;
            if (spell == null || CurrentSpellCompleted)
            {
                return;
            }

            AttemptCount++;
            CurrentSpellCompleted = success;
            AttemptResolved?.Invoke(spell, success);
        }

        public bool TryAdvance()
        {
            if (!CurrentSpellCompleted || spells.Count == 0)
            {
                return false;
            }

            CurrentIndex = (CurrentIndex + 1) % spells.Count;
            AttemptCount = 0;
            CurrentSpellCompleted = false;
            SpellChanged?.Invoke(CurrentSpell);
            return true;
        }
    }
}
