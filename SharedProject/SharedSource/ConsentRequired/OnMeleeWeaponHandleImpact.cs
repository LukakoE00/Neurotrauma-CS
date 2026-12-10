using Barotrauma;
using Barotrauma.Plugins;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Barotrauma.LuaCs.Events;
using MoonSharp.Interpreter;

namespace Neurotrauma;

public static class ConsentRequiredMeleeCollision
{

    public static object ?OnMeleeWeaponHandleImpact(params object[] args)
    {
        return null;
    }

}
