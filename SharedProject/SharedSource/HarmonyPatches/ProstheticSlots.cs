
using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Neurotrauma
{
    // oaegh
    [HarmonyPatch]
    public static class ProstheticSlotPatch
    {
        private static bool HasBonesSawed(Character character, LimbType GivenLimbType) => character.IsDead || HF.HasAfflictionLimb(character, "sawedbones", HF.NormalizeLimbType(GivenLimbType), 100f);

        [HarmonyPatch(typeof(Item), nameof(Item.IsStuckInHandSlot), MethodType.Getter), HarmonyPostfix]
        private static void IsStuckInHandSlot_Postfix(Item __instance, ref bool __result)
        {
            if (__result || __instance.ParentInventory is not CharacterInventory inventory || inventory.Owner is not Character character) return;

            foreach (LimbType limb in HF.ArmsLegsToCheck)
            {
                if (!inventory.IsInLimbSlot(__instance, HF.LimbToProstheticSlot(limb))) continue;
                __result = !HasBonesSawed(character, limb);
                return;
            }
        }

        [ThreadStatic] private static bool restoringInventory;

        [HarmonyPatch(typeof(Character), nameof(Character.SpawnInventoryItems)), HarmonyPrefix]
        private static void SpawnInventoryItems_Prefix() => restoringInventory = true;

        [HarmonyPatch(typeof(Character), nameof(Character.SpawnInventoryItems)), HarmonyFinalizer]
        private static void SpawnInventoryItems_Finalizer() => restoringInventory = false;

        [HarmonyPatch(typeof(CharacterInventory), nameof(CharacterInventory.CanBePutInSlot), new Type[] { typeof(Item), typeof(int), typeof(bool), typeof(bool) }), HarmonyPostfix]
        private static void CanBePutInSlot_Postfix(CharacterInventory __instance, Item item, int i, bool allowReplacingIntactLimb, ref bool __result)
        {
            if (!__result || allowReplacingIntactLimb || restoringInventory || __instance.Owner is not Character character) return;

            LimbType GivenLimbType = HF.ProstheticSlotToLimb(__instance.SlotTypes[i]);

            // TODO: use a better way for determining if the limb needs to drop, using Limb == null? May cause more errors due to confusing invalid limbs as "amputated"
            if (GivenLimbType != LimbType.None && (!HasBonesSawed(character, GivenLimbType) && character.AnimController.GetLimb(GivenLimbType) == null))
            {
                __result = false;
            }
        }

#if CLIENT
        [HarmonyPatch(typeof(Inventory), nameof(Inventory.DrawSlot)), HarmonyPostfix]
        private static void DrawSlot_Postfix(SpriteBatch spriteBatch, Inventory inventory, VisualSlot slot, Item item, InvSlotType type)
        {
            if (item != null || inventory?.Owner is not Character character) return;

            LimbType GivenLimbType = HF.ProstheticSlotToLimb(type);

            if (GivenLimbType == LimbType.None || character.AnimController.HasIntactLimb(GivenLimbType) || HasBonesSawed(character, GivenLimbType)) return;

            Rectangle rect = slot.Rect;
            rect.Location += slot.DrawOffset.ToPoint();
            GUI.DrawRectangle(spriteBatch, rect, Color.Black * 0.65f, isFilled: true);
        }

        [HarmonyPatch(typeof(Inventory.SlotReference), nameof(Inventory.SlotReference.RefreshTooltip)), HarmonyPostfix]
        private static void RefreshTooltip_Postfix(Inventory.SlotReference __instance)
        {
            if (__instance.Item != null || __instance.ParentInventory is not CharacterInventory inventory || inventory.Owner is not Character character) return;

            InvSlotType ProstheticSlot = inventory.SlotTypes[__instance.SlotIndex];
            LimbType GivenLimbType = HF.ProstheticSlotToLimb(ProstheticSlot);

            if (GivenLimbType == LimbType.None ||  character.AnimController.HasIntactLimb(GivenLimbType) || HasBonesSawed(character, GivenLimbType)) return;

            RichString tooltip = RichString.ColorizeText(TextManager.Get($"slottype.{ProstheticSlot}"), GUIStyle.TextColorBright);
            tooltip += '\n' + TextManager.Get("Neurotrauma.Prosthetics.LimbNotSawed");
            Traverse.Create(__instance).Property(nameof(Inventory.SlotReference.Tooltip)).SetValue(RichString.Rich(tooltip));
        }
#endif
    }
}
