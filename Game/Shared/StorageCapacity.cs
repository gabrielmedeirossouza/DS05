using Unity.Entities;

namespace Game
{
    public struct StorageCapacity : IComponentData
    {
        public int MaxSlots;
        public int MaxStackPerSlot;
    }
}