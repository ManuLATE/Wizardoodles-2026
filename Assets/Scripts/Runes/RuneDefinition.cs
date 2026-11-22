using System;
using System.Collections.Generic;
using UnityEngine;
using Wizardoodles.Spells;

namespace Wizardoodles.Runes
{
    [CreateAssetMenu(fileName = "Rune", menuName = "Wizardoodles/Rune Definition")]
    public sealed class RuneDefinition : ScriptableObject, IRuneTemplate
    {
        [SerializeField] private string runeId;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite referenceSprite;
        [SerializeField] private SpellDefinition effectSpell;
        [SerializeField, Range(0f, 1f)] private float acceptanceThreshold = 0.78f;
        [SerializeField] private bool requiresManualCalibration;
        [SerializeField, TextArea] private string templateNotes;
        [SerializeField] private RuneStrokeTemplate[] referenceStrokes =
            Array.Empty<RuneStrokeTemplate>();

        public string RuneId => runeId;
        public string DisplayName => displayName;
        public Sprite ReferenceSprite => referenceSprite;
        public SpellDefinition EffectSpell => effectSpell;
        public float AcceptanceThreshold => acceptanceThreshold;
        public bool RequiresManualCalibration => requiresManualCalibration;
        public string TemplateNotes => templateNotes;
        public int RuneStrokeCount => referenceStrokes?.Length ?? 0;

        public IReadOnlyList<Vector2> GetRuneStroke(int index)
        {
            if (referenceStrokes == null || index < 0 ||
                index >= referenceStrokes.Length || referenceStrokes[index] == null)
            {
                return Array.Empty<Vector2>();
            }

            return referenceStrokes[index].Points;
        }
    }
}
