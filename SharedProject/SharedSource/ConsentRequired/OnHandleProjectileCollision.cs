using Barotrauma;
using Barotrauma.Items.Components;
using Barotrauma.LuaCs.Events;
using Barotrauma.Plugins;
using FarseerPhysics.Dynamics;
using HarmonyLib;
using Microsoft.Xna.Framework;
using MoonSharp.Interpreter;

namespace Neurotrauma;

public static class ConsentRequiredProjectileCollision
{

    public static object ?OnHandleProjectileCollision(Projectile __instance, Fixture target, Vector2 collisionNormal, Vector2 velocity)
    {

        if (!NTConfig.Get("NTCRE_ConsentRequiredExtra", true))
        {
            return null;
        }

        if (!ConsentRequired.IsItemAffected(__instance.Item.Prefab.Identifier.Value))
        {
            return null;
        }

        if (__instance.User == null)
        {
            return null;
        }

        if (target == null || target.Body == null || target.Body.UserData == null)
        {
            return null;
        }

        object TargetUserData = target.UserData;

        Character ?TargetUser = null;
        if (TargetUserData is Limb AsLimb)
        {
            TargetUser = AsLimb?.character;
        }
        else if (TargetUserData is Character AsCharacter)
        {
            TargetUser = AsCharacter;
        }

        if (TargetUser != null)
        {
            ConsentRequired.OnAffectedItemApplied(__instance.User,TargetUser);
        }

        return null;
    }

}
