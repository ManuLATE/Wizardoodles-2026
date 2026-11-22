using System;
using System.Collections.Generic;
using UnityEngine;
using Wizardoodles.Core;
using Wizardoodles.Runes;

namespace Wizardoodles.Spells
{
    /// <summary>
    /// Owns the active spell and resolves attempts independently of the interaction modality.
    /// Keyboard uses the ordered spell list; Pen uses a shuffled rune catalog without replacement.
    /// </summary>
    public sealed class SpellOrchestrator : MonoBehaviour
    {
        [SerializeField] private List<SpellDefinition> spells = new List<SpellDefinition>();
        [SerializeField] private RuneCatalog runeCatalog;

        private readonly List<RuneDefinition> shuffledRunes = new List<RuneDefinition>();
        private InteractionMode activeMode = InteractionMode.Keyboard;

        public event Action<SpellDefinition> SpellChanged;
        public event Action<RuneDefinition> RuneChanged;
        public event Action<SpellDefinition, bool> AttemptResolved;

        public int CurrentIndex { get; private set; }
        public int AttemptCount { get; private set; }
        public bool CurrentSpellCompleted { get; private set; }
        public bool ResolutionLocked { get; private set; }
        public InteractionMode ActiveMode => activeMode;
        public RuneDefinition CurrentRune =>
            activeMode == InteractionMode.Pen && CurrentIndex >= 0 &&
            CurrentIndex < shuffledRunes.Count
                ? shuffledRunes[CurrentIndex]
                : null;
        public SpellDefinition CurrentSpell => activeMode == InteractionMode.Pen
            ? CurrentRune?.EffectSpell
            : spells.Count > 0 && CurrentIndex >= 0 && CurrentIndex < spells.Count
                ? spells[CurrentIndex]
                : null;
        public int RuneCatalogCount => runeCatalog != null ? runeCatalog.Count : 0;
        public int RuneRound { get; private set; }

        public void Initialize()
        {
            Initialize(InteractionMode.Keyboard);
        }

        public void Initialize(InteractionMode mode)
        {
            activeMode = mode;
            CurrentIndex = 0;
            AttemptCount = 0;
            CurrentSpellCompleted = false;
            ResolutionLocked = false;
            RuneRound = 0;

            if (activeMode == InteractionMode.Pen)
            {
                FillRuneBag(null);
            }

            if (CurrentSpell == null)
            {
                Debug.LogError(activeMode == InteractionMode.Pen
                    ? "SpellOrchestrator requires a RuneCatalog with runes linked to spells."
                    : "SpellOrchestrator requires at least one SpellDefinition.", this);
                return;
            }

            NotifyCurrentPrompt();
        }

        public bool ResolveAttempt(bool success)
        {
            SpellDefinition spell = CurrentSpell;
            if (spell == null || CurrentSpellCompleted || ResolutionLocked)
            {
                return false;
            }

            AttemptCount++;
            CurrentSpellCompleted = success;
            AttemptResolved?.Invoke(spell, success);
            return true;
        }

        public bool TryAdvance()
        {
            bool hasSequence = activeMode == InteractionMode.Pen
                ? shuffledRunes.Count > 0
                : spells.Count > 0;
            if (!CurrentSpellCompleted || !hasSequence || ResolutionLocked)
            {
                return false;
            }

            if (activeMode == InteractionMode.Pen)
            {
                RuneDefinition previousRune = CurrentRune;
                CurrentIndex++;
                if (CurrentIndex >= shuffledRunes.Count)
                {
                    FillRuneBag(previousRune);
                    CurrentIndex = 0;
                    RuneRound++;
                }
            }
            else
            {
                CurrentIndex = (CurrentIndex + 1) % spells.Count;
            }

            AttemptCount = 0;
            CurrentSpellCompleted = false;
            NotifyCurrentPrompt();
            return true;
        }

        public void SetResolutionLocked(bool locked)
        {
            ResolutionLocked = locked;
        }

        private void FillRuneBag(RuneDefinition avoidFirst)
        {
            shuffledRunes.Clear();
            if (runeCatalog == null)
            {
                return;
            }

            for (int index = 0; index < runeCatalog.Count; index++)
            {
                RuneDefinition rune = runeCatalog.GetRune(index);
                if (rune != null)
                {
                    shuffledRunes.Add(rune);
                }
            }

            for (int index = shuffledRunes.Count - 1; index > 0; index--)
            {
                int swapIndex = UnityEngine.Random.Range(0, index + 1);
                (shuffledRunes[index], shuffledRunes[swapIndex]) =
                    (shuffledRunes[swapIndex], shuffledRunes[index]);
            }

            if (avoidFirst != null && shuffledRunes.Count > 1 &&
                shuffledRunes[0] == avoidFirst)
            {
                (shuffledRunes[0], shuffledRunes[1]) =
                    (shuffledRunes[1], shuffledRunes[0]);
            }
        }

        private void NotifyCurrentPrompt()
        {
            SpellChanged?.Invoke(CurrentSpell);
            if (activeMode == InteractionMode.Pen)
            {
                RuneChanged?.Invoke(CurrentRune);
            }
        }
    }
}
