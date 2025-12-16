using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Jobs;
using Unity.Physics.Systems;

namespace Game
{
    [BurstCompile]
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    [UpdateAfter(typeof(PhysicsSystemGroup))]
    public partial struct CollectTriggerSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<SimulationSingleton>();
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
            var ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);
            var simulation = SystemAPI.GetSingleton<SimulationSingleton>();

            var collectorLookup = SystemAPI.GetComponentLookup<CollectorTag>(true);
            var collectibleLookup = SystemAPI.GetComponentLookup<Collectible>(true);

            var job = new TriggerCollectJob
            {
                Ecb = ecb,
                CollectorLookup = collectorLookup,
                CollectibleLookup = collectibleLookup
            };

            state.Dependency = job.Schedule(simulation, state.Dependency);
        }

        [BurstCompile]
        struct TriggerCollectJob : ITriggerEventsJob
        {
            public EntityCommandBuffer Ecb;
            [ReadOnly] public ComponentLookup<CollectorTag> CollectorLookup;
            [ReadOnly] public ComponentLookup<Collectible> CollectibleLookup;

            public void Execute(TriggerEvent triggerEvent)
            {
                Entity entityA = triggerEvent.EntityA;
                Entity entityB = triggerEvent.EntityB;

                bool isACollector = CollectorLookup.HasComponent(entityA);
                bool isBCollector = CollectorLookup.HasComponent(entityB);

                if (isACollector && CollectibleLookup.HasComponent(entityB))
                {
                    CreateRequest(entityA, entityB);
                }
                else if (isBCollector && CollectibleLookup.HasComponent(entityA))
                {
                    CreateRequest(entityB, entityA);
                }
            }

            private void CreateRequest(Entity collector, Entity target)
            {
                var requestEntity = Ecb.CreateEntity();
                Ecb.AddComponent(requestEntity, new CollectRequest
                {
                    CollectorEntity = collector,
                    TargetEntity = target
                });
            }
        }
    }
}