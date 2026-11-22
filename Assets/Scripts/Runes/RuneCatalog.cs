using System.Collections.Generic;
using UnityEngine;

namespace Wizardoodles.Runes
{
    [CreateAssetMenu(fileName = "RuneCatalog", menuName = "Wizardoodles/Rune Catalog")]
    public sealed class RuneCatalog : ScriptableObject
    {
        [SerializeField] private List<RuneDefinition> runes = new List<RuneDefinition>();

        public IReadOnlyList<RuneDefinition> Runes => runes;
        public int Count => runes?.Count ?? 0;

        public RuneDefinition GetRune(int index)
        {
            return runes != null && index >= 0 && index < runes.Count
                ? runes[index]
                : null;
        }
    }
}
