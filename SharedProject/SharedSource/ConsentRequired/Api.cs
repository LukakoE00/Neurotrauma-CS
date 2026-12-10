using Barotrauma;
using Barotrauma.LuaCs.Events;
using Barotrauma.Plugins;
using HarmonyLib;
using Microsoft.Xna.Framework;
using MoonSharp.Interpreter;
using System;

namespace Neurotrauma;

public static class ConsentRequired
{

    public static List<string> AffectedItems = new List<string>();

    public static void AddAffectedItem(string identifier)
    {
        AffectedItems.Add(identifier);
    }

    public static List<Character> RescueTargets = new List<Character>();

    public static bool IsItemAffected(string identifier)
    {
        return AffectedItems.Contains(identifier);
    }

    private static float ADD_ATTACKER_DAMAGE = 130;

    public static void MakeHostile(Character AIChar, Character Instigator)
    {
        HF.Wait(
            () => 
            {
                AttackResult Result = new(ADD_ATTACKER_DAMAGE);
                AIChar.AIController.OnAttacked(Instigator, Result);
                AIChar.AddAttacker(Instigator, ADD_ATTACKER_DAMAGE);
            },
            500
        );
    }

    public static bool IsOnSameTeam(Character Char1, Character Char2)
    {
        return Char1.TeamID == Char2.TeamID;
    }

    public static object ?UpdateRescueTargets(params object[] args)
    {
        foreach (Mission mission in Initialization.GameSession.Missions)
        {
            if (mission is AbandonedOutpostMission)
            {
                foreach (Character character in mission.characters)
                {
                    // Might have to come back to this
                    if (character.IsOnPlayerTeam)
                    {
                        RescueTargets.Add(character);
                    }
                }
            }
        }
        return null;
    }

    public static bool IsRescueTarget(Character target)
    {
        return RescueTargets.Contains(target);
    }

    public static bool HasConsent(Character user, Character target)
    {
        return IsOnSameTeam(user, target) || target.IsEscorted || IsRescueTarget(target);
    }

    public static void CanAiSeeTarget()
    {

    }

    public static void GetWitnessesToCrime()
    {

    }

    public static void OnAffectedItemApplied()
    {

    }

}
