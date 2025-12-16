using System;
using Unity.Entities;

namespace Game
{
    public struct ItemID : IComponentData, IEquatable<ItemID>
    {
        public int Value;
        public bool Equals(ItemID other) => Value == other.Value;
    }
}