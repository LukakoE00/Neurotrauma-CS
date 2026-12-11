using Barotrauma;
using Barotrauma.Plugins;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Barotrauma.LuaCs.Events;
using MoonSharp.Interpreter;

namespace Neurotrauma;

public static class ConsentRequiredItem
{

    public static object ?OnItemApplied(params object[] args)
    {
        if (!NTConfig.Get("NTCRE_ConsentRequiredExtra", true))
        {
            return null;
        }

        string ItemIdentifier = ((Item) args[0]).Prefab.Identifier.Value; 
        Character User = (Character) args[1];
        Character Target = (Character) args[2];

        if (ConsentRequired.IsItemAffected(ItemIdentifier))
        {
            ConsentRequired.OnAffectedItemApplied(User,Target);
        }


        return null;
    }

}
