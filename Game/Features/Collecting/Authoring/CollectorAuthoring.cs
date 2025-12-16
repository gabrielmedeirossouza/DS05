using Unity.Entities;
using UnityEngine;

namespace Game
{
    public class CollectorAuthoring : MonoBehaviour
    {
        public ItemCategory AuthorizationMask;
        public int MaxSlots = 8;
        public int DefaultSlotStackLimit = 64;

        class Baker : Baker<CollectorAuthoring>
        {
            public override void Bake(CollectorAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);

                AddComponent(entity, new Collector
                {
                    AuthorizationMask = (uint)authoring.AuthorizationMask
                });

                AddComponent(entity, new StorageCapacity
                {
                    MaxSlots = authoring.MaxSlots,
                    MaxStackPerSlot = authoring.DefaultSlotStackLimit
                });

                AddBuffer<InventorySlot>(entity);

                AddComponent<CollectorTag>(entity);
            }
        }
    }
}