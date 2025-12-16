using Unity.Burst;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;

namespace Game
{
    [BurstCompile]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial struct CollectionSystem : ISystem
    {
        private ComponentLookup<Collector> _collectorLookup;
        private ComponentLookup<Collectible> _collectibleLookup;
        private ComponentLookup<StorageCapacity> _storageCapLookup;
        private BufferLookup<InventorySlot> _inventoryLookup;

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<CollectRequest>();

            _collectorLookup = state.GetComponentLookup<Collector>(true);
            _collectibleLookup = state.GetComponentLookup<Collectible>(false);
            _storageCapLookup = state.GetComponentLookup<StorageCapacity>(true);
            _inventoryLookup = state.GetBufferLookup<InventorySlot>(false);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            _collectorLookup.Update(ref state);
            _collectibleLookup.Update(ref state);
            _storageCapLookup.Update(ref state);
            _inventoryLookup.Update(ref state);

            var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
            var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

            var job = new ProcessCollectionJob
            {
                CollectorLookup = _collectorLookup,
                CollectibleLookup = _collectibleLookup,
                StorageCapLookup = _storageCapLookup,
                InventoryLookup = _inventoryLookup,
                Ecb = ecb
            };

            state.Dependency = job.ScheduleParallel(state.Dependency);
        }

        [BurstCompile]
        public partial struct ProcessCollectionJob : IJobEntity
        {
            [ReadOnly] public ComponentLookup<Collector> CollectorLookup;
            [ReadOnly] public ComponentLookup<StorageCapacity> StorageCapLookup;

            [NativeDisableParallelForRestriction] public ComponentLookup<Collectible> CollectibleLookup;
            [NativeDisableParallelForRestriction] public BufferLookup<InventorySlot> InventoryLookup;

            public EntityCommandBuffer.ParallelWriter Ecb;

            private void Execute(Entity requestEntity, [ChunkIndexInQuery] int sortKey, in CollectRequest request)
            {
                if (!CollectorLookup.HasComponent(request.CollectorEntity) ||
                    !CollectibleLookup.HasComponent(request.TargetEntity) ||
                    !InventoryLookup.HasBuffer(request.CollectorEntity))
                {
                    Ecb.DestroyEntity(sortKey, requestEntity);
                    return;
                }

                var collector = CollectorLookup[request.CollectorEntity];
                var collectible = CollectibleLookup[request.TargetEntity];
                var inventory = InventoryLookup[request.CollectorEntity];
                var storageCap = StorageCapLookup[request.CollectorEntity];

                if ((collector.AuthorizationMask & collectible.CategoryMask) == 0)
                {
                    Ecb.DestroyEntity(sortKey, requestEntity);
                    return;
                }

                int remainingToCollect = collectible.Amount;

                for (int i = 0; i < inventory.Length && remainingToCollect > 0; i++)
                {
                    var slot = inventory[i];
                    if (slot.Id.Equals(collectible.Id))
                    {
                        int spaceInSlot = collectible.MaxStack - slot.Amount;
                        if (spaceInSlot > 0)
                        {
                            int amountToAdd = math.min(spaceInSlot, remainingToCollect);

                            slot.Amount += amountToAdd;
                            inventory[i] = slot;

                            remainingToCollect -= amountToAdd;
                        }
                    }
                }

                if (remainingToCollect > 0 && inventory.Length < storageCap.MaxSlots)
                {
                    inventory.Add(new InventorySlot
                    {
                        Id = collectible.Id,
                        Amount = remainingToCollect
                    });
                    remainingToCollect = 0;
                }

                int amountCollected = collectible.Amount - remainingToCollect;

                if (amountCollected > 0)
                {
                    collectible.Amount = remainingToCollect;
                    CollectibleLookup[request.TargetEntity] = collectible;

                    if (collectible.Amount <= 0)
                    {
                        Ecb.AddComponent<CollectedTag>(sortKey, request.TargetEntity);
                    }
                }

                Ecb.DestroyEntity(sortKey, requestEntity);
            }
        }
    }
}