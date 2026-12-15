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
        RescueTargets.Clear();
        if (GameMain.GameSession == null) return null;

        foreach (Mission mission in GameMain.GameSession.Missions)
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

    public static bool IsRescueTarget(Character Target)
    {
        return RescueTargets.Contains(Target);
    }

    public static bool HasConsent(Character User, Character Target)
    {
        return IsOnSameTeam(User, Target) || Target.IsEscorted || IsRescueTarget(Target);
    }

    public static bool CanAiSeeTarget(Character AIChar, Character Target)
    {
        List<Hull> AIVisibleHulls = AIChar.GetVisibleHulls();
        Hull TargetCurrentHull = Target.CurrentHull;
        foreach (Hull hull in AIVisibleHulls)
        {
            if (TargetCurrentHull == hull)
            {
                return true;
            }
        }

        return false;
    }

    public static List<Character> GetWitnessesToCrime(Character User, Character Victim)
    {

        List<Character> Witnesses = new();
        foreach (Character character in Character.CharacterList)
        {
            if (
                (!character.Removed)
                && (!character.IsUnconscious)
                && character.IsBot
                && character.IsHuman
                && IsOnSameTeam(User,Victim)
                )
            {
                bool IsWitnessingUser = CanAiSeeTarget(character,User);
                if (IsWitnessingUser)
                {
                    Witnesses.Add(character);
                }
            }
        }

        return Witnesses;

    }

    public static void OnAffectedItemApplied(Character User, Character Target)
    {

        if ((!HasConsent(User, Target)) && Target.IsBot && Target.IsHuman)
        {

            if ((!Target.IsIncapacitated) && Target.IsHuman && Target.IsBot)
            {
                MakeHostile(Target, User);
            }
            else
            {
                List<Character> Witnesses = GetWitnessesToCrime(User,Target);
                foreach (Character witness in Witnesses)
                {
                    MakeHostile(witness, User);
                }
            }
        }

    }

}
