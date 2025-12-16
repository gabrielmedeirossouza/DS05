using Unity.Entities;

namespace Game
{
    public struct Collectible : IComponentData
    {
        public ItemID Id;
        public int Amount;
        public int MaxStack;
        public uint CategoryMask;
    }
}