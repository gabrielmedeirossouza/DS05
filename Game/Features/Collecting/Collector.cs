using Unity.Entities;

namespace Game
{
    public struct Collector : IComponentData
    {
        public uint AuthorizationMask;
    }
}