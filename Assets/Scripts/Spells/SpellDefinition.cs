using UnityEngine;
using UnityEngine.InputSystem;

namespace Wizardoodles.Spells
{
    [CreateAssetMenu(fileName = "Spell", menuName = "Wizardoodles/Spell Definition")]
    public sealed class SpellDefinition : ScriptableObject
    {
        [SerializeField] private string spellId;
        [SerializeField] private string displayName;
        [SerializeField] private Key keyboardKey = Key.A;
        [SerializeField] private Color effectColor = Color.magenta;

        public string SpellId => spellId;
        public string DisplayName => displayName;
        public Key KeyboardKey => keyboardKey;
        public Color EffectColor => effectColor;
    }
}
