using System;
using System.Collections.Generic;
using Colossal.Logging;
using Game;
using Game.Common;
using Game.UI.InGame;
using HarmonyLib;
using SubBuildingDemolitionFix.Common;
using Unity.Entities;

namespace SubBuildingDemolitionFix.Patches
{
    /// <summary>
    /// Harmony patches for Info Panel deletion buttons.
    /// Immediately cascades deletion to all installed upgrades and sub-objects
    /// on the very same frame that the player clicks Delete.
    /// Also re-enables the Delete action button in the Info Panel for static objects and areas.
    /// </summary>
    [HarmonyPatch]
    public static class InfoPanelDeletePatch
    {
        [HarmonyPatch(typeof(ActionsSection), "OnProcess")]
        [HarmonyPostfix]
        public static void ActionsSection_OnProcess_Postfix(ActionsSection __instance)
        {
            try
            {
                Traverse traverse = Traverse.Create(__instance);
                Entity selectedEntity = traverse.Property("selectedEntity").GetValue<Entity>();
                if (selectedEntity != Entity.Null && __instance.EntityManager.Exists(selectedEntity)
                    && !traverse.Property("deletable").GetValue<bool>())
                {
                    // Citizens, vehicles and networks need more cleanup than a Deleted tag, so they keep the game's choice.
                    traverse.Property("deletable").SetValue(
                        __instance.EntityManager.HasComponent<Game.Objects.Static>(selectedEntity)
                        || __instance.EntityManager.HasComponent<Game.Areas.Area>(selectedEntity));
                }
            }
            catch (Exception ex)
            {
                Mod.log.Error(ex, "Error during ActionsSection.OnProcess re-enabling delete");
            }
        }

        [HarmonyPatch(typeof(ActionsSection), "OnDelete")]
        [HarmonyPostfix]
        public static void ActionsSection_OnDelete_Postfix(ActionsSection __instance)
        {
            try
            {
                var infoUISystem = __instance.World.GetOrCreateSystemManaged<SelectedInfoUISystem>();
                Entity selectedEntity = infoUISystem.selectedEntity;

                if (selectedEntity == Entity.Null || !__instance.EntityManager.Exists(selectedEntity))
                    return;

                var collected = new HashSet<Entity>();
                DemolitionUtils.CollectDescendants(selectedEntity, __instance.EntityManager, collected);

                if (collected.Count > 0)
                {
                    var endFrameBarrier = __instance.World.GetOrCreateSystemManaged<EndFrameBarrier>();
                    EntityCommandBuffer ecb = endFrameBarrier.CreateCommandBuffer();
                    DemolitionUtils.MarkDeleted(collected, ecb, __instance.EntityManager, Mod.log);
                }
            }
            catch (Exception ex)
            {
                Mod.log.Error(ex, "Error during ActionsSection.OnDelete recursive demolition");
            }
        }

        [HarmonyPatch(typeof(UpgradesSection), "OnDelete")]
        [HarmonyPostfix]
        public static void UpgradesSection_OnDelete_Postfix(UpgradesSection __instance, Entity entity)
        {
            try
            {
                if (entity == Entity.Null || !__instance.EntityManager.Exists(entity))
                    return;

                var collected = new HashSet<Entity>();
                DemolitionUtils.CollectDescendants(entity, __instance.EntityManager, collected);

                if (collected.Count > 0)
                {
                    var endFrameBarrier = __instance.World.GetOrCreateSystemManaged<EndFrameBarrier>();
                    EntityCommandBuffer ecb = endFrameBarrier.CreateCommandBuffer();
                    DemolitionUtils.MarkDeleted(collected, ecb, __instance.EntityManager, Mod.log);
                }
            }
            catch (Exception ex)
            {
                Mod.log.Error(ex, "Error during UpgradesSection.OnDelete recursive demolition");
            }
        }
    }
}
