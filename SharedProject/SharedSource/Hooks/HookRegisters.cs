using Barotrauma;
using Barotrauma.Networking;
using HarmonyLib;
using Microsoft.Xna.Framework;
using MoonSharp.Interpreter;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Xml.Linq;
#pragma warning disable CS0618

namespace Neurotrauma;

public static class Hooks
{
    public static void Register()
    {
        HF.AddLuaHook("think", "NTCS.ThinkUpdate", OnThinkUpdate);
        HF.AddLuaHook("changeFallDamage", "NTCS.FallDamage", OnFallDamageReceived);
        HF.AddLuaHook("character.created", "NTCS.CharacterCreated", OnCharacterCreated);
        HF.AddLuaHook("character.death", "NTCS.CharacterDeath", OnCharacterDeath);
        HF.AddLuaHook("character.CPRSuccess", "NTCS.CPRSuccess", OnCPRSuccess);
        HF.AddLuaHook("character.CPRFailed", "NTCS.CPRFailed", OnCPRFailure);
        HF.AddLuaHook("NTCS.CauseScreams", "NTCS.CauseScreams", OnScreamTriggered);
        HF.AddLuaHook("NTCS.SpawnMedicalStarterCrate", "NTCS.SpawnMedicalStarterCrate", OnMedStarterCrateSpawn);
        HF.AddLuaHook("character.giveJobItems", "NTCS.GiveHealthscannerBatteries", OnGiveJobItems);
        HF.AddLuaHook("NT.multiscalpel.incision", "NTCS.multiscalpel.incision", OnMultiscalpelIncision);
        HF.AddLuaHook("NT.multiscalpel.bandage", "NTCS.multiscalpel.bandage", OnMultiscalpelBandage);
        HF.AddLuaHook("NT.multiscalpel.speedflex", "NTCS.multiscalpel.speedflex", OnMultiscalpelSpeedflex);
        HF.AddLuaHook("OnInsertedIntoBloodAnalyzer", "NTCS.BloodAnalyzer", OnBloodAnalyzer);
        HF.AddLuaHook("surgerytable.update", "NTCS.SurgeryTable", OnSurgeryTableUpdate);
        HF.AddLuaHook("roundStart", "NTCS.RoundStartFixItems", OnRoundStart);
        HF.AddLuaHook("item.created", "NTCS.ItemCreatedFixItems", OnItemCreated);
        HF.AddLuaHook("NT.RotOrgan", "NTCS.RotOrgan", OnOrganRot);
        HF.AddLuaHook("NTCS.DragFast", "NTCS.DragFast", OnFastDrag);
        HF.AddLuaHook("NTCS.setvisualsym", "NTCS.setvisualsym", SetVisualSym);
        HF.AddLuaHook("roundEnd", "NTCS.RoundEndCleanup", OnRoundEnd);
    }

    // All functions that should trigger every tick.
    public static object? OnThinkUpdate(params object[] args)
    {
        NTHumanUpdate.ThinkUpdate();
        return null;
    }

    // All functions that should trigger when falldamage is received.
    public static object? OnFallDamageReceived(params object[] args)
    {
        NTFallDamage.OnChangeFallDamage((float)args[0], (Character)args[1], (Vector2)args[2], (Vector2)args[3]);
        // LuaCs only reads a Lua number here, not null or an int.
        return DynValue.NewNumber(0);
    }

    // All functions that should trigger on character creation.
    public static object? OnCharacterCreated(params object[] args)
    {
        CharacterEvents.OnCharacterCreated(args);
        NTBloodTypes.AddBloodAndImmunityToCharacter(args);
        HF.GiveTraumaticShockImmunity(args);
        return null;
    }

    // All functions that should trigger on character death.
    public static object? OnCharacterDeath(params object[] args)
    {
        CharacterEvents.OnCharacterDeath(args);
        return null;
    }

    // All functions that should trigger on successful CPR application.
    public static object? OnCPRSuccess(params object[] args)
    {
        CPR.OnCPRSuccess(args);
        return null;
    }

    // All functions that should trigger on failed CPR application.
    public static object? OnCPRFailure(params object[] args)
    {
        CPR.OnCPRFailure(args);
        return null;
    }

    // All functions that should trigger when Screams get triggered.
    public static object? OnScreamTriggered(params object[] args)
    {
        Screaming.DoScreaming(args);
        return null;
    }

    // All functions that should trigger when Screams get triggered.
    public static object? OnMedStarterCrateSpawn(params object[] args)
    {
        LootCrates.OnMedStarterCrateSpawn(args);
        return null;
    }

    // All functions that should trigger when Screams get triggered.
    public static object? OnGiveJobItems(params object[] args)
    {
        LootCrates.OnGiveJobItems(args);
        return null;
    }

    // All functions that should trigger when the multiscalpel performs an incision.
    public static object? OnMultiscalpelIncision(params object[] args)
    {
        var item = args[2] as Item;
        if (item != null) NTMultiscalpel.SetMultiscalpelFunction(item, "incision");
        return null;
    }

    // All functions that should trigger when the multiscalpel applies bandages.
    public static object? OnMultiscalpelBandage(params object[] args)
    {
        var item = args[2] as Item;
        if (item != null) NTMultiscalpel.SetMultiscalpelFunction(item, "bandage");
        return null;
    }

    // All functions that should trigger when the multiscalpel uses speedflex.
    public static object? OnMultiscalpelSpeedflex(params object[] args)
    {
        var item = args[2] as Item;
        if (item != null) NTMultiscalpel.SetMultiscalpelFunction(item, "speedflex");
        return null;
    }

    // All functions that should trigger when a blood analyzer is used.
    public static object? OnBloodAnalyzer(params object[] args)
    {
        NTBloodTypes.OnBloodAnalyzer(args);
        return null;
    }

    // All functions that should trigger when a surgery table updates.
    public static object? OnSurgeryTableUpdate(params object[] args)
    {
        NTSurgeryTable.OnSurgeryTableUpdate(args);
        return null;
    }

    // All functions that should trigger when a round starts.
    public static object? OnRoundStart(params object[] args)
    {
        NTItemsData.RefreshCondition();
        NTHumanOptimizer.OptimizeHumans();
        return null;
    }

    // All functions that should trigger when an item is created.
    public static object? OnItemCreated(params object[] args)
    {
        NTItemsData.TryFixCondition(args);
        return null;
    }

    // All functions that should trigger when an organ rots.
    public static object? OnOrganRot(params object[] args)
    {
        NTItemsData.RotOrgan(args);
        return null;
    }

    public static object? SetVisualSym(params object[] args)
    {
        Character ?AffectedCharacter = args[2] as Character;
        XElement ?element = args[5] as XElement;

        if (element == null || AffectedCharacter == null)
        {
            return null;
        }

        string VisualSymID = element.GetAttributeString("id", "default value");
        double VisualSymStrength = Convert.ToDouble(element.GetAttributeString("strength", "default value"));

        HF.SetVisualSymptom(AffectedCharacter, VisualSymID, (float)VisualSymStrength);

        return null;
    }

    // All functions that should trigger when an item has FastDrag.
    public static object? OnFastDrag(params object[] args)
    {
        Bodybags.DragFast(args);
        return null;
    }

    // All functions that should trigger when a round ends.
    public static object? OnRoundEnd(params object[] args)
    {
        NTHuman.DeadNTHumans.Clear();
        return null;
    }
}