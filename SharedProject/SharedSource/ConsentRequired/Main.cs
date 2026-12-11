using Barotrauma;
using Barotrauma.Items.Components;
using Barotrauma.LuaCs.Events;
using Barotrauma.Plugins;
using FarseerPhysics.Dynamics;
using HarmonyLib;
using Microsoft.Xna.Framework;
using MonoMod.Core.Platforms;
using MonoMod.RuntimeDetour;
using MoonSharp.Interpreter;
using Sigil;

namespace Neurotrauma;

public static class ConsentRequiredMain
{

    private static string LUA_EVENT_ITEM_APPLYTREATMENT = "item.ApplyTreatment";
    private static string HOOK_NAME_ITEM_APPLYTREATMENT = "ConsentRequiredExtended.onItemApplyTreatment";

    private static string LUA_EVENT_MELEEWEAPON_HANDLEIMPACT = "meleeWeapon.handleImpact";
    private static string HOOK_NAME_MELEEWEAPON_HANDLEIMPACT = "ConsentRequiredExtended.onMeleeWeaponHandleImpact";

    private static string LUA_EVENT_ROUNDSTART = "roundStart";
    private static string HOOK_NAME_UPDATE_RESCUETARGETS = "ConsentRequiredExtended.onUpdateRescueTargets";

    public static void Register()
    {
        HF.AddLuaHook(LUA_EVENT_ITEM_APPLYTREATMENT, HOOK_NAME_ITEM_APPLYTREATMENT, ConsentRequiredItem.OnItemApplied);
        HF.AddLuaHook(LUA_EVENT_MELEEWEAPON_HANDLEIMPACT, HOOK_NAME_MELEEWEAPON_HANDLEIMPACT, ConsentRequiredMeleeCollision.OnMeleeWeaponHandleImpact);
        HF.AddLuaHook(LUA_EVENT_ROUNDSTART, HOOK_NAME_UPDATE_RESCUETARGETS, ConsentRequired.UpdateRescueTargets);

        foreach (string item in ConsentRequiredConfig.AffectedItems)
        {
            ConsentRequired.AffectedItems.Add(item);
        }

    }

    [HarmonyPatch(typeof(Projectile), "HandleProjectileCollision", new Type[] { typeof(Fixture), typeof(Vector2), typeof(Vector2) }), HarmonyPostfix]
    private static void HandleProjectileCollision_Postfix(Projectile __instance, Fixture target, Vector2 collisionNormal, Vector2 velocity)
    {
        ConsentRequiredProjectileCollision.OnHandleProjectileCollision(__instance, target, collisionNormal, velocity);
    }

}
