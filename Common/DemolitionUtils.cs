using System.Collections.Generic;
using Colossal.Logging;
using Game.Buildings;
using Game.Common;
using Game.Objects;
using Game.Tools;
using Unity.Entities;

namespace SubBuildingDemolitionFix.Common
{
    public static class DemolitionUtils
    {
        public static readonly ComponentTypeSet AppliedTypes = new ComponentTypeSet(
            ComponentType.ReadWrite<Applied>(),
            ComponentType.ReadWrite<Created>(),
            ComponentType.ReadWrite<Updated>()
        );

        /// <summary>
        /// Recursively gathers all subordinate entities (installed upgrades, sub-objects, attachments)
        /// belonging to the given root entity.
        /// </summary>
        public static void CollectDescendants(
            Entity entity,
            EntityManager entityManager,
            HashSet<Entity> collected)
        {
            if (entity == Entity.Null || !entityManager.Exists(entity))
                return;

            // 1. Installed Upgrades (e.g. extra wings, platforms, service extensions)
            if (entityManager.HasBuffer<InstalledUpgrade>(entity))
            {
                DynamicBuffer<InstalledUpgrade> upgrades = entityManager.GetBuffer<InstalledUpgrade>(entity, true);
                for (int i = 0; i < upgrades.Length; i++)
                {
                    Entity upgrade = upgrades[i].m_Upgrade;
                    if (upgrade != Entity.Null && entityManager.Exists(upgrade) && collected.Add(upgrade))
                    {
                        CollectDescendants(upgrade, entityManager, collected);
                    }
                }
            }

            // 2. Sub Objects (e.g. props, attached sub-buildings, lights)
            if (entityManager.HasBuffer<Game.Objects.SubObject>(entity))
            {
                DynamicBuffer<Game.Objects.SubObject> subObjects = entityManager.GetBuffer<Game.Objects.SubObject>(entity, true);
                for (int i = 0; i < subObjects.Length; i++)
                {
                    Entity subObject = subObjects[i].m_SubObject;
                    if (subObject == Entity.Null || !entityManager.Exists(subObject))
                        continue;

                    // A sub-object buffer can also reference objects owned by a different entity.
                    if (entityManager.HasComponent<Owner>(subObject)
                        && entityManager.GetComponentData<Owner>(subObject).m_Owner != entity)
                        continue;

                    if (collected.Add(subObject))
                    {
                        CollectDescendants(subObject, entityManager, collected);
                    }
                }
            }

            // 3. Attachment
            if (entityManager.HasComponent<Attachment>(entity))
            {
                Entity attached = entityManager.GetComponentData<Attachment>(entity).m_Attached;
                if (attached != Entity.Null && entityManager.Exists(attached) && collected.Add(attached))
                {
                    CollectDescendants(attached, entityManager, collected);
                }
            }
        }

        /// <summary>
        /// Marks all collected entities for deletion using an EntityCommandBuffer.
        /// </summary>
        public static int MarkDeleted(
            IEnumerable<Entity> entities,
            EntityCommandBuffer ecb,
            EntityManager entityManager,
            ILog log = null)
        {
            int count = 0;
            foreach (Entity e in entities)
            {
                if (e != Entity.Null && entityManager.Exists(e) && !entityManager.HasComponent<Deleted>(e))
                {
                    ecb.RemoveComponent(e, in AppliedTypes);
                    ecb.AddComponent<Deleted>(e);
                    count++;
                }
            }

            if (count > 0 && log != null)
            {
                log.Info($"Marked {count} descendant entities as Deleted");
            }

            return count;
        }
    }
}
