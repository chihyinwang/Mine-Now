using UnityEngine;

namespace MineNow.Prototype
{
    public enum PrototypeFocusCardSide
    {
        Auto = 0,
        North,
        South,
        East,
        West
    }

    /// <summary>
    /// Target-owned information needed by the focus action card. Directions
    /// are screen-relative and are sampled once when a selection begins.
    /// </summary>
    public interface IPrototypeFocusCardTarget
    {
        Transform FocusTransform { get; }
        PrototypeFocusCardSide PreferredFocusCardSide { get; }

        bool TryGetFocusVisualBounds(out Bounds bounds);
    }
}
