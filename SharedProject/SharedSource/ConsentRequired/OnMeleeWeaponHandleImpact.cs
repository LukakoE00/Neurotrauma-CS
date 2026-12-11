using Barotrauma;
using Barotrauma.Plugins;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Barotrauma.LuaCs.Events;
using MoonSharp.Interpreter;
using Barotrauma.Items.Components;
using FarseerPhysics.Dynamics;

namespace Neurotrauma;

public static class ConsentRequiredMeleeCollision
{

    public static object ?OnMeleeWeaponHandleImpact(params object[] args)
    {
        if (!NTConfig.Get("NTCRE_ConsentRequiredExtra", true))
        {
            return null;
        }

        MeleeWeapon Weapon = (MeleeWeapon) args[0];
        Body Target = (Body) args[1];

        if (Weapon == null || Target == null)
        {
            return null;
        }

        string ItemIdentifier = Weapon.item.Prefab.Identifier.Value;
        if (ConsentRequired.IsItemAffected(ItemIdentifier))
        {
            Character User = Weapon.picker;
            if (User == null)
            {
                return null;
            }

            Character ?TargetUser = null;

            if (Target.UserData is Character AsCharacter)
            {
                TargetUser = AsCharacter;
            }
            else if (Target.UserData is Limb AsLimb) 
            {
                TargetUser = AsLimb?.character;
            }

            if (TargetUser != null)
            {
                ConsentRequired.OnAffectedItemApplied(User, TargetUser);
            }

        }

        return null;
    }

}
