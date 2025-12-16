using Unity.Entities;

namespace Game
{
    [InternalBufferCapacity(8)]
    public struct InventorySlot : IBufferElementData
    {
        public ItemID Id;
        public int Amount;
    }
}