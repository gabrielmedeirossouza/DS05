using Unity.Entities;
using UnityEngine;

namespace Game
{
    public class CollectibleAuthoring : MonoBehaviour
    {
        public int ItemID;
        public int Amount = 1;
        public int MaxStack = 10;
        public ItemCategory Category;

        class Baker : Baker<CollectibleAuthoring>
        {
            public override void Bake(CollectibleAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);

                AddComponent(entity, new Collectible
                {
                    Id = new ItemID { Value = authoring.ItemID },
                    Amount = authoring.Amount,
                    MaxStack = authoring.MaxStack,
                    CategoryMask = (uint)authoring.Category
                });
            }
        }
    }
}