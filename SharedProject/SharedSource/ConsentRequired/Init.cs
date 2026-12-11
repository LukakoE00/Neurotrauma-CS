using Barotrauma;
using Barotrauma.Plugins;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Barotrauma.LuaCs.Events;
using MoonSharp.Interpreter;

namespace Neurotrauma;

// TODO: Polish this translation of ConsentRequiredExtended more, this is literally like 1:1
public static class ConsentRequiredInit
{

    public static void OnLoaded()
    {
        ConsentRequiredMain.Register();
    }

}
