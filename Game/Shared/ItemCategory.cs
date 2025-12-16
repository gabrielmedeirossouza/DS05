using System;

namespace Game
{
    [Flags]
    public enum ItemCategory : uint
    {
        None = 0,
        Resource = 1 << 0,
        Consumable = 1 << 1,
        Equipment = 1 << 2,
    }
}