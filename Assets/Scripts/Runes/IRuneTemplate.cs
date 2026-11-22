using System.Collections.Generic;
using UnityEngine;

namespace Wizardoodles.Runes
{
    public interface IRuneTemplate
    {
        string RuneId { get; }
        int RuneStrokeCount { get; }
        IReadOnlyList<Vector2> GetRuneStroke(int index);
    }
}
