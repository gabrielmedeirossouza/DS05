using Unity.Entities;

namespace Game
{
    public struct CollectRequest : IComponentData
    {
        public Entity CollectorEntity;
        public Entity TargetEntity;
    }
}