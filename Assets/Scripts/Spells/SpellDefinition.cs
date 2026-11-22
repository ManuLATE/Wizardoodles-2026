using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Wizardoodles.Runes;

namespace Wizardoodles.Spells
{
    [Serializable]
    public sealed class RuneStrokeTemplate
    {
        [SerializeField] private Vector2[] points = Array.Empty<Vector2>();

        public IReadOnlyList<Vector2> Points => points;
    }

    [CreateAssetMenu(fileName = "Spell", menuName = "Wizardoodles/Spell Definition")]
    public sealed class SpellDefinition : ScriptableObject, IRuneTemplate
    {
        [SerializeField] private string spellId;
        [SerializeField] private string displayName;
        [SerializeField] private Key keyboardKey = Key.A;
        [SerializeField] private Color effectColor = Color.magenta;
        [SerializeField] private Vector2[] runeReferencePoints = Array.Empty<Vector2>();
        [SerializeField] private RuneStrokeTemplate[] runeReferenceStrokes =
            Array.Empty<RuneStrokeTemplate>();

        public string SpellId => spellId;
        public string RuneId => spellId;
        public string DisplayName => displayName;
        public Key KeyboardKey => keyboardKey;
        public Color EffectColor => effectColor;
        public IReadOnlyList<Vector2> RuneReferencePoints => GetRuneStroke(0);
        public int RuneStrokeCount => runeReferenceStrokes != null && runeReferenceStrokes.Length > 0
            ? runeReferenceStrokes.Length
            : runeReferencePoints != null && runeReferencePoints.Length > 0 ? 1 : 0;

        public IReadOnlyList<Vector2> GetRuneStroke(int index)
        {
            if (runeReferenceStrokes != null && runeReferenceStrokes.Length > 0)
            {
                if (index < 0 || index >= runeReferenceStrokes.Length ||
                    runeReferenceStrokes[index] == null)
                {
                    return Array.Empty<Vector2>();
                }

                return runeReferenceStrokes[index].Points;
            }

            return index == 0 && runeReferencePoints != null
                ? runeReferencePoints
                : Array.Empty<Vector2>();
        }
    }
}
