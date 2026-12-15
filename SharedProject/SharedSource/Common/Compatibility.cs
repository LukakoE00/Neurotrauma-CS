using System;
using System.Linq;
using MoonSharp.Interpreter;

namespace Neurotrauma
{
    /// <summary>
    /// A library used by NT and C# Addons.
    /// Provides methods to interact with NT features such as Symptoms, Tags, Debugging, Human Update systems and more.
    /// </summary>
    public static class NTC
    {

        public static void DebugPrintAllData() // UNFINISHED
        {
            string Res = "Neurotrauma Compatibility Data:\n";
            foreach (KeyValuePair<Character, NTHuman> Pair in NTHuman.NTHumans)
            {
                Character Char = Pair.Key;
                NTHuman NTHum = Pair.Value;
                Res += "\n" + Char.Name;

            }

            HF.Print(Res); // Not 1:1 with OG NT
        }


        public static void DebugPrintAllAffStrengths()
        {
            string Res = "Neurotrauma Affliction Strength Data:\n";
            foreach (KeyValuePair<Character, NTHuman> Pair in NTHuman.NTHumans)
            {
                Character Char = Pair.Key;
                NTHuman NTHum = Pair.Value;
                Res += "-------------------------------------";
                Res += "\n\n" + Char.Name;
                Res += "\n" + "Afflictions";
                /*foreach (KeyValuePair<string,NTHumanNonLimbAffData> Pair2 in NTHum.LocalAfflictions.UpdatingNonLimbAfflictions)
                {
                    if (Pair2.Value.Strength > 0)
                    {
                        Res += "\n- " + Pair2.Key + ": " + Pair2.Value.Strength.ToString() + "%";
                    }
                }
                foreach (KeyValuePair<string, NTHumanLimbAffData> Pair2 in NTHum.LocalAfflictions.UpdatingLimbAfflictions)
                {
                    foreach (KeyValuePair<LimbType, double> Pair3 in Pair2.Value.Strength)
                    {
                        if (Pair3.Value > 0)
                        {
                            Res += "\n- " + Pair2.Key + ": " + Pair3.Value.ToString() + "%";
                        }
                    }
                }
                foreach (KeyValuePair<string, NTHumanBloodAffData> Pair2 in NTHum.LocalAfflictions.UpdatingBloodAfflictions)
                {
                    if (Pair2.Value.Strength > 0)
                    {
                        Res += "\n- " + Pair2.Key + ": " + Pair2.Value.Strength.ToString() + "%";
                    }
                }
                foreach (KeyValuePair<string, NTHumanSymptomData> Pair2 in NTHum.LocalAfflictions.UpdatingSymptoms)
                {
                    if (Pair2.Value.Strength > 0)
                    {
                        Res += "\n- " + Pair2.Key + ": " + Pair2.Value.Strength.ToString() + "%";
                    }
                }*/
            }

            HF.PrintUtility(Res); // Not 1:1 with OG NT
        }

        public static List<Action<CharacterHealth, AttackResult, Limb>> OnDamagedHooks = new();

        public static void AddOnDamagedHook(Action<CharacterHealth, AttackResult, Limb> Hook)
        {
            OnDamagedHooks.Add(Hook);
        }

        public static void AddOnDamagedHook(LuaCsAction Hook)
        {
            Action<CharacterHealth, AttackResult, Limb> TranslatedHook = (H, Res, L) =>
            {
                Hook.Invoke(H, Res, L);
            };
            OnDamagedHooks.Add(TranslatedHook);
        }


        // This might work part 2: wallahi may it work
        public static void AddModifyingOnDamagedHook(Func<CharacterHealth, List<Affliction>, Limb, List<Affliction>> Hook)
        {
            OnDamaged.ModifyingOnDamagedHooks.Add(Hook);
        }

        public static void AddModifyingOnDamagedHook(Action<CharacterHealth, List<Affliction>, Limb> Hook)
        {
            OnDamaged.ModifyingOnDamagedHooks.Add((H, Affs, L) =>
            {
                Hook(H, Affs, L);
                return Affs;
            });
        }

        public static void AddModifyingOnDamagedHook(LuaCsFunc Hook)
        {
            OnDamaged.ModifyingOnDamagedHooks.Add((H, Affs, L) =>
            {
                // Call the Lua function with the damage data.
                object LuaReturn = Hook.Invoke(H, Affs, L);

                // Lua uses dynamic values (same issue as the config) so change it to use it here.
                if (LuaReturn is DynValue DV)
                {
                    LuaReturn = DV.ToObject();
                }

                // We gotta return the value into the affliction list so;
                return LuaReturn switch
                {
                    // ÍF a list already, great!
                    List<Affliction> list => list,

                    // IF not, make it a list!
                    IEnumerable<Affliction> seq => seq.ToList(),

                    // IF something's fucked, return nothin
                    _ => Affs
                };
            });
        }

        public static Dictionary<NTHuman, double> CharacterSpeedMultipliers = new();

        public static void MultiplySpeed(NTHuman Character, double Multiplier) // Im not gonna lie, I have no clue where this is used at.
        {
            if (Character == null) return;
            if (CharacterSpeedMultipliers.ContainsKey(Character))
            {
                CharacterSpeedMultipliers[Character] *= Multiplier;
                return;
            }
            CharacterSpeedMultipliers[Character] = Multiplier;
        }

        public static void MultiplySpeed(Character Char, double Multiplier) // Im not gonna lie, I have no clue where this is used at.
        {
            if (Char == null) return;
            NTHuman? Human = NTHuman.getNTHumanFromCharacter(Char);

            if (Human == null)
            {
                HF.PrintError($"Trying to multiply speed from an unknown NTHuman : {Char.Name}");
                return;
            }

            if (CharacterSpeedMultipliers.ContainsKey(Human))
            {
                CharacterSpeedMultipliers[Human] *= Multiplier;
                return;
            }
            CharacterSpeedMultipliers[Human] = Multiplier;
        }

        public static void DivideSpeed(NTHuman Character, double Multiplier)
        {
            if (Character == null) return;
            if (CharacterSpeedMultipliers.ContainsKey(Character))
            {
                CharacterSpeedMultipliers[Character] /= Multiplier;
                return;
            }
            CharacterSpeedMultipliers[Character] = Multiplier;
        }

        public static void DivideSpeed(Character Char, double Multiplier)
        {
            if (Char == null) return;
            NTHuman? Human = NTHuman.getNTHumanFromCharacter(Char);

            if (Human == null)
            {
                HF.PrintError($"Trying to divide speed from an unknown NTHuman : {Char.Name}");
                return;
            }

            if (CharacterSpeedMultipliers.ContainsKey(Human))
            {
                CharacterSpeedMultipliers[Human] /= Multiplier;
                return;
            }
            CharacterSpeedMultipliers[Human] = Multiplier;
        }

        public static double GetSpeed(NTHuman Character)
        {
            if (Character == null) return 1;
            return (CharacterSpeedMultipliers.ContainsKey(Character)) ? CharacterSpeedMultipliers[Character] : 1; // W C# moment
        }

        public static double GetSpeed(Character Char)
        {
            if (Char == null) return 1;
            NTHuman? Human = NTHuman.getNTHumanFromCharacter(Char);

            if (Human == null)
            {
                HF.PrintError($"Trying to get speed from an unknwon NTHuman : {Char.Name}");
                return 1;
            }


            return (CharacterSpeedMultipliers.ContainsKey(Human)) ? CharacterSpeedMultipliers[Human] : 1; // W C# moment
        }

        public static void SetSpeed(NTHuman Character, double Amount)
        {
            if (Character == null) return;
            CharacterSpeedMultipliers[Character] = Amount;
        }

        public static void SetSpeed(Character Char, double Amount)
        {
            if (Char == null) return;
            NTHuman? Human = NTHuman.getNTHumanFromCharacter(Char);

            if (Human == null)
            {
                HF.PrintError($"Trying to set speed from an unknown NTHuman : {Char.Name}");
                return;
            }

            CharacterSpeedMultipliers[Human] = Amount;
        }

        public static void AddHematologyAffliction(string Identifier)
        {
            NTItems.HematologyDetectable.Add(Identifier);
        }

        /// <summary>
        /// Sets an affliction as purely beneficial, so the Blood Analyzer and Health Scanner always show it in the good colour.
        /// This only changes its colour: for the Blood Analyzer it still needs AddHematologyAffliction to be shown at all.
        /// </summary>
        public static void SetAfflictionBeneficial(string Identifier)
        {
            if (!NTItems.BeneficialAfflictions.Contains(Identifier)) NTItems.BeneficialAfflictions.Add(Identifier);
        }

        /// <summary>
        /// Sets an affliction as inverted (a high value is good), so the Blood Analyzer and Health Scanner invert its colour thresholds (100 shows as good, 0 as bad).
        /// This only changes its colour: for the Blood Analyzer it still needs AddHematologyAffliction to be shown at all.
        /// </summary>
        public static void SetAfflictionInverted(string Identifier)
        {
            if (!NTItems.InvertedAfflictions.Contains(Identifier)) NTItems.InvertedAfflictions.Add(Identifier);
        }

        public static void AddSuturableAffliction(string Identifier, int SurgerySkillGain, string RequiredAfflictionID, Func<NTItems.ItemUpdateFunctionInfos, bool> Func)
        {
            if (!NTItems.SutureAfflictions.ContainsKey(Identifier))
            {
                NTItems.SutureAfflictions[Identifier] = new(Identifier, SurgerySkillGain, Func, RequiredAfflictionID);
            }
        }

        public static void AddSuturableAffliction(string Identifier, int SurgerySkillGain, string RequiredAfflictionID, LuaCsFunc Func)
        {
            if (NTItems.SutureAfflictions.ContainsKey(Identifier)) return;


            AddSuturableAffliction(Identifier, SurgerySkillGain, RequiredAfflictionID, (Func<NTItems.ItemUpdateFunctionInfos, bool>)(ItemUpdateFunctionInfos =>
            {
                try
                {
                    object ret = Func.Invoke(ItemUpdateFunctionInfos);

                    return ret switch
                    {
                        DynValue dv => dv.CastToBool(),
                        bool b => b,
                        _ => ret != null
                    };
                }
                catch (Exception e)
                {
                    HF.PrintError($"[Lua] Error with the Suturable Affliction {Identifier}: {e.Message}");
                    return false;
                }
            }));

        }

        public static void AddSuturableAffliction(string Identifier, int SurgerySkillGain, string RequiredAfflictionID)
        {
            if (!NTItems.SutureAfflictions.ContainsKey(Identifier))
            {
                Func<NTItems.ItemUpdateFunctionInfos, bool> TranslatedFunc = (info) =>
                {

                    if (string.IsNullOrEmpty(RequiredAfflictionID) || RequiredAfflictionID == Identifier) return true;
                    if (!AfflictionPrefab.Prefabs.ContainsKey(RequiredAfflictionID)) return false;

                    return AfflictionPrefab.Prefabs[RequiredAfflictionID].LimbSpecific
                        ? info.target.HasAfflictionLimb(RequiredAfflictionID, info.targetLimb.type, 1)
                        : info.target.HasAffliction(RequiredAfflictionID, 1);
                };
                NTItems.SutureAfflictions[Identifier] = new(Identifier, SurgerySkillGain, TranslatedFunc, RequiredAfflictionID);
            }
        }

        public static void AddDrainageAffliction(string Identifier, int SurgerySkillGain, string RequiredAfflictionID, LuaCsFunc Func)
        {
            if (NTItems.DrainageAfflictions.ContainsKey(Identifier)) return;

            AddDrainageAffliction(Identifier, SurgerySkillGain, RequiredAfflictionID, (Func<NTItems.ItemUpdateFunctionInfos, bool>)(ItemUpdateFunctionInfos =>
            {
                try
                {
                    object ret = Func.Invoke(ItemUpdateFunctionInfos);

                    return ret switch
                    {
                        DynValue dv => dv.CastToBool(),
                        bool b => b,
                        _ => ret != null
                    };
                }
                catch (Exception e)
                {
                    HF.PrintError($"[Lua] Error with the Drainage Affliction {Identifier}: {e.Message}");
                    return false;
                }
            }));
        }

        public static void AddDrainageAffliction(string Identifier, int SurgerySkillGain, string RequiredAfflictionID, Func<NTItems.ItemUpdateFunctionInfos, bool> Func)
        {
            if (!NTItems.DrainageAfflictions.ContainsKey(Identifier))
            {
                NTItems.DrainageAfflictions[Identifier] = new(Identifier, SurgerySkillGain, Func, RequiredAfflictionID);
            }
        }

        public static void AddDrainageAffliction(string Identifier, int SurgerySkillGain, string RequiredAfflictionID)
        {
            if (!NTItems.DrainageAfflictions.ContainsKey(Identifier))
            {
                Func<NTItems.ItemUpdateFunctionInfos, bool> TranslatedFunc = (info) =>
                {
                    return info.target.HasAfflictionLimb("retractedskin", LimbType.Torso, 95);
                };
                NTItems.DrainageAfflictions[Identifier] = new(Identifier, SurgerySkillGain, TranslatedFunc, RequiredAfflictionID);
            }
        }

        public static List<string> AfflictionsAffectingVitality = ["bleeding","bleedingnonstop","burn","acidburn","opiateaddiction",
                                                                "lacerations","gunshotwound","bitewounds","explosiondamage",
                                                                "blunttrauma","internaldamage","organdamage","neurotrauma",
                                                                "gangrene","th_amputation","sh_amputation","alcoholaddiction"];

        public static void AddAfflictionAffectingVitality(string Identifier)
        {
            if (!AfflictionsAffectingVitality.Contains(Identifier))
            {
                AfflictionsAffectingVitality.Add(Identifier);
            }
        }

        public static void SetMultiplier(NTHuman? Character, string MultiplierIdentifier, float Multiplier)
        {
            if (Character == null) return;
            NTHuman.CharacterTags Tags = Character.Tags;
            float CurrentMultiplier = GetMultiplier(Character, MultiplierIdentifier);
            Tags.SetTag("mult", MultiplierIdentifier, CurrentMultiplier * Multiplier);
        }

        public static void SetMultiplier(Character? Char, string MultiplierIdentifier, float Multiplier)
        {
            if (Char == null) return;
            NTHuman? Human = NTHuman.getNTHumanFromCharacter(Char);

            if (Human == null)
            {
                HF.PrintError($"Trying to set the multiplier {MultiplierIdentifier} from an unknwon NTHuman : {Char.Name}");
                return;
            }


            NTHuman.CharacterTags Tags = Human.Tags;
            float CurrentMultiplier = GetMultiplier(Human, MultiplierIdentifier);
            Tags.SetTag("mult", MultiplierIdentifier, CurrentMultiplier * Multiplier);
        }

        public static float GetMultiplier(NTHuman? Character, string MultiplierIdentifier)
        {
            if (Character == null) return 1;
            NTHuman.CharacterTags Tags = Character.Tags;
            if (!Tags.HasTag("mult", MultiplierIdentifier)) return 1;
            return Tags.GetTag("mult", MultiplierIdentifier);
        }

        public static float GetMultiplier(Character? Char, string MultiplierIdentifier)
        {
            if (Char == null) return 1;
            NTHuman? Human = NTHuman.getNTHumanFromCharacter(Char);

            if (Human == null)
            {
                HF.PrintError($"Trying to get the multiplier {MultiplierIdentifier} from an unknwon NTHuman : {Char.Name}");
                return 1;
            }


            NTHuman.CharacterTags Tags = Human.Tags;
            if (!Tags.HasTag("mult", MultiplierIdentifier)) return 1;
            return Tags.GetTag("mult", MultiplierIdentifier);
        }

        public static void SetTag(NTHuman? Character, string TagIdentifier)
        {
            if (Character == null) return;
            Character.Tags.SetTag("tag", TagIdentifier);
        }

        public static void SetTag(Character? Char, string TagIdentifier)
        {
            if (Char == null) return;
            NTHuman? Human = NTHuman.getNTHumanFromCharacter(Char);

            if (Human == null)
            {
                HF.PrintError($"Trying to set tag {TagIdentifier} from an unknwon NTHuman : {Char.Name}");
                return;
            }

            Human.Tags.SetTag("tag", TagIdentifier);
        }

        public static void RemoveTag(NTHuman? Character, string TagIdentifier)
        {
            if (Character == null) return;
            Character.Tags.RemoveTag("tag", TagIdentifier);
        }

        public static void RemoveTag(Character? Char, string TagIdentifier)
        {
            if (Char == null) return;
            NTHuman? Human = NTHuman.getNTHumanFromCharacter(Char);

            if (Human == null)
            {
                HF.PrintError($"Trying to remove tag {TagIdentifier} from an unknwon NTHuman : {Char.Name}");
                return;
            }

            Human.Tags.RemoveTag("tag", TagIdentifier);
        }

        public static bool HasTag(NTHuman? Character, string TagIdentifier)
        {
            if (Character == null) return false;
            return Character.Tags.HasTag("tag", TagIdentifier);
        }

        public static void TickCharacterTags(NTHuman? Character) // Previously "TickCharacter", however due to changes with code this is a different function now.
        {
            if (Character == null) return;
            List<string> TagsToRemove = new();
            foreach (KeyValuePair<string, float> Pair in Character.Tags.Tags)
            {
                string Tag = Pair.Key;
                if (Tag.StartsWith("mult"))
                {
                    TagsToRemove.Add(Tag);
                }
            }
            foreach (string Tag in TagsToRemove)
            {
                Character.Tags.Tags.Remove(Tag);
            }
        }
    }

}